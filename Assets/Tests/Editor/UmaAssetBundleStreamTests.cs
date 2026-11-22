using System;
using System.IO;
using System.Runtime.Serialization;
using NUnit.Framework;

public class UmaAssetBundleStreamTests
{
    string directory, path;
    Config saved;
    readonly byte[] key = { 11, 21, 31, 41, 51, 61, 71, 81 };
    byte[] plain;

    [SetUp]
    public void Setup()
    {
        saved = Config.Instance;
        // No Config constructor or original Config.json writes in this decoder fixture.
        Config.Instance = (Config)FormatterServices.GetUninitializedObject(typeof(Config));
        Config.Instance.ABKey = new byte[] { 1 };
        directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "UmaBundleStream-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory); path = System.IO.Path.Combine(directory, "fixture.bundle");
        plain = new byte[299]; var encoded = new byte[plain.Length];
        for (int i = 0; i < plain.Length; i++)
        {
            plain[i] = (byte)(i * 37 + 3);
            encoded[i] = i < 256 ? plain[i] : (byte)(plain[i] ^ key[i % key.Length]);
        }
        File.WriteAllBytes(path, encoded);
    }

    [TearDown]
    public void Cleanup()
    {
        Config.Instance = saved;
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }

    [Test]
    public void NonzeroDestinationOffsetDecryptsOnlyTheReturnedRange()
    {
        using var stream = new UmaAssetBundleStream(path, key);
        stream.Position = 260;
        var buffer = new byte[40]; for (int i = 0; i < buffer.Length; i++) buffer[i] = 203;
        int count = stream.Read(buffer, 7, 19);
        Assert.That(count, Is.EqualTo(19));
        for (int i = 0; i < buffer.Length; i++)
            Assert.That(buffer[i], Is.EqualTo(i >= 7 && i < 26 ? plain[260 + i - 7] : (byte)203), "byte " + i);
    }

    [Test]
    public void ShortReadAndEndOfFileNeverModifyUnreturnedBytes()
    {
        using var stream = new UmaAssetBundleStream(path, key);
        stream.Position = 294;
        var buffer = new byte[24]; for (int i = 0; i < buffer.Length; i++) buffer[i] = 203;
        Assert.That(stream.Read(buffer, 4, 16), Is.EqualTo(5));
        for (int i = 0; i < buffer.Length; i++)
            Assert.That(buffer[i], Is.EqualTo(i >= 4 && i < 9 ? plain[294 + i - 4] : (byte)203), "byte " + i);
        var before = (byte[])buffer.Clone();
        Assert.That(stream.Read(buffer, 0, buffer.Length), Is.Zero);
        Assert.That(buffer, Is.EqualTo(before));
    }

    [Test]
    public void HeaderBoundaryAndChunkedSeeksAreByteIdenticalToWholeRead()
    {
        var actual = new byte[plain.Length];
        using (var stream = new UmaAssetBundleStream(path, key))
        {
            Assert.That(stream.Read(actual, 0, 253), Is.EqualTo(253));
            Assert.That(stream.Read(actual, 253, 11), Is.EqualTo(11));
            Assert.That(stream.Read(actual, 264, actual.Length - 264), Is.EqualTo(actual.Length - 264));
            stream.Position = 251;
            var repeat = new byte[22];
            Assert.That(stream.Read(repeat, 0, repeat.Length), Is.EqualTo(repeat.Length));
            for (int i = 0; i < repeat.Length; i++) Assert.That(repeat[i], Is.EqualTo(plain[251 + i]));
        }
        Assert.That(actual, Is.EqualTo(plain));
    }
}
