using Gallop.Live;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

/// <summary>One spoken/narrated line from a StoryTimelineTextClipData clip.</summary>
public sealed class StoryLine
{
    public int BlockIndex;
    /// <summary>Absolute frame within the timeline (previous block lengths + StartFrame).</summary>
    public int StartFrame;
    public int ClipLength;
    public int EndFrame => StartFrame + ClipLength;
    public int CharaId;
    public string Speaker;
    public string Text;
    public string VoiceSheetId;
    public int CueId;
}

/// <summary>
/// One StillTrack clip. StoryStillGroupId packs the still set and page as set*10+page; a clip
/// with StoryStillId -1 still names the set through the group, which is how most episodes
/// reference stills. Visible false is an authored hide event, not an empty clip.
/// </summary>
public sealed class StoryStill
{
    public int BlockIndex;
    /// <summary>Absolute frame within the timeline.</summary>
    public int StartFrame;
    public int ClipLength;
    public int EndFrame => StartFrame + ClipLength;
    public bool Visible;
    public int StillId;
    public int GroupId;
    public int PageId;
    /// <summary>Order-zero asset of the page; later orders are layers of the same page.</summary>
    public string AssetName;
}

public sealed class StoryTimeline
{
    public int StoryId;
    public string Title;
    /// <summary>Timeline length in frames.</summary>
    public int Length;
    public readonly List<StoryLine> Lines = new List<StoryLine>();
    public readonly List<StoryStill> Stills = new List<StoryStill>();

    /// <summary>The last still event at or before the frame, or null when it is a hide event.</summary>
    public StoryStill StillAt(int frame)
    {
        StoryStill active = null;
        for (int i = 0; i < Stills.Count; i++)
        {
            var still = Stills[i];
            if (still.StartFrame > frame) break;
            active = still;
        }
        return active != null && active.Visible ? active : null;
    }
}

/// <summary>
/// Reads a storytimeline asset from the installed bundles. NativeFlareBundleReader is the
/// existing read-only UnityFS/v22 metadata adapter; it follows the TextTrack and StillTrack
/// ClipList PPtrs without loading the game's assemblies. Create one reader per opened story and
/// dispose it: the reader caches whole bundles and a story is only a few hundred kilobytes.
/// </summary>
public sealed class StoryTimelineReader : IDisposable
{
    readonly NativeFlareBundleReader reader;

    public StoryTimelineReader(IReadOnlyDictionary<string, UmaDatabaseEntry> catalog,
        Func<UmaDatabaseEntry, Stream> open = null)
    {
        reader = new NativeFlareBundleReader(catalog, open ?? OpenStory);
    }

    /// <summary>
    /// Opens the installed file, downloading it first when the viewer's download setting is
    /// enabled. Unlike the live path this is an explicit user action (opening an episode).
    /// </summary>
    public static Stream OpenStory(UmaDatabaseEntry entry)
    {
        string path = entry.FilePath;
        if (!File.Exists(path)) throw new FileNotFoundException("Story bundle missing: " + entry.Name, path);
        return entry.IsEncrypted
            ? (Stream)new UmaAssetBundleStream(path, entry.FKey)
            : new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    public StoryTimeline Read(int storyId)
        => ReadAsset(StoryCatalog.TimelineAssetName(storyId), storyId);

    /// <summary>
    /// Reads any StoryTimelineData asset by its container key. Home talks use the same script
    /// and clip types as story episodes; only the resource path differs.
    /// </summary>
    public StoryTimeline ReadAsset(string key, int storyId)
    {
        if (string.IsNullOrEmpty(key)) throw new ArgumentException("A timeline asset key is required.", nameof(key));
        LiveResourceLocation location = null;
        foreach (var container in reader.Containers(key))
        {
            if (container.AssetPath == null) continue;
            if (!container.AssetPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)) continue;
            if (location != null) throw new InvalidDataException("Ambiguous story timeline container: " + key);
            location = container;
        }
        if (location == null) throw new InvalidDataException("Story timeline container not found: " + key);

        var pointer = reader.Asset(location);
        if (!NativeFlareBundleReader.IsScript(pointer, "Gallop", "StoryTimelineData"))
            throw new InvalidDataException("Story timeline asset has an unexpected script: " + key);

        var file = pointer.File;
        var root = file.Object(pointer.Id);
        return Parse(storyId, root, pptr =>
        {
            var target = file.Follow(pptr);
            return target.File == null || target.Id == 0 ? null : target.File.Object(target.Id);
        });
    }

