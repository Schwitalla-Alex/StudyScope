using System.Text;
using StudyScope.Core.Interfaces;
using UglyToad.PdfPig;

namespace StudyScope.Infrastructure.Services;

/// <summary>
/// Dokumenten-Parser-Dienst für .pdf-, .txt- und .csv-Dateien zum Extrahieren von Textstellen (Chunks).
/// </summary>
public class DocumentService : IDocumentService
{
    public async Task<int> GetChunkCountAsync(string filePath)
    {
        var chunks = await ExtractChunksAsync(filePath);
        return chunks.Count;
    }

    public Task<List<string>> ExtractChunksAsync(string filePath, int maxWordsPerChunk = 250)
    {
        return Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return new List<string>();

            var extension = Path.GetExtension(filePath)?.ToLowerInvariant();

            return extension switch
            {
                ".txt" => ExtractFromTxt(filePath, maxWordsPerChunk),
                ".csv" => ExtractFromCsv(filePath, maxWordsPerChunk),
                ".pdf" => ExtractFromPdf(filePath, maxWordsPerChunk),
                _ => ExtractFromPdf(filePath, maxWordsPerChunk)
            };
        });
    }

    private static List<string> ExtractFromPdf(string filePath, int maxWordsPerChunk)
    {
        var fullTextBuilder = new StringBuilder();

        try
        {
            using var document = PdfDocument.Open(filePath);
            foreach (var page in document.GetPages())
            {
                if (!string.IsNullOrWhiteSpace(page.Text))
                {
                    fullTextBuilder.AppendLine(page.Text);
                }
            }
        }
        catch
        {
            return new List<string>();
        }

        return SplitIntoChunks(fullTextBuilder.ToString(), maxWordsPerChunk);
    }

    private static List<string> ExtractFromTxt(string filePath, int maxWordsPerChunk)
    {
        try
        {
            var text = File.ReadAllText(filePath, Encoding.UTF8);
            return SplitIntoChunks(text, maxWordsPerChunk);
        }
        catch
        {
            return new List<string>();
        }
    }

    private static List<string> ExtractFromCsv(string filePath, int maxWordsPerChunk)
    {
        try
        {
            var lines = File.ReadAllLines(filePath, Encoding.UTF8)
                            .Where(l => !string.IsNullOrWhiteSpace(l))
                            .ToList();

            if (!lines.Any())
                return new List<string>();

            var header = lines.First();
            var result = new List<string>();
            var currentChunk = new StringBuilder();
            var currentWordCount = 0;

            currentChunk.AppendLine($"[CSV-Spalten: {header}]");

            foreach (var line in lines.Skip(1))
            {
                var lineWordCount = line.Split(new[] { ' ', ';', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

                if (currentWordCount + lineWordCount > maxWordsPerChunk && currentWordCount > 0)
                {
                    result.Add(currentChunk.ToString().Trim());
                    currentChunk.Clear();
                    currentChunk.AppendLine($"[CSV-Spalten: {header}]");
                    currentWordCount = 0;
                }

                currentChunk.AppendLine(line);
                currentWordCount += lineWordCount;
            }

            if (currentChunk.Length > 0)
            {
                result.Add(currentChunk.ToString().Trim());
            }

            return result;
        }
        catch
        {
            return new List<string>();
        }
    }

    public static List<string> SplitIntoChunks(string text, int maxWordsPerChunk = 250)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(text))
            return result;

        var words = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
            return result;

        if (!StudyScope.Core.Common.CjkText.ContainsCjk(text))
        {
            for (int i = 0; i < words.Length; i += maxWordsPerChunk)
            {
                var chunkWords = words.Skip(i).Take(maxWordsPerChunk);
                result.Add(string.Join(" ", chunkWords));
            }
            return result;
        }

        return SplitCjkIntoChunks(words, maxWordsPerChunk);
    }

    /// <summary>
    /// Chinesisch/Japanisch (keine Leerzeichen zwischen Wörtern): Umfang in Sprecheinheiten (ein Zeichen = ½ Wort,
    /// 250 Wörter ≈ 500 Zeichen). Lange Folgen werden bevorzugt nach Satzenden (。！？) geteilt, sonst hart an der Grenze.
    /// </summary>
    private static List<string> SplitCjkIntoChunks(string[] words, int maxWordsPerChunk)
    {
        // Stücke: Wörter an Leerraum; CJK-Wörter zusätzlich nach Satzenden geteilt (ohne Leerzeichen wieder verbunden)
        var pieces = new List<(string Text, double Units, bool SpaceBefore)>();
        foreach (var word in words)
        {
            var first = true;
            foreach (var sentence in SplitSentences(word))
            {
                pieces.Add((sentence, Math.Max(StudyScope.Core.Common.CjkText.SpeechUnits(sentence), 0.5), first));
                first = false;
            }
        }

        var result = new List<string>();
        var current = new StringBuilder();
        double units = 0;
        foreach (var (piece, pieceUnits, spaceBefore) in pieces)
        {
            if (units > 0 && units + pieceUnits > maxWordsPerChunk)
            {
                result.Add(current.ToString());
                current.Clear();
                units = 0;
            }
            // Ein Satz allein über der Grenze: hart teilen (2 Zeichen je Wort)
            var rest = piece;
            while (units == 0 && StudyScope.Core.Common.CjkText.SpeechUnits(rest) > maxWordsPerChunk)
            {
                var cut = Math.Min(rest.Length, (int)(maxWordsPerChunk / StudyScope.Core.Common.CjkText.WordsPerCharacter));
                if (cut < rest.Length && char.IsHighSurrogate(rest[cut - 1])) cut--;
                result.Add(rest[..cut]);
                rest = rest[cut..];
            }
            if (rest.Length == 0) continue;
            if (current.Length > 0 && spaceBefore) current.Append(' ');
            current.Append(rest);
            units += units == 0 && rest.Length != piece.Length ? StudyScope.Core.Common.CjkText.SpeechUnits(rest) : pieceUnits;
        }
        if (current.Length > 0) result.Add(current.ToString());
        return result;
    }

    private static IEnumerable<string> SplitSentences(string word)
    {
        var start = 0;
        for (var i = 0; i < word.Length; i++)
        {
            if (word[i] is '。' or '！' or '？' && i + 1 < word.Length)
            {
                yield return word[start..(i + 1)];
                start = i + 1;
            }
        }
        if (start < word.Length) yield return word[start..];
    }
}