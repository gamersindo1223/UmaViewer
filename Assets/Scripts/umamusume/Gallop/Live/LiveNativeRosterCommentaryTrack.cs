using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    /// <summary>Immutable commentary keys copied from one loaded native worksheet.
    /// October GetCueId0x4DEB8D0 uses FIRST matching LiveVariationId override; a
    /// loaded empty list is different from an absent VoiceKeys field.</summary>
    public sealed class LiveNativeRosterCommentaryTrack
    {
        public sealed class Key
        {
            public int Frame { get; }
            public int CueId { get; }
            public int OriginalCueId { get; }
            public int Attribute { get; }
            public int SourceIndex { get; }
            internal Key(int frame,int cueId,int original,int attribute,int source)
            { Frame=frame;CueId=cueId;OriginalCueId=original;Attribute=attribute;SourceIndex=source; }
        }
        public string WorksheetIdentity { get; }
        public bool HasVoiceKeys { get; }
        public IReadOnlyList<Key> Keys { get; }
        public IReadOnlyList<int> CueIds { get; }
        public int ListAttribute { get; }
        public TimelineKeyPlayMode ListPlayMode { get; }
        public LiveNativeRosterCommentaryTrack(string worksheetIdentity, LiveTimelineKeyVoiceDataList voiceKeys,
            IReadOnlyCollection<int> liveVariationIds)
        {
            if(string.IsNullOrWhiteSpace(worksheetIdentity))throw new ArgumentException("An explicit worksheet identity is required.",nameof(worksheetIdentity));
            if(liveVariationIds==null)throw new ArgumentNullException(nameof(liveVariationIds));
            WorksheetIdentity=worksheetIdentity;HasVoiceKeys=voiceKeys!=null;
            var keys=new List<Key>();
            if(voiceKeys!=null)
            {
                ListAttribute=(int)voiceKeys.attribute;ListPlayMode=voiceKeys.playMode;
                if(voiceKeys.thisList==null)throw new InvalidDataException("Native VoiceKeys.thisList is null.");
                int previous=int.MinValue;
                for(int i=0;i<voiceKeys.thisList.Count;i++)
                {
                    var key=voiceKeys.thisList[i]??throw new InvalidDataException("Null native voice key.");
                    if(key.frame<previous)throw new InvalidDataException("Native voice keys are not in authored frame order.");
                    previous=key.frame;
                    int cue=key.CueId;
                    if(key.OverrideCueIdDataList==null)throw new InvalidDataException("Native voice override list is null.");
                    foreach(var value in key.OverrideCueIdDataList)
                    {
                        if(value==null)throw new InvalidDataException("Null voice cue override.");
                        if(value.Type==LiveTimelineKeyVoiceData.OverrideCueIdData.OverrideType.LiveVariationId
                            && liveVariationIds.Contains(value.TargetId)) {cue=value.OverrideCueIdId;break;}
                    }
                    keys.Add(new Key(key.frame,cue,key.CueId,(int)key.attribute,i));
                }
            }
            Keys=keys.AsReadOnly();CueIds=Array.AsReadOnly(keys.Select(key=>key.CueId).Distinct().ToArray());
        }
        public Key Current(int frame)
        {
            // Shared FindTimelineKey chooses the last authored key <=frame, with no
            // key/list Disable filtering in AlterUpdate_Voice0x4DE3BE0 itself.
            int low=0,high=Keys.Count-1,result=-1;
            while(low<=high){int middle=low+(high-low)/2;if(Keys[middle].Frame<=frame){result=middle;low=middle+1;}else high=middle-1;}
            return result<0?null:Keys[result];
        }
    }
}