    /// <summary>
    /// Converts the raw serialized StoryTimelineData object (the type-tree field dictionary)
    /// into plain lines. resolve follows one ClipList PPtr; it returns null for a null PPtr.
    /// Public so the field mapping can be tested without a bundle.
    /// </summary>
    public static StoryTimeline Parse(int storyId, Dictionary<string, object> root,
        Func<Dictionary<string, object>, Dictionary<string, object>> resolve)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        if (resolve == null) throw new ArgumentNullException(nameof(resolve));

        var timeline = new StoryTimeline
        {
            StoryId = ParseStoryId(Text(root, "StoryId"), storyId),
            Title = Text(root, "Title"),
            Length = Int(root, "Length")
        };

        if (!root.TryGetValue("BlockList", out var blockValue) || !(blockValue is List<object> blocks))
            return timeline;

        int offset = 0;
        for (int blockIndex = 0; blockIndex < blocks.Count; blockIndex++)
        {
            var block = blocks[blockIndex] as Dictionary<string, object>;
            if (block == null) continue;
            int blockLength = Int(block, "BlockLength");

            if (block.TryGetValue("TextTrack", out var trackValue)
                && trackValue is Dictionary<string, object> track
                && Bool(track, "Enable", true)
                && track.TryGetValue("ClipList", out var clipValue)
                && clipValue is List<object> clips)
            {
                foreach (var item in clips)
                {
                    var pptr = item as Dictionary<string, object>;
                    if (pptr == null) continue;
                    Dictionary<string, object> clip;
                    try { clip = resolve(pptr); }
                    catch { continue; } // A dangling PPtr must not hide the rest of the block.
                    if (clip == null) continue;

                    string text = Text(clip, "Text");
                    if (string.IsNullOrEmpty(text)) continue;

                    timeline.Lines.Add(new StoryLine
                    {
                        BlockIndex = blockIndex,
                        StartFrame = offset + Int(clip, "StartFrame"),
                        ClipLength = Int(clip, "ClipLength"),
                        CharaId = Int(clip, "CharaId"),
                        Speaker = Text(clip, "Name"),
                        Text = text,
                        VoiceSheetId = Text(clip, "VoiceSheetId"),
                        CueId = Int(clip, "CueId")
                    });
                }
            }

            if (block.TryGetValue("StillTrack", out var stillValue)
                && stillValue is Dictionary<string, object> stillTrack
                && Bool(stillTrack, "Enable", true)
                && stillTrack.TryGetValue("ClipList", out var stillClipValue)
                && stillClipValue is List<object> stillClips)
            {
                foreach (var item in stillClips)
                {
                    var pptr = item as Dictionary<string, object>;
                    if (pptr == null) continue;
                    Dictionary<string, object> clip;
                    try { clip = resolve(pptr); }
                    catch { continue; }
                    if (clip == null || !Bool(clip, "IsEnableClip", true)) continue;

                    int groupId = Int(clip, "StoryStillGroupId");
                    int stillId = Int(clip, "StoryStillId");
                    int pageId = groupId > 0 ? groupId % 10 : 0;
                    if (stillId <= 0 && groupId > 0) stillId = groupId / 10;
                    if (stillId <= 0) continue;

                    timeline.Stills.Add(new StoryStill
                    {
                        BlockIndex = blockIndex,
                        StartFrame = offset + Int(clip, "StartFrame"),
                        ClipLength = Int(clip, "ClipLength"),
                        Visible = Bool(clip, "IsVisible", true),
                        StillId = stillId,
                        GroupId = groupId,
                        PageId = pageId,
                        AssetName = GalleryCatalog.StillAssetName(stillId, pageId, 0)
                    });
                }
            }
            offset += blockLength;
        }
        timeline.Stills.Sort((left, right) => left.StartFrame != right.StartFrame
            ? left.StartFrame.CompareTo(right.StartFrame)
            : left.BlockIndex.CompareTo(right.BlockIndex));
        return timeline;
    }

    static int ParseStoryId(string value, int fallback)
    {
        int parsed;
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) ? parsed : fallback;
    }

    static string Text(Dictionary<string, object> map, string field)
    {
        object value;
        return map.TryGetValue(field, out value) ? value as string ?? string.Empty : string.Empty;
    }

    static int Int(Dictionary<string, object> map, string field)
    {
        object value;
        if (!map.TryGetValue(field, out value) || value == null) return 0;
        try { return Convert.ToInt32(value, CultureInfo.InvariantCulture); }
        catch { return 0; }
    }

    static bool Bool(Dictionary<string, object> map, string field, bool fallback)
    {
        object value;
        if (!map.TryGetValue(field, out value) || value == null) return fallback;
        try { return Convert.ToInt32(value, CultureInfo.InvariantCulture) != 0; }
        catch { return fallback; }
    }

    public void Dispose() => reader.Dispose();
}
