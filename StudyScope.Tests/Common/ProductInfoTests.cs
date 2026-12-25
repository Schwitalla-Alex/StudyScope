using System.Diagnostics;
using System.Reflection;
using StudyScope.Core.Common;

namespace StudyScope.Tests.Common;

/// <summary>Einheitliche Produktangaben in den Programmdateien und eine Lizenz, die GitHub erkennt.</summary>
[TestFixture]
public class ProductInfoTests
{
    [Test]
    public void Assemblies_ShareProductAndVersion()
    {
        foreach (var assembly in new[] { typeof(AppInfo).Assembly, typeof(StudyScope.Infrastructure.Services.ProfileDataService).Assembly, typeof(StudyScope.ViewModels.CleanupViewModel).Assembly })
        {
            var info = FileVersionInfo.GetVersionInfo(assembly.Location);
            Assert.Multiple(() =>
            {
                Assert.That(info.ProductName, Is.EqualTo("StudyScope"), assembly.GetName().Name);
                Assert.That(info.CompanyName, Is.EqualTo("StudyScope"), assembly.GetName().Name);
                Assert.That(info.ProductVersion, Is.EqualTo(AppInfo.Version), assembly.GetName().Name);
                Assert.That(assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()!.Version, Is.EqualTo(AppInfo.Version + ".0"));
            });
        }
    }

    [Test]
    public void License_IsTheFullApacheText()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "StudyScope.slnx"))) dir = dir.Parent;
        var text = File.ReadAllText(Path.Combine(dir!.FullName, "LICENSE"));
        Assert.That(text, Does.Contain("TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION").And.Contain("9. Accepting Warranty or Additional Liability.").And.Contain("END OF TERMS AND CONDITIONS"));
    }
}
