using System.Runtime.Versioning;
using Microsoft.Win32;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Prüft, ob die Microsoft-Visual-C++-Laufzeit (v14, x64) installiert ist – die braucht das Piper-Programm unter
/// Windows (auch <c>onnxruntime.dll</c>). StudyScope liefert die Laufzeit nicht mit; fehlt sie, verweist die
/// Oberfläche auf den offiziellen Installer (<see cref="DownloadUrl"/>).
/// </summary>
public static class VcRuntimeCheck
{
    /// <summary>Offizieller Installer der aktuellen v14-Laufzeit (x64) von Microsoft.</summary>
    public const string DownloadUrl = "https://aka.ms/vc14/vc_redist.x64.exe";

    /// <summary>Registry-Schlüssel des Redistributable (64-Bit-Ansicht), Wert <c>Installed</c> = 1.</summary>
    public const string RegistryKeyPath = @"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64";

    /// <summary>Dateien, die das Programm aus dem Systemordner lädt.</summary>
    public static readonly IReadOnlyList<string> RuntimeFiles = new[] { "msvcp140.dll", "vcruntime140.dll", "vcruntime140_1.dll" };

    /// <summary>
    /// Unter Windows: laut Registry installiert (<see cref="RegistryKeyPath"/>, <c>Installed</c> = 1) und alle
    /// <see cref="RuntimeFiles"/> im Systemordner vorhanden. Andere Systeme: immer true.
    /// </summary>
    public static bool IsAvailable() => !OperatingSystem.IsWindows() || IsAvailableOnWindows();

    [SupportedOSPlatform("windows")]
    private static bool IsAvailableOnWindows()
    {
        try
        {
            using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var key = hklm.OpenSubKey(RegistryKeyPath);
            if (key?.GetValue("Installed") is not int installed || installed != 1)
                return false;
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
            return false;
        }

        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        return RuntimeFiles.All(f => File.Exists(Path.Combine(system, f)));
    }
}
