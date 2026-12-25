using System.Text.RegularExpressions;

namespace StudyScope.Tests.Localization;

/// <summary>Endgültiges Löschen läuft nur über die Rückfrage (<c>ConfirmDeleteDialog</c>), nie direkt über einen Knopf.</summary>
[TestFixture]
public class ConfirmDeleteTests
{
    private static string Read(string component) =>
        File.ReadAllText(Path.Combine(Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", "..", "..")),
            "StudyScope.UI", "Components", component + ".razor"));

    [TestCase("SidebarPanel", "DocVm.DeleteProfileAsync", "DeleteProfileAsync")]
    [TestCase("FlashcardView", "FlashVm.ClearFlashcardsAsync", "ClearCardsAsync")]
    [TestCase("MindmapView", "MapVm.DeleteAsync", "DeleteAsync")]
    [TestCase("PresentationView", "PresVm.DeleteAsync", "DeleteAsync")]
    [TestCase("ChatArea", "ChatVm.ClearConversation", "ClearConversation")]
    [TestCase("QuizView", "QuizVm.ResetTopicQuestionsAsync", "DiscardQuestionsAsync")]
    public void Deleting_NeedsConfirmation(string component, string call, string handler)
    {
        var text = Read(component);
        Assert.Multiple(() =>
        {
            // Der Aufruf steht genau einmal, und zwar in der Methode, die nur der Dialog auslöst
            Assert.That(Regex.Matches(text, Regex.Escape(call) + @"\b"), Has.Count.EqualTo(1));
            Assert.That(text, Does.Match($@"<ConfirmDeleteDialog [^@]*(@[^""]*""[^>]*?)?OnConfirm=""{handler}"""));
            Assert.That(text, Does.Match($@"(void|Task) {handler}\(\)[^}}]*(\}}[^}}]*)?{Regex.Escape(call)}"));
            Assert.That(text, Does.Not.Match($@"@onclick=""(\(\) => )?{handler}\b"));
        });
    }

    /// <summary>Enter oder Leertaste dürfen nicht versehentlich löschen, Tasten nicht auf die Ansicht dahinter wirken.</summary>
    [Test]
    public void Dialog_FocusesCancel_AndKeepsKeys()
    {
        var text = Read("ConfirmDeleteDialog");
        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("\"studyScopeLayout.focusElementLater\", \"ss-confirmdelete-cancel\""));
            Assert.That(text, Does.Contain("@onkeydown:stopPropagation=\"true\""));
            Assert.That(text, Does.Contain("UiStrings.ConfirmDelete_CannotUndo"));
        });
    }
}
