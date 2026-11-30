using System.Diagnostics;
using System.Text;

namespace StudyScope.Infrastructure.Services;

/// <summary>Ergebnis eines Programmlaufs: Rückgabewert und die letzten Zeilen der Fehlerausgabe.</summary>
public sealed record ProcessRunResult(int ExitCode, string ErrorTail);

/// <summary>Startet ein Programm als eigenen Prozess (austauschbar für Tests ohne Piper).</summary>
public interface IProcessRunner
{
    /// <summary>
    /// Startet <paramref name="executable"/> mit <paramref name="arguments"/> (einzeln über <c>ArgumentList</c>, nie als
    /// zusammengesetzter Text) im Ordner <paramref name="workingDirectory"/>, schreibt <paramref name="standardInput"/>
    /// (UTF-8 ohne BOM) und meldet jede Zeile der Standardausgabe. Abbruch beendet den ganzen Prozessbaum
    /// (<see cref="OperationCanceledException"/>); nach <paramref name="timeout"/> ebenso (<see cref="TimeoutException"/>).
    /// </summary>
    /// <exception cref="System.ComponentModel.Win32Exception">Programm ließ sich nicht starten.</exception>
    Task<ProcessRunResult> RunAsync(string executable, IReadOnlyList<string> arguments, string workingDirectory, string standardInput,
        Action<string>? onOutputLine, TimeSpan timeout, CancellationToken cancellationToken);
}

/// <summary>Echter Prozess: ohne Fenster, Ausgaben umgeleitet, Fehlerausgabe auf die letzten 40 Zeilen gekürzt.</summary>
public sealed class ProcessRunner : IProcessRunner
{
    public async Task<ProcessRunResult> RunAsync(string executable, IReadOnlyList<string> arguments, string workingDirectory, string standardInput,
        Action<string>? onOutputLine, TimeSpan timeout, CancellationToken cancellationToken)
    {
        var info = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = workingDirectory,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var argument in arguments)
            info.ArgumentList.Add(argument);

        cancellationToken.ThrowIfCancellationRequested();
        using var process = new Process { StartInfo = info, EnableRaisingEvents = true };
        process.Start();

        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(timeout);
        using var registration = limit.Token.Register(() => Kill(process));

        var errorTail = new Queue<string>();
        var readOutput = Task.Run(async () =>
        {
            string? line;
            while ((line = await process.StandardOutput.ReadLineAsync()) != null)
            {
                if (line.Length > 0) onOutputLine?.Invoke(line);
            }
        }, CancellationToken.None);
        var readError = Task.Run(async () =>
        {
            string? line;
            while ((line = await process.StandardError.ReadLineAsync()) != null)
            {
                lock (errorTail)
                {
                    errorTail.Enqueue(line);
                    while (errorTail.Count > 40) errorTail.Dequeue();
                }
            }
        }, CancellationToken.None);

        try
        {
            await process.StandardInput.WriteAsync(standardInput);
            await process.StandardInput.FlushAsync(CancellationToken.None);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // Prozess hat die Eingabe vorzeitig geschlossen (z. B. sofort beendet) – Rückgabewert zählt
        }

        await process.WaitForExitAsync(CancellationToken.None);
        await Task.WhenAll(readOutput, readError);

        cancellationToken.ThrowIfCancellationRequested();
        if (limit.IsCancellationRequested)
            throw new TimeoutException();

        string tail;
        lock (errorTail) tail = string.Join(Environment.NewLine, errorTail);
        return new ProcessRunResult(process.ExitCode, tail);
    }

    private static void Kill(Process process)
    {
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch
        {
            // bereits beendet
        }
    }
}
