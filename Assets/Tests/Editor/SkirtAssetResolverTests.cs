using System.Collections.Generic;
using Gallop;
using NUnit.Framework;

public class SkirtAssetResolverTests
{
    [TestCase("0011_00", "00", "00")]
    [TestCase("0011_01", "01", "01")]
    [TestCase("0017_01", "02", "02")]
    [TestCase("1007_02", "07", "02")]
    public void UsesTheResolvedBodyClothIdentityAndNativeCategory(string body, string clothCategory, string skirtCategory)
    {
        string directory = "3d/chara/body/bdy" + body;
        string bodyPath = directory + "/pfb_bdy" + body + "_00_2_0_1";
        string cloth = directory + "/clothes/pfb_bdy" + body + "_cloth" + clothCategory;
        string name = directory + "/clothes/ast_bdy" + body + "_skirt" + skirtCategory;
        var entry = new UmaDatabaseEntry { Name = name };
        var index = new Dictionary<string, UmaDatabaseEntry> { { name, entry } };
        Assert.That(SkirtAssetResolver.TryResolve(index, bodyPath, cloth, out var found), Is.True);
        Assert.That(found, Is.SameAs(entry));
    }

    [Test]
    public void UsesIndexedGenderSuffixWithoutSelectingAnotherBody()
    {
        string directory = "3d/chara/body/bdy0005_00";
        string name = directory + "/clothes/ast_bdy0005_00_01_skirt00";
        var entry = new UmaDatabaseEntry { Name = name };
        var index = new Dictionary<string, UmaDatabaseEntry> { { name, entry } };
        Assert.That(SkirtAssetResolver.TryResolve(index, directory + "/pfb_bdy0005_00_01_1_0_0",
            directory + "/clothes/pfb_bdy0005_00_01_cloth00", out var found), Is.True);
        Assert.That(found, Is.SameAs(entry));
    }

    [TestCase("3d/chara/body/bdy0011_01/clothes/pfb_bdy0011_01_cloth00")]
    [TestCase("3d/chara/body/bdy0011_00/clothes/pfb_bdy0011_00_bust1_cloth00")]
    [TestCase("3d/chara/head/chr1008_00/clothes/pfb_chr1008_00_cloth00")]
    [TestCase("3d/chara/body/bdy0011_00/clothes/pfb_bdy0011_00_clothx")]
    public void RejectsOtherBodyAndNonBodyClothPaths(string cloth)
    {
        Assert.That(SkirtAssetResolver.TryResolve(new Dictionary<string, UmaDatabaseEntry>(),
            "3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_1", cloth, out _), Is.False);
    }

    [Test]
    public void MissingIndexedAssetDoesNotFallBackToAnotherCostumeOrCategory()
    {
        var index = new Dictionary<string, UmaDatabaseEntry>
        {
            { "3d/chara/body/bdy0011_00/clothes/ast_bdy0011_00_skirt02", new UmaDatabaseEntry() }
        };
        Assert.That(SkirtAssetResolver.TryResolve(index, "3d/chara/body/bdy0011_00/pfb_bdy0011_00_00_2_0_1",
            "3d/chara/body/bdy0011_00/clothes/pfb_bdy0011_00_cloth00", out _), Is.False);
    }
}
