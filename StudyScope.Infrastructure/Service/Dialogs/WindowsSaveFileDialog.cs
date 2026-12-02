using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Speichern-Dialog unter Windows über die Shell-Schnittstelle <c>IFileSaveDialog</c> (COM) – wie Photino,
/// aber zusätzlich mit <c>SetFileName</c> (Namensvorschlag) und <c>SetDefaultExtension</c>.
/// Muss auf einem STA-Thread laufen (in der App: UI-Thread über <c>PhotinoWindow.Invoke</c>).
/// </summary>
[SupportedOSPlatform("windows")]
internal static class WindowsSaveFileDialog
{
    private static readonly Guid ClsidFileSaveDialog = new("C0B4E2F3-BA21-4773-8DBA-335EC946EB8B");

    private const uint FosOverwritePrompt = 0x2;
    private const uint FosNoChangeDir = 0x8;
    private const uint FosForceFileSystem = 0x40;
    private const uint FosPathMustExist = 0x800;
    private const uint SigdnFileSysPath = 0x80058000;
    private const int ErrorCancelled = unchecked((int)0x800704C7);

    /// <summary>Zeigt den Dialog; null = abgebrochen. Fehler der Shell kommen als Ausnahme.</summary>
    public static string? Show(SaveFileRequest request, IntPtr owner)
    {
        var dialog = Create();
        try
        {
            Configure(dialog, request);
            var hr = dialog.Show(owner);
            if (hr == ErrorCancelled)
                return null;
            Marshal.ThrowExceptionForHR(hr);

            dialog.GetResult(out var item);
            try { return GetPath(item); }
            finally { Marshal.ReleaseComObject(item); }
        }
        finally
        {
            Marshal.ReleaseComObject(dialog);
        }
    }

    /// <summary>
    /// Nur für Tests: richtet den Dialog ein, ohne ihn anzuzeigen, und liest Dateiname, Ordner und Filter zurück –
    /// prüft so die COM-Schnittstelle (Reihenfolge der Methoden) auf einem echten System.
    /// </summary>
    internal static (string FileName, string? Folder, uint FileTypeIndex) ConfigureAndReadBack(SaveFileRequest request)
    {
        var dialog = Create();
        try
        {
            Configure(dialog, request);
            dialog.GetFileName(out var namePtr);
            var name = TakeString(namePtr) ?? string.Empty;

            string? folder = null;
            if (dialog.GetFolder(out var folderItem) == 0 && folderItem != null)
            {
                try { folder = GetPath(folderItem); }
                finally { Marshal.ReleaseComObject(folderItem); }
            }

            dialog.GetFileTypeIndex(out var index);
            return (name, folder, index);
        }
        finally
        {
            Marshal.ReleaseComObject(dialog);
        }
    }

    private static IFileDialog Create()
    {
        var type = Type.GetTypeFromCLSID(ClsidFileSaveDialog, throwOnError: true)!;
        return (IFileDialog)Activator.CreateInstance(type)!;
    }

    private static void Configure(IFileDialog dialog, SaveFileRequest request)
    {
        dialog.GetOptions(out var options);
        dialog.SetOptions(options | FosOverwritePrompt | FosNoChangeDir | FosForceFileSystem | FosPathMustExist);
        dialog.SetTitle(request.Title);

        var specs = request.WindowsFilterSpecs()
            .Select(s => new ComdlgFilterSpec { Name = s.Name, Spec = s.Spec })
            .ToArray();
        if (specs.Length > 0)
        {
            dialog.SetFileTypes((uint)specs.Length, specs);
            dialog.SetFileTypeIndex(1);
        }

        if (request.Extension.Length > 0)
            dialog.SetDefaultExtension(request.Extension);

        if (!string.IsNullOrEmpty(request.Folder) && Directory.Exists(request.Folder)
            && SHCreateItemFromParsingName(request.Folder, IntPtr.Zero, typeof(IShellItem).GUID, out var folder) == 0)
        {
            try { dialog.SetFolder(folder); }
            finally { Marshal.ReleaseComObject(folder); }
        }

        dialog.SetFileName(request.FileName);
    }

    private static string? GetPath(IShellItem item)
    {
        item.GetDisplayName(SigdnFileSysPath, out var ptr);
        return TakeString(ptr);
    }

    private static string? TakeString(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return null;
        try { return Marshal.PtrToStringUni(ptr); }
        finally { Marshal.FreeCoTaskMem(ptr); }
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = true)]
    private static extern int SHCreateItemFromParsingName(
        [MarshalAs(UnmanagedType.LPWStr)] string path,
        IntPtr bindContext,
        [MarshalAs(UnmanagedType.LPStruct)] Guid riid,
        out IShellItem item);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ComdlgFilterSpec
    {
        [MarshalAs(UnmanagedType.LPWStr)] public string Name;
        [MarshalAs(UnmanagedType.LPWStr)] public string Spec;
    }

    // Reihenfolge der Methoden = Vtable von IModalWindow + IFileDialog (shobjidl_core.h), nicht ändern.
    [ComImport, Guid("42f85136-db7e-439c-85f1-e4075d135fc8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IFileDialog
    {
        [PreserveSig] int Show(IntPtr owner);
        void SetFileTypes(uint count, [In, MarshalAs(UnmanagedType.LPArray)] ComdlgFilterSpec[] specs);
        void SetFileTypeIndex(uint index);
        void GetFileTypeIndex(out uint index);
        void Advise(IntPtr events, out uint cookie);
        void Unadvise(uint cookie);
        void SetOptions(uint options);
        void GetOptions(out uint options);
        void SetDefaultFolder(IShellItem item);
        void SetFolder(IShellItem item);
        [PreserveSig] int GetFolder(out IShellItem item);
        void GetCurrentSelection(out IShellItem item);
        void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string name);
        void GetFileName(out IntPtr name);
        void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string title);
        void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string text);
        void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string label);
        void GetResult(out IShellItem item);
        void AddPlace(IShellItem item, int place);
        void SetDefaultExtension([MarshalAs(UnmanagedType.LPWStr)] string extension);
        void Close(int hr);
        void SetClientGuid(ref Guid guid);
        void ClearClientData();
        void SetFilter(IntPtr filter);
    }

    [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItem
    {
        void BindToHandler(IntPtr bindContext, ref Guid handler, ref Guid riid, out IntPtr result);
        void GetParent(out IShellItem parent);
        void GetDisplayName(uint sigdn, out IntPtr name);
        void GetAttributes(uint mask, out uint attributes);
        void Compare(IShellItem other, uint hint, out int order);
    }
}
