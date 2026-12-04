using Moq;
using StudyScope.Core.Common;
using StudyScope.Core.Interfaces;
using StudyScope.Core.Localization;
using StudyScope.ViewModels.Support;

namespace StudyScope.Tests.ViewModels;

public class SupportViewModelTests
{
    private static DonationOptions All() => DonationOptions.Parse("""
        {
          "paypalUrl": "https://example.org/paypal",
          "kofiUrl": "https://example.org/kofi",
          "bankTransfer": { "accountHolder": "Testperson", "iban": "DE89370400440532013000", "reference": "Spende StudyScope" },
          "cardUrl": "https://example.org/karte"
        }
        """);

    [Test]
    public void FirstMethod_IsPreselected()
    {
        var vm = new SupportViewModel(All(), Mock.Of<IExternalLinkOpener>());
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.PayPal));
        Assert.That(vm.CanContinue, Is.True);
        Assert.That(vm.Step, Is.EqualTo(SupportStep.Choose));
    }

    [Test]
    public void NoMethods_CannotContinue()
    {
        var vm = new SupportViewModel(DonationOptions.Empty, Mock.Of<IExternalLinkOpener>());
        Assert.That(vm.Selected, Is.Null);
        Assert.That(vm.CanContinue, Is.False);
        Assert.That(vm.HandleKey("ArrowRight"), Is.False);
    }

    [Test]
    public void ArrowKeys_WrapAround_HomeEnd()
    {
        var vm = new SupportViewModel(All(), Mock.Of<IExternalLinkOpener>());
        Assert.That(vm.HandleKey("ArrowRight"), Is.True);
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.KoFi));
        vm.HandleKey("ArrowDown");
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.BankTransfer));
        vm.HandleKey("End");
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.Card));
        vm.HandleKey("ArrowRight");
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.PayPal));
        vm.HandleKey("ArrowLeft");
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.Card));
        vm.HandleKey("Home");
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.PayPal));
        Assert.That(vm.HandleKey("a"), Is.False);
    }

    [Test]
    public void RightToLeft_ArrowLeftMovesForward()
    {
        var vm = new SupportViewModel(All(), Mock.Of<IExternalLinkOpener>());
        vm.HandleKey(TextDirection.LogicalArrowKey("ArrowLeft", rightToLeft: true));
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.KoFi));
    }

    [Test]
    public void Continue_WithLink_OpensOnlyThatUrl()
    {
        var opener = new Mock<IExternalLinkOpener>();
        opener.Setup(o => o.OpenUrl(It.IsAny<string>())).Returns(true);
        var vm = new SupportViewModel(All(), opener.Object);
        vm.Select(DonationMethod.Card);
        vm.Continue();
        opener.Verify(o => o.OpenUrl("https://example.org/karte"), Times.Once);
        opener.VerifyNoOtherCalls();
        Assert.That(vm.OpenFailed, Is.False);
        Assert.That(vm.Step, Is.EqualTo(SupportStep.Choose));
    }

    [Test]
    public void Continue_BrowserFails_ShowsAddress_AndKeepsItOnSameTile()
    {
        var opener = new Mock<IExternalLinkOpener>();
        opener.Setup(o => o.OpenUrl(It.IsAny<string>())).Returns(false);
        var vm = new SupportViewModel(All(), opener.Object);
        vm.Continue();
        Assert.That(vm.OpenFailed, Is.True);
        Assert.That(vm.FailedUrl, Is.EqualTo("https://example.org/paypal"));
        vm.Select(DonationMethod.PayPal); // Klick nach Enter auf derselben Kachel
        Assert.That(vm.OpenFailed, Is.True);
        vm.Select(DonationMethod.KoFi);
        Assert.That(vm.OpenFailed, Is.False);
    }

    [Test]
    public void BankTransfer_ShowsDetails_WithoutOpeningAnything()
    {
        var opener = new Mock<IExternalLinkOpener>();
        var vm = new SupportViewModel(All(), opener.Object);
        vm.Select(DonationMethod.BankTransfer);
        vm.Continue();
        Assert.That(vm.Step, Is.EqualTo(SupportStep.BankTransfer));
        Assert.That(vm.Options.BankTransfer!.IbanFormatted, Is.EqualTo("DE89 3704 0044 0532 0130 00"));
        Assert.That(vm.Options.BankTransfer.IbanCompact, Is.EqualTo("DE89370400440532013000"));
        opener.VerifyNoOtherCalls();
        vm.Back();
        Assert.That(vm.Step, Is.EqualTo(SupportStep.Choose));
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.BankTransfer));
    }

    [Test]
    public void Continue_KoFi_OpensKoFiUrl()
    {
        var opener = new Mock<IExternalLinkOpener>();
        opener.Setup(o => o.OpenUrl(It.IsAny<string>())).Returns(true);
        var vm = new SupportViewModel(All(), opener.Object);
        vm.Select(DonationMethod.KoFi);
        vm.Continue();
        opener.Verify(o => o.OpenUrl("https://example.org/kofi"), Times.Once);
        opener.VerifyNoOtherCalls();
    }

    [Test]
    public void Select_UnavailableMethod_IsIgnored()
    {
        var options = DonationOptions.Parse("""{ "paypalUrl": "https://example.org/paypal" }""");
        var vm = new SupportViewModel(options, Mock.Of<IExternalLinkOpener>());
        vm.Select(DonationMethod.Card);
        Assert.That(vm.Selected, Is.EqualTo(DonationMethod.PayPal));
    }
}
