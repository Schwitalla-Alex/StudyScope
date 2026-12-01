// Übernommen aus Topten.RichTextKit (Apache-2.0), https://github.com/toptensoftware/RichTextKit,
// Commit 3fd04bccf9c35c9b8925722eb6ecbdb24f4580db. Geändert für StudyScope: Typen internal, #nullable disable;
// sonst unverändert. Lizenz: ThirdParty/RichTextKit/LICENSE, Hinweis in THIRD-PARTY-NOTICES.md.
#nullable disable
// Gekürzt auf die Bidi-Daten (die übrigen Unicode-Tabellen von RichTextKit braucht StudyScope nicht).
namespace Topten.RichTextKit
{
    internal static class UnicodeClasses
    {
        static readonly UnicodeTrie _bidiTrie = new UnicodeTrie(typeof(UnicodeClasses).Assembly
            .GetManifestResourceStream("Topten.RichTextKit.Resources.BidiClasses.trie"));

        public static Directionality Directionality(int codePoint) => (Directionality)(_bidiTrie.Get(codePoint) >> 24);

        public static uint BidiData(int codePoint) => _bidiTrie.Get(codePoint);

        public static PairedBracketType PairedBracketType(int codePoint) => (PairedBracketType)((_bidiTrie.Get(codePoint) >> 16) & 0xFF);

        public static int AssociatedBracket(int codePoint) => (int)(_bidiTrie.Get(codePoint) & 0xFFFF);
    }
}
