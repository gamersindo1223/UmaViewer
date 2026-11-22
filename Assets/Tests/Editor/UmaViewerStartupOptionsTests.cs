using System;
using NUnit.Framework;

public class UmaViewerStartupOptionsTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("0")]
    [TestCase("true")]
    public void NormalStartupRemainsDefault(string request)
    {
        Assert.That(UmaViewerStartupOptions.ValidateDataOnlyRequest(request, true, false, false), Is.False);
    }

    [Test]
    public void PlayerBuildNeverOmitsItsBrowserFromAnEditorProcessFlag()
    {
        Assert.That(UmaViewerStartupOptions.ValidateDataOnlyRequest("1", false, true, true), Is.False);
    }

    [TestCase(false, false)]
    [TestCase(false, true)]
    [TestCase(true, false)]
    public void ScanRequestRequiresBothGuardAndLocalOnlyConfig(bool guarded, bool localOnly)
    {
        Assert.Throws<InvalidOperationException>(() =>
            UmaViewerStartupOptions.ValidateDataOnlyRequest("1", true, guarded, localOnly));
    }

    [Test]
    public void ExplicitProtectedScanCanOmitBrowserPresentation()
    {
        Assert.That(UmaViewerStartupOptions.ValidateDataOnlyRequest("1", true, true, true), Is.True);
    }
}
