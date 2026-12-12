using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LiveMovieTests
{
    private readonly List<Object> objects = new List<Object>();
    [TearDown] public void TearDown() { foreach (var value in objects) if (value != null) Object.DestroyImmediate(value); objects.Clear(); }
    private Texture2D Texture(int width = 16, int height = 8, FilterMode filter = FilterMode.Point)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, true) { filterMode = filter };
        objects.Add(texture); return texture;
    }
    private LiveMovieData Data(bool loop = false, int loops = 0)
        => new LiveMovieData { Name = "authored", ImageCount = 2, FremePerImage = 8, FremePerWidth = 4,
            ExistMaskTex = true, FrameInfo = new LiveMovieFrameInfo { Fps = 4, Count = 16,
                StartOffsetSec = 1, EndOffsetSec = .5, IsLoop = loop, StartLoopSec = 1,
                EndLoopSec = 3, LoopCount = loops, Size = new LiveMovieVector2 { x = .25, y = .5 } } };
    private LiveMovie Movie(LiveMovieData data = null, bool light = false, FilterMode filter = FilterMode.Point)
        => new LiveMovie(data ?? Data(), new[] { Texture(filter: filter), Texture(filter: filter) }, new[] { Texture(), Texture() }, light, true);

    [Test]
    public void AuthoredLightAtlasRetainsMovieCountWithoutInventingMissingStandardFrames()
    {
        // Installed metadata pathID-5485601189051997172, encoded SHA256
        //4925439c328e411141e15a8fa0942fd7f489f6a6f9dea800be78d9747c090523.
        // ALL217 installed metadata audited;11 Light atlases have this valid reduced capacity shape.
        var data = LiveMovieData.Parse("{\"Name\":\"gal_UVmovie_1051_Light\",\"ImageCount\":1,\"FremePerImage\":8,\"FremePerWidth\":2,\"FrameInfo\":{\"Fps\":20,\"Count\":40,\"StartOffsetSec\":0,\"EndOffsetSec\":0,\"IsLoop\":true,\"StartLoopSec\":0,\"EndLoopSec\":0,\"LoopCount\":0,\"Size\":{\"x\":0.5,\"y\":0.25}},\"ExistMaskTex\":false}");
        var textures = new[] { Texture() };
        var light = new LiveMovie(data, textures, null, true, true);
        light.SetImageNo(7); Assert.That(light.CurrentFrame, Is.EqualTo(7));
        Assert.That(light.Offset, Is.EqualTo(new Vector2(.5f,.75f)));
        Assert.Throws<FormatException>(() => new LiveMovie(data, textures, null, false, true));
    }
    [Test]
    public void NativeSchemaPreservesDoublesMisspelledAtlasFieldsAndValidation()
    {
        var data = LiveMovieData.Parse("{\"Name\":\"atlas\",\"ImageCount\":2,\"FremePerImage\":8,\"FremePerWidth\":4,\"ExistMaskTex\":true,\"FrameInfo\":{\"Fps\":29.97002997002997,\"Count\":16,\"Size\":{\"x\":0.25,\"y\":0.5}}}");
        Assert.That(data.FrameInfo.Fps, Is.EqualTo(29.97002997002997));
        Assert.That(data.FremePerImage, Is.EqualTo(8));
        data.FremePerWidth = 0; Assert.Throws<FormatException>(() => data.Validate());
    }
    [TestCase(true, 0, false)] [TestCase(true, 1, false)]
    [TestCase(false, 0, true)] [TestCase(false, 1, false)] [TestCase(false, 7, true)]
    public void NativePlayModeUsesMonitorQualityAndOnlyPlayLightException(bool monitor, int condition, bool light)
        => Assert.That(LiveMovie.SelectLightMode(monitor, condition), Is.EqualTo(light));

    [Test]
    public void AuthoredAtlasClockUsesTruncationOffsetReverseAndDistinctRawGetter()
    {
        var movie = Movie();
        Assert.That(movie.Sample(.5f, false).FrameIndex, Is.Zero);
        Assert.That(movie.Sample(1.74f, false).FrameIndex, Is.EqualTo(2));
        Assert.That(movie.SampleRawTime(1.74f, false).FrameIndex, Is.EqualTo(6));
        Assert.That(movie.Sample(1, true).FrameIndex, Is.EqualTo(15));
        var frame = movie.Sample(1, false, 8);
        Assert.That(frame.FrameIndex, Is.EqualTo(8)); Assert.That(frame.TextureIndex, Is.EqualTo(1));
        Assert.That(frame.Offset, Is.EqualTo(Vector2.zero)); Assert.That(frame.Scale, Is.EqualTo(new Vector2(.25f, .5f)));
        Assert.That(movie.Sample(1, false, -8).FrameIndex, Is.Zero, "Negative playStartSec is ignored natively.");
        movie.SetTime(2, false); Assert.That(movie.CurrentFrame, Is.EqualTo(4));
        var texture = movie.Texture; movie.SampleRawTime(3, false);
        Assert.That(movie.CurrentFrame, Is.EqualTo(4)); Assert.That(movie.Texture, Is.SameAs(texture), "Post sampling must not change projected-light publication.");
    }
    [Test]
    public void NativeLoopEndIsStrictAndFiniteLoopsContinueFromLoopStart()
    {
        var infinite = Movie(Data(true));
        Assert.That(infinite.SampleRawTime(3, false).FrameIndex, Is.EqualTo(12));
        Assert.That(infinite.SampleRawTime(3.25f, false).FrameIndex, Is.EqualTo(5));
        Assert.That(infinite.SampleRawTime(1, true).FrameIndex, Is.EqualTo(12));
        Assert.That(infinite.SampleRawTime(3.25f, true).FrameIndex, Is.EqualTo(11));
        var finite = Movie(Data(true, 2));
        Assert.That(finite.SampleRawTime(7, false).FrameIndex, Is.EqualTo(4));
        Assert.That(finite.SampleRawTime(7.25f, false).FrameIndex, Is.EqualTo(5));
        Assert.That(finite.IsPlaying(5.5f), Is.True); Assert.That(finite.IsPlaying(5.501f), Is.False);
        Assert.That(infinite.IsPlaying(10000), Is.True); Assert.That(infinite.IsPlaying(-1), Is.False);
    }
    [Test]
    public void BilinearHalfTexelAndLightManualAtlasUseNativeFirstTextureRules()
    {
        var movie = Movie(filter: FilterMode.Bilinear);
        var sample = movie.SampleRawTime(1.25f, false);
        Assert.That(sample.Offset, Is.EqualTo(new Vector2(.25f + 1f/32, .5f + 1f/16)));
        Assert.That(sample.Scale, Is.EqualTo(new Vector2(.25f - 1f/16, .5f - 1f/8)));
        Assert.That(sample.MaskTexture, Is.Not.Null);
        var light = Movie(light: true); light.SetImageNo(9);
        Assert.That(light.CurrentFrame, Is.EqualTo(9)); Assert.That(light.Offset, Is.EqualTo(new Vector2(.25f, 1)));
        var before = light.Texture; light.SetTime(3, true); Assert.That(light.Texture, Is.SameAs(before));
        Assert.That(light.SampleImage(12).TextureIndex, Is.Zero);
    }
    [TestCase(100, "99")] [TestCase(101, "100")] [TestCase(1000, "999")] [TestCase(1001, "1000")]
    public void NativeAtlasPathPaddingUsesTotalImageCountThresholds(int count, string last)
    {
        Assert.That(LiveMovieLibrary.TexturePath("movie", false, count-1, count), Is.EqualTo("Live/UVMovie/movie/movie_tex_"+last));
        Assert.That(LiveMovieLibrary.TexturePath("movie", true, count-1, count), Is.EqualTo("Live/UVMovie/movie/movie_tex"));
    }

    private sealed class Provider : ILiveMovieAssetProvider
    {
        public readonly Dictionary<string, Object> Assets = new Dictionary<string, Object>();
        public int Acquired, Released;
        public LiveMovieAssetLease Acquire(string path, Type type)
        { Acquired++; return new LiveMovieAssetLease(Assets[path], () => Released++); }
    }
    private Provider ProviderFor(string name)
    {
        var provider = new Provider(); var data = Data();
        var json = new TextAsset(JsonUtility.ToJson(data)); objects.Add(json);
        provider.Assets.Add(LiveMovieLibrary.DataPath(name), json);
        for (int i = 0; i < 2; i++)
        { string path = LiveMovieLibrary.TexturePath(name, false, i, 2); provider.Assets.Add(path, Texture()); provider.Assets.Add(path+"_mask", Texture()); }
        return provider;
    }
    [Test]
    public void NativeLightResourceRemapRetainsOriginalSlotsButUsesEffectiveAlwaysConditions()
    {
        var settings=LiveSettingsParser.Parse("id,type,p0,p1,p2\n4,4,first,-1,0\n5,4,keep,1,1\n6,4,last,1,0\n");
        var slots=LiveMovieLibrary.BuildSlots(settings,null,null,LiveNativeGameQuality.Light,7123);
        Assert.That(slots.Length,Is.EqualTo(3));
        Assert.That(slots[0].ResourceName,Is.EqualTo("first"));Assert.That(slots[0].LoadCondition,Is.EqualTo(-1));
        Assert.That(slots[0].ResolvedResourceName,Is.EqualTo("gal_UVmovie_7123_Light"));
        Assert.That(slots[0].EffectiveLoadCondition,Is.Zero);Assert.That(slots[0].IsLoadAlways,Is.True);Assert.That(slots[0].Admitted,Is.True);
        Assert.That(slots[1].ResolvedResourceName,Is.EqualTo("keep"));Assert.That(slots[1].EffectivePlayCondition,Is.EqualTo(1));Assert.That(slots[1].Admitted,Is.False);
        Assert.That(slots[2].Ordinal,Is.EqualTo(2));Assert.That(slots[2].ResolvedResourceName,Is.EqualTo(slots[0].ResolvedResourceName));
        var rich=LiveMovieLibrary.BuildSlots(settings,null,null,LiveNativeGameQuality.Rich,7123);
        Assert.That(rich[0].ResolvedResourceName,Is.EqualTo("first"));Assert.That(rich[0].Admitted,Is.False);
        Assert.That(rich[2].EffectiveLoadCondition,Is.EqualTo(1));
    }
    [Test]
    public void LibraryPreservesConditionalHolesExactGetterAndContextReplacement()
    {
        var provider = ProviderFor("present"); var context = new LiveMonitorSourceContext();
        var slots = new[] { new LiveMovieSlot(0,"absent",-1,0,false), new LiveMovieSlot(1,"present",1,0,true), new LiveMovieSlot(2,"never",-1,0,false) };
        using (var library = LiveMovieLibrary.Load(slots,true,provider))
        {
            Assert.That(library.Slots.Length, Is.EqualTo(3)); Assert.That(library.Slots[0], Is.Null);
            Assert.That(library.TryGetExact(1,out _), Is.True); Assert.That(library.TryGetExact(1,out _,true), Is.False);
            Assert.That(library.TryGetExact(99,out _), Is.False);
            library.Bind(context); var replacement = new ILiveMonitorMovie[0]; context.Movies = replacement;
            library.Dispose(); Assert.That(context.Movies, Is.SameAs(replacement));
        }
        Assert.That(provider.Released, Is.EqualTo(provider.Acquired));
    }
    [Test]
    public void FailedAtlasLoadReleasesPriorLeasesAndDoesNotPublishHalfLibrary()
    {
        var provider = ProviderFor("present"); provider.Assets.Remove("Live/UVMovie/present/present_tex_01_mask");
        Assert.Throws<KeyNotFoundException>(() => LiveMovieLibrary.Load(new[] {new LiveMovieSlot(0,"present",0,0,true)},true,provider));
        Assert.That(provider.Released, Is.EqualTo(provider.Acquired-1));
    }
    [Test]
    public void ConditionalLoadUsesOriginalPerformerDressAndNativeFirstMatchingSetting()
    {
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>(); objects.Add(sheet);
        sheet.monitorControlList = new List<LiveTimelineMonitorControlData>();
        var key = new LiveTimelineKeyMonitorControlData { dispID=1, DispID2=3,
            ChangeUVSettingArray = new[] { new LiveTimelineKeyMonitorControlData.ChangeUVSetting { IsChangeUVSetting=true, DispID=2,
                ConditionArray=new[] {new LiveTimelineKeyMonitorControlData.ChangeUVSetting.ChangeUVSettingCondition {CharaId=10,DressId=20,IsCheck=false}}} } };
        var group = new LiveTimelineMonitorControlData(); group.keys.Add(key); sheet.monitorControlList.Add(group);
        var selected = LiveMovieLibrary.ReferencedConditionalSlots(new[]{sheet}, new[]{new LivePerformer(10,new[]{20})});
        Assert.That(selected, Is.EquivalentTo(new[]{2,3}), "Loader ignores runtime IsCheck bit.");
        selected = LiveMovieLibrary.ReferencedConditionalSlots(new[]{sheet}, new[]{new LivePerformer(10,new[]{21})});
        Assert.That(selected, Is.EquivalentTo(new[]{1,3}));
    }
}
