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

/// <summary>
/// Startet ein Programm, das dauerhaft läuft und Zeile für Zeile über stdin bedient wird (Vorlesen ohne Datei: ein
/// <c>piper_exe</c> je Wiedergabe, das Modell wird nur einmal geladen).
/// </summary>
public interface IStreamingProcessRunner
{
    /// <summary>Startet <paramref name="executable"/> (Argumente einzeln über <c>ArgumentList</c>) im Ordner <paramref name="workingDirectory"/>.</summary>
    /// <exception cref="System.ComponentModel.Win32Exception">Programm ließ sich nicht starten.</exception>
    IRunningProcess Start(string executable, IReadOnlyList<string> arguments, string workingDirectory);
}

/// <summary>Laufender Prozess mit offener Ein- und Ausgabe.</summary>
public interface IRunningProcess : IDisposable
{
    /// <summary>Schreibt eine Zeile (UTF-8 ohne BOM, Zeilenende „\n“) und leert den Puffer.</summary>
    /// <exception cref="IOException">Der Prozess hat die Eingabe geschlossen (z. B. beendet).</exception>
    Task WriteLineAsync(string line, CancellationToken cancellationToken);

    /// <summary>Nächste nicht leere Zeile der Standardausgabe; <c>null</c>, wenn der Prozess seine Ausgabe geschlossen hat (beendet).</summary>
    Task<string?> ReadLineAsync(CancellationToken cancellationToken);

    /// <summary>Rückgabewert, sobald der Prozess beendet ist (sonst null).</summary>
    int? ExitCode { get; }

    /// <summary>Letzte 40 Zeilen der Fehlerausgabe.</summary>
    string ErrorTail { get; }

    /// <summary>Beendet den ganzen Prozessbaum und wartet (höchstens einige Sekunden) auf das Ende.</summary>
    Task KillAsync();
}

/// <summary>Echter Prozess: ohne Fenster, Ausgaben umgeleitet, Fehlerausgabe auf die letzten 40 Zeilen gekürzt.</summary>
public sealed class ProcessRunner : IProcessRunner, IStreamingProcessRunner
{
    public IRunningProcess Start(string executable, IReadOnlyList<string> arguments, string workingDirectory) =>
        RunningProcess.Start(executable, arguments, workingDirectory);

    private sealed class RunningProcess : IRunningProcess
    {
        private readonly Process _process;
        private readonly System.Threading.Channels.Channel<string> _output =
            System.Threading.Channels.Channel.CreateUnbounded<string>(new System.Threading.Channels.UnboundedChannelOptions { SingleReader = true });
        private readonly Queue<string> _errorTail = new();
        private readonly Task _readers;
        private int _disposed;

        private RunningProcess(Process process)
        {
            _process = process;
            var readOutput = Task.Run(async () =>
            {
                try
                {
                    string? line;
                    while ((line = await process.StandardOutput.ReadLineAsync()) != null)
                    {
                        if (line.Length > 0) _output.Writer.TryWrite(line);
                    }
                }
                catch (Exception) { /* Prozess beendet bzw. entsorgt */ }
                finally { _output.Writer.TryComplete(); }
            }, CancellationToken.None);
            var readError = Task.Run(async () =>
            {
                try
                {
                    string? line;
                    while ((line = await process.StandardError.ReadLineAsync()) != null)
                    {
                        lock (_errorTail)
                        {
                            _errorTail.Enqueue(line);
                            while (_errorTail.Count > 40) _errorTail.Dequeue();
                        }
                    }
                }
                catch (Exception) { /* Prozess beendet bzw. entsorgt */ }
            }, CancellationToken.None);
            _readers = Task.WhenAll(readOutput, readError);
        }

        public static RunningProcess Start(string executable, IReadOnlyList<string> arguments, string workingDirectory)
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

            var process = new Process { StartInfo = info, EnableRaisingEvents = true };
            try
            {
                process.Start();
            }
            catch
            {
                process.Dispose();
                throw;
            }
            process.StandardInput.NewLine = "\n";
            return new RunningProcess(process);
        }

        public async Task WriteLineAsync(string line, CancellationToken cancellationToken)
        {
            try
            {
                await _process.StandardInput.WriteLineAsync(line.AsMemory(), cancellationToken);
                await _process.StandardInput.FlushAsync(cancellationToken);
            }
            catch (ObjectDisposedException ex)
            {
                throw new IOException("Prozess beendet.", ex);
            }
        }

        public async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
        {
            while (await _output.Reader.WaitToReadAsync(cancellationToken))
            {
                if (_output.Reader.TryRead(out var line))
                    return line;
            }
            return null;
        }

        public int? ExitCode
        {
            get
            {
                try { return _process.HasExited ? _process.ExitCode : null; }
                catch (InvalidOperationException) { return null; }
            }
        }

        public string ErrorTail
        {
            get { lock (_errorTail) return string.Join(Environment.NewLine, _errorTail); }
        }

        public async Task KillAsync()
        {
            Kill(_process);
            try
            {
                using var wait = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await _process.WaitForExitAsync(wait.Token);
                await _readers.WaitAsync(wait.Token);
            }
            catch (Exception) { /* beendet oder nicht mehr erreichbar */ }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
            Kill(_process);
            _process.Dispose();
        }
    }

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
