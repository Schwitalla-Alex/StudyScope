// Übernommen aus Topten.RichTextKit (Apache-2.0), https://github.com/toptensoftware/RichTextKit,
// Commit 3fd04bccf9c35c9b8925722eb6ecbdb24f4580db. Geändert für StudyScope: Typen internal, #nullable disable;
// sonst unverändert. Lizenz: ThirdParty/RichTextKit/LICENSE, Hinweis in THIRD-PARTY-NOTICES.md.
#nullable disable
// Nur die Konstanten, die UnicodeTrie zum Lesen braucht (der Builder selbst wird nicht übernommen).
namespace Topten.RichTextKit
{
    internal static class UnicodeTrieBuilder
    {
        internal const int SHIFT_1 = 6 + 5;
        internal const int SHIFT_2 = 5;
        const int SHIFT_1_2 = SHIFT_1 - SHIFT_2;
        internal const int OMITTED_BMP_INDEX_1_LENGTH = 0x10000 >> SHIFT_1;
        const int INDEX_2_BLOCK_LENGTH = 1 << SHIFT_1_2;
        internal const int INDEX_2_MASK = INDEX_2_BLOCK_LENGTH - 1;
        const int DATA_BLOCK_LENGTH = 1 << SHIFT_2;
        internal const int DATA_MASK = DATA_BLOCK_LENGTH - 1;
        internal const int INDEX_SHIFT = 2;
        internal const int DATA_GRANULARITY = 1 << INDEX_SHIFT;
        internal const int LSCP_INDEX_2_OFFSET = 0x10000 >> SHIFT_2;
        const int LSCP_INDEX_2_LENGTH = 0x400 >> SHIFT_2;
        const int INDEX_2_BMP_LENGTH = LSCP_INDEX_2_OFFSET + LSCP_INDEX_2_LENGTH;
        const int UTF8_2B_INDEX_2_OFFSET = INDEX_2_BMP_LENGTH;
        const int UTF8_2B_INDEX_2_LENGTH = 0x800 >> 6;
        internal const int INDEX_1_OFFSET = UTF8_2B_INDEX_2_OFFSET + UTF8_2B_INDEX_2_LENGTH;
    }
}
