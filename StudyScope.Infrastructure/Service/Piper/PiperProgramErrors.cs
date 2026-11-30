using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using StudyScope.Core.Localization;
using StudyScope.Infrastructure.Resources;

namespace StudyScope.Infrastructure.Services;

/// <summary>Benutzertext und technische Einzelheiten zu einem fehlgeschlagenen Programmlauf der Offline-Stimme.</summary>
public sealed record PiperProgramError(string Message, string Detail);

/// <summary>
/// Übersetzt typische Fehler beim Start bzw. Lauf von <c>piper_exe</c> in Sätze mit Handlungsempfehlung – gemeinsam
/// für das Erzeugen (<see cref="PiperTextToSpeechService"/>) und den Probelauf nach dem Entpacken
/// (<see cref="PiperVoiceManager"/>).
/// <list type="bullet">
/// <item>Windows: 0xC0000135/0xC000007B → Visual-C++-Laufzeit fehlt.</item>
/// <item>Linux: „version `GLIBC_…' not found“ → System zu alt; „error while loading shared libraries“ bzw. Rückgabewert
/// 127 → Bibliothek fehlt; 126 bzw. Startfehler EACCES → nicht ausführbar (Ordner mit <c>noexec</c>); Rückgabewert
/// über 128 → vom System beendet (Signal, z. B. Speicher voll).</item>
/// </list>
/// </summary>
public static partial class PiperProgramErrors
{
    /// <summary>Linux-Fehlernummern beim Start (errno).</summary>
    private const int ENOENT = 2, ENOEXEC = 8, EACCES = 13;

    /// <summary>Fehlerausgabe des Laders, wenn die glibc bzw. libstdc++ zu alt ist.</summary>
    [GeneratedRegex(@"version [`'‘]?(GLIBC(?:XX)?_[0-9.]+)['’]? not found", RegexOptions.CultureInvariant)]
    private static partial Regex VersionNotFound();

    /// <summary>Fehlerausgabe des Laders, wenn eine Bibliothek fehlt.</summary>
    [GeneratedRegex(@"error while loading shared libraries: ([^:\s]+)", RegexOptions.CultureInvariant)]
    private static partial Regex LibraryMissing();

    /// <summary>Fehler aus Rückgabewert und Fehlerausgabe eines beendeten Programmlaufs.</summary>
    public static PiperProgramError ForExitCode(ProcessRunResult run)
    {
        var code = unchecked((uint)run.ExitCode);
        var tail = run.ErrorTail ?? string.Empty;
        if (code is 0xC0000135 or 0xC000007B)
            return new(InfraStrings.Piper_RuntimeFailed, $"0x{code:X8} {tail}".Trim());

        var text = run.ExitCode < 0 ? $"0x{code:X8}" : run.ExitCode.ToString(CultureInfo.InvariantCulture);
        var detail = $"{text} {tail}".Trim();

        if (VersionNotFound().Match(tail) is { Success: true } version)
            return new(Loc.Format(InfraStrings.Piper_LinuxTooOld, ("requirement", version.Groups[1].Value)), detail);
        if (LibraryMissing().Match(tail) is { Success: true } library)
            return new(Loc.Format(InfraStrings.Piper_LinuxLibraryMissing, ("library", library.Groups[1].Value)), detail);

        if (!OperatingSystem.IsWindows() && run.ExitCode > 0)
        {
            if (run.ExitCode == 127)
                return new(Loc.Format(InfraStrings.Piper_LinuxLibraryMissing, ("library", "?")), detail);
            if (run.ExitCode == 126)
                return new(InfraStrings.Piper_LinuxNotExecutable, detail);
            if (run.ExitCode > 128 && run.ExitCode < 160)
                return new(Loc.Format(InfraStrings.Piper_LinuxSignal, ("signal", run.ExitCode - 128)), detail);
        }

        return new(Loc.Format(InfraStrings.Piper_Failed, ("code", text)), tail);
    }

    /// <summary>Fehler, wenn sich das Programm gar nicht starten ließ (<see cref="Win32Exception"/> aus <c>Process.Start</c>).</summary>
    /// <param name="executable">Pfad des Programms: „nicht gefunden“ trotz vorhandener Datei heißt unter Linux, dass der
    /// Lader des Programms fehlt (System ohne glibc).</param>
    public static PiperProgramError ForStartFailure(Win32Exception ex, string? executable = null)
    {
        if (!OperatingSystem.IsWindows())
        {
            switch (ex.NativeErrorCode)
            {
                case EACCES:
                    return new(InfraStrings.Piper_LinuxNotExecutable, ex.Message);
                case ENOEXEC:
                    return new(InfraStrings.Piper_LinuxWrongSystem, ex.Message);
                case ENOENT when executable != null && File.Exists(executable):
                    // Datei ist da, aber ihr Lader fehlt (z. B. System ohne glibc wie Alpine)
                    return new(InfraStrings.Piper_LinuxWrongSystem, ex.Message);
            }
        }
        return new(InfraStrings.Piper_StartFailed, ex.Message);
    }

    /// <summary>
    /// Linux: Version der glibc dieses Systems (<c>gnu_get_libc_version</c> aus <c>libc.so.6</c>); null unter anderen
    /// Systemen oder ohne glibc (z. B. musl) – dann entscheidet der Probelauf nach dem Entpacken.
    /// </summary>
    public static Version? CurrentGlibcVersion()
    {
        if (!OperatingSystem.IsLinux())
            return null;
        try
        {
            if (!NativeLibrary.TryLoad("libc.so.6", out var handle))
                return null;
            if (!NativeLibrary.TryGetExport(handle, "gnu_get_libc_version", out var export))
                return null;
            var function = Marshal.GetDelegateForFunctionPointer<GetLibcVersion>(export);
            return ParseGlibcVersion(Marshal.PtrToStringAnsi(function()));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException or MarshalDirectiveException)
        {
            return null;
        }
    }

    /// <summary>„2.39“ bzw. „2.35-0ubuntu3“ → Version; ungültig → null.</summary>
    public static Version? ParseGlibcVersion(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        var match = Regex.Match(text, @"^\s*(\d+)\.(\d+)");
        return match.Success
            && int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var major)
            && int.TryParse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var minor)
            ? new Version(major, minor)
            : null;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr GetLibcVersion();
}
