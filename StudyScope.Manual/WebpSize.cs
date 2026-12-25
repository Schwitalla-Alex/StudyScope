namespace StudyScope.Manual;

/// <summary>Breite und Höhe einer WebP-Datei aus dem Dateikopf – damit der Text beim Laden der Bilder nicht springt.</summary>
public static class WebpSize
{
    public static (int Width, int Height) Read(string file)
    {
        var b = new byte[30];
        using (var stream = File.OpenRead(file)) stream.ReadAtLeast(b, 30, throwOnEndOfStream: false);
        return System.Text.Encoding.ASCII.GetString(b, 12, 4) switch
        {
            "VP8 " => ((b[26] | b[27] << 8) & 0x3FFF, (b[28] | b[29] << 8) & 0x3FFF),
            "VP8L" => (1 + (b[21] | (b[22] & 0x3F) << 8), 1 + (b[22] >> 6 | b[23] << 2 | (b[24] & 0x0F) << 10)),
            "VP8X" => (1 + (b[24] | b[25] << 8 | b[26] << 16), 1 + (b[27] | b[28] << 8 | b[29] << 16)),
            _ => throw new ManualException($"Keine WebP-Datei: {Path.GetFileName(file)}"),
        };
    }
}
