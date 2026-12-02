using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Speichern-Dialog unter Linux über <c>GtkFileChooserNative</c> (GTK 3.20+) – wie Photino, aber zusätzlich mit
/// <c>gtk_file_chooser_set_current_name</c> (Namensvorschlag). Bewusst nur Funktionen mit fester Parameterliste
/// (kein variadisches <c>gtk_file_chooser_dialog_new</c>). Beschriftungen „Abbrechen“/„Speichern“ kommen aus GTK
/// selbst (in der Systemsprache). Muss auf dem GTK-Hauptthread laufen (in der App über <c>PhotinoWindow.Invoke</c>).
/// </summary>
[SupportedOSPlatform("linux")]
internal static class GtkSaveFileDialog
{
    private const string Gtk = "libgtk-3.so.0";
    private const string GObject = "libgobject-2.0.so.0";
    private const string GLib = "libglib-2.0.so.0";

    private const int ActionSave = 1;          // GTK_FILE_CHOOSER_ACTION_SAVE
    private const int ResponseAccept = -3;     // GTK_RESPONSE_ACCEPT
    private const int GTrue = 1;               // gboolean ist ein int – nie als bool marshallen

    /// <summary>Zeigt den Dialog; null = abgebrochen. Fehlt GTK, kommt eine Ausnahme (DllNotFound o. Ä.).</summary>
    public static string? Show(SaveFileRequest request)
    {
        var chooser = CreateConfigured(request);
        try
        {
            return gtk_native_dialog_run(chooser) == ResponseAccept
                ? TakeString(gtk_file_chooser_get_filename(chooser))
                : null;
        }
        finally
        {
            g_object_unref(chooser);
        }
    }

    /// <summary>
    /// Nur für Tests: GTK starten (braucht eine Anzeige). false = keine Anzeige oder kein GTK.
    /// </summary>
    internal static bool TryInitForTests()
    {
        try { return gtk_init_check(IntPtr.Zero, IntPtr.Zero) != 0; }
        catch (DllNotFoundException) { return false; }
        catch (EntryPointNotFoundException) { return false; }
    }

    /// <summary>Nur für Tests: richtet den Dialog ein, ohne ihn anzuzeigen, und liest Name und Ordner zurück.</summary>
    internal static (string? FileName, string? Folder) ConfigureAndReadBack(SaveFileRequest request)
    {
        var chooser = CreateConfigured(request);
        try
        {
            // Den Ordner übernimmt GTK asynchron – kurz die Ereignisschleife laufen lassen
            for (var i = 0; i < 1000 && gtk_events_pending() != 0; i++)
                gtk_main_iteration_do(0);
            return (TakeString(gtk_file_chooser_get_current_name(chooser)),
                    TakeString(gtk_file_chooser_get_current_folder(chooser)));
        }
        finally
        {
            g_object_unref(chooser);
        }
    }

    private static IntPtr CreateConfigured(SaveFileRequest request)
    {
        var chooser = gtk_file_chooser_native_new(request.Title, IntPtr.Zero, ActionSave, null, null);
        if (chooser == IntPtr.Zero)
            throw new InvalidOperationException("gtk_file_chooser_native_new lieferte keinen Dialog.");

        gtk_native_dialog_set_modal(chooser, GTrue);
        gtk_file_chooser_set_do_overwrite_confirmation(chooser, GTrue);

        foreach (var (name, patterns) in request.GtkFilters())
        {
            var filter = gtk_file_filter_new();
            gtk_file_filter_set_name(filter, name);
            foreach (var pattern in patterns)
                gtk_file_filter_add_pattern(filter, pattern);
            gtk_file_chooser_add_filter(chooser, filter); // übernimmt die (schwebende) Referenz
        }

        if (!string.IsNullOrEmpty(request.Folder) && Directory.Exists(request.Folder))
            gtk_file_chooser_set_current_folder(chooser, request.Folder);

        gtk_file_chooser_set_current_name(chooser, request.FileName);
        return chooser;
    }

    private static string? TakeString(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return null;
        try { return Marshal.PtrToStringUTF8(ptr); }
        finally { g_free(ptr); }
    }

    [DllImport(Gtk)]
    private static extern int gtk_init_check(IntPtr argc, IntPtr argv);

    [DllImport(Gtk)]
    private static extern int gtk_events_pending();

    [DllImport(Gtk)]
    private static extern int gtk_main_iteration_do(int blocking);

    [DllImport(Gtk)]
    private static extern IntPtr gtk_file_chooser_native_new(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string title, IntPtr parent, int action,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string? acceptLabel,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string? cancelLabel);

    [DllImport(Gtk)]
    private static extern void gtk_native_dialog_set_modal(IntPtr dialog, int modal);

    [DllImport(Gtk)]
    private static extern int gtk_native_dialog_run(IntPtr dialog);

    [DllImport(Gtk)]
    private static extern void gtk_file_chooser_set_do_overwrite_confirmation(IntPtr chooser, int confirm);

    [DllImport(Gtk)]
    private static extern int gtk_file_chooser_set_current_folder(IntPtr chooser, [MarshalAs(UnmanagedType.LPUTF8Str)] string folder);

    [DllImport(Gtk)]
    private static extern void gtk_file_chooser_set_current_name(IntPtr chooser, [MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    [DllImport(Gtk)]
    private static extern IntPtr gtk_file_chooser_get_current_name(IntPtr chooser);

    [DllImport(Gtk)]
    private static extern IntPtr gtk_file_chooser_get_current_folder(IntPtr chooser);

    [DllImport(Gtk)]
    private static extern IntPtr gtk_file_chooser_get_filename(IntPtr chooser);

    [DllImport(Gtk)]
    private static extern void gtk_file_chooser_add_filter(IntPtr chooser, IntPtr filter);

    [DllImport(Gtk)]
    private static extern IntPtr gtk_file_filter_new();

    [DllImport(Gtk)]
    private static extern void gtk_file_filter_set_name(IntPtr filter, [MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    [DllImport(Gtk)]
    private static extern void gtk_file_filter_add_pattern(IntPtr filter, [MarshalAs(UnmanagedType.LPUTF8Str)] string pattern);

    [DllImport(GObject)]
    private static extern void g_object_unref(IntPtr obj);

    [DllImport(GLib)]
    private static extern void g_free(IntPtr ptr);
}
