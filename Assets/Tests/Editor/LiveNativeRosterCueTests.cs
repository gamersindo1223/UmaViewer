using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Gallop.Live;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeRosterCueTests
    {
        internal sealed class Column
        {
            public string Name; public byte Type; public object Value;
            public Column(string name, byte type, object value) {Name=name;Type=type;Value=value;}
        }
        internal static byte[] Utf(string name, params Column[] columns)
        {
            var strings = new MemoryStream();
            uint Text(string text) {uint at=(uint)strings.Length; var bytes=Encoding.UTF8.GetBytes(text);strings.Write(bytes,0,bytes.Length);strings.WriteByte(0);return at;}
            uint tableName=Text(name);
            var names=columns.Select(column=>Text(column.Name)).ToArray();
            var schema=new MemoryStream();var row=new MemoryStream();var data=new MemoryStream();
            for(int i=0;i<columns.Length;i++)
            {
                var column=columns[i];schema.WriteByte((byte)(0x50|column.Type));Be(schema,names[i],4);
                if(column.Type==10) Be(row,Text((string)column.Value),4);
                else if(column.Type==11)
                {var blob=(byte[])column.Value;Be(row,(uint)data.Length,4);Be(row,(uint)blob.Length,4);data.Write(blob,0,blob.Length);}
                else if(column.Type==8) Be(row,BitConverter.ToUInt32(BitConverter.GetBytes((float)column.Value),0),4);
                else Be(row,Convert.ToUInt64(column.Value),column.Type==0?1:column.Type==2?2:column.Type==6?8:4);
            }
            var result=new MemoryStream();result.Write(Encoding.ASCII.GetBytes("@UTF"),0,4);
            uint rowsAt=(uint)(32+schema.Length), stringsAt=rowsAt+(uint)row.Length, dataAt=stringsAt+(uint)strings.Length;
            Be(result,dataAt+(uint)data.Length-8,4);Be(result,0,2);Be(result,rowsAt-8,2);Be(result,stringsAt-8,4);Be(result,dataAt-8,4);
            Be(result,tableName,4);Be(result,(uint)columns.Length,2);Be(result,(uint)row.Length,2);Be(result,1,4);
            foreach(var bytes in new[]{schema.ToArray(),row.ToArray(),strings.ToArray(),data.ToArray()})result.Write(bytes,0,bytes.Length);
            return result.ToArray();
        }
        static void Be(Stream stream, ulong value, int bytes) {for(int i=bytes-1;i>=0;i--)stream.WriteByte((byte)(value>>(8*i)));}
        static byte[] Bytes(params byte[] values)=>values;
        internal static byte[] Header(string name, byte[] events, int mode=1, float gain=1, bool embedded=false, int waveId=17,
            byte[] trackCommands=null, byte[] synthCommands=null, byte[] strings=null, byte[] aisacs=null, byte[] graphs=null,
            byte[] trackAisacRefs=null, uint version=0x01400000, uint cueId=0)
        {
            var waves=Utf("WaveformTable",new Column("Streaming",0,(byte)(embedded?0:2)),new Column("MemoryAwbId",2,(ushort)waveId),
                new Column("StreamAwbId",2,(ushort)waveId),new Column("StreamAwbPortNo",2,(ushort)0),new Column("NumChannels",0,(byte)2),
                new Column("SamplingRate",2,(ushort)48000),new Column("NumSamples",4,(uint)48000));
            var synth=Utf("SynthTable",new Column("Type",0,(byte)0),new Column("CommandIndex",2,synthCommands==null?ushort.MaxValue:(ushort)0),
                new Column("ReferenceItems",11,Bytes(0,1,0,0)));
            var sequence=Utf("SequenceTable",new Column("Type",0,(byte)mode),new Column("NumTracks",2,(ushort)1),
                new Column("PlaybackRatio",2,(ushort)100),new Column("TrackIndex",11,Bytes(0,0)),new Column("CommandIndex",2,ushort.MaxValue));
            var tracks=Utf("TrackTable",new Column("EventIndex",2,(ushort)0),new Column("CommandIndex",2,trackCommands==null?ushort.MaxValue:(ushort)0),
                new Column("LocalAisacs",11,trackAisacRefs??Array.Empty<byte>()));
            return Utf("Header",new Column("Name",10,name),new Column("AcbVolume",8,gain),new Column("Version",4,version),
                new Column("CueTable",11,Utf("CueTable",new Column("CueId",4,cueId),new Column("ReferenceType",0,(byte)3),new Column("ReferenceIndex",2,(ushort)0))),
                new Column("SequenceTable",11,sequence),new Column("TrackTable",11,tracks),new Column("SynthTable",11,synth),
                new Column("TrackEventTable",11,Utf("TrackEventTable",new Column("Command",11,events))),new Column("WaveformTable",11,waves),
                new Column("AwbFile",11,embedded?Bytes(65,70,83,50):Array.Empty<byte>()),new Column("StreamAwbHash",11,new byte[16]),
                new Column("TrackCommandTable",11,trackCommands==null?Array.Empty<byte>():Utf("TrackCommandTable",new Column("Command",11,trackCommands))),
                new Column("SynthCommandTable",11,synthCommands==null?Array.Empty<byte>():Utf("SynthCommandTable",new Column("Command",11,synthCommands))),
                new Column("StringValueTable",11,strings??Array.Empty<byte>()),new Column("AisacTable",11,aisacs??Array.Empty<byte>()),
                new Column("GraphTable",11,graphs??Array.Empty<byte>()));
        }
        static byte[] Note()=>Bytes(0x07,0xd0,4,0,2,0,0,0,0,0);
        [Test]
        public void CueZeroFollowsAuthoredReferencesNotWaveformIdsOrFileOrder()
        {
            var metadata=Header("fixture",Note(),waveId:17);
            var program=LiveNativeRosterCueProgram.Read(metadata);
            Assert.That(program.Issues,Is.Empty);
            Assert.That(program.Notes.Single().WaveformIndex,Is.Zero);
            Assert.That(program.Notes.Single().StartMicroseconds,Is.Zero);
            Assert.That(program.Notes.Single().Gain,Is.EqualTo(1));
        }
        [Test]
        public void NativeWaitPrerollAndFloatGainAreNotDropped()
        {
            // TrackEvent TLV2001(wait milliseconds),997(preroll milliseconds+microseconds).
            var events=Bytes(7,0xd1,4,0,0,0,10,3,0xe5,6,0,0,0,2,0,5).Concat(Note()).ToArray();
            var program=LiveNativeRosterCueProgram.Read(Header("fixture",events,gain:0.25f));
            Assert.That(program.Issues,Is.Empty);
            Assert.That(program.Notes.Single().StartMicroseconds,Is.EqualTo(7995));
            Assert.That(program.Notes.Single().Gain,Is.EqualTo(0.25f));
        }
        [Test]
        public void UnknownNativeTrackProgramIsExplicitNotAReadyAllWavesFallback()
        {
            var program=LiveNativeRosterCueProgram.Read(Header("fixture",Bytes(0x12,0x34,0).Concat(Note()).ToArray()));
            Assert.That(program.IsSupported,Is.False);Assert.That(program.Issues.Single(),Does.Contain("4660"));
        }
        [Test]
        public void ExactBankCompanionAndEmbeddedOnlyPoliciesDoNotGuess()
        {
            const string key="sound/l/7331/fixture.acb",awb="sound/l/7331/fixture.awb";
            var assets=new Dictionary<string,UmaDatabaseEntry>(StringComparer.Ordinal){
                [key]=new UmaDatabaseEntry{Name=key,Type=UmaFileType.sound},[awb]=new UmaDatabaseEntry{Name=awb,Type=UmaFileType.sound}};
            var streamBank=LiveNativeRosterSoundBank.Resolve(key,assets,_=>true,_=>Header("fixture",Note()));
            Assert.That(streamBank.Awb.Name,Is.EqualTo(awb));Assert.That(streamBank.Waves.Single().WaveId,Is.EqualTo(17));
            assets.Remove(awb);
            Assert.Throws<InvalidDataException>(()=>LiveNativeRosterSoundBank.Resolve(key,assets,_=>true,_=>Header("fixture",Note())));
            var memoryBank=LiveNativeRosterSoundBank.Resolve(key,assets,_=>true,_=>Header("fixture",Note(),embedded:true));
            Assert.That(memoryBank.Awb,Is.Null);Assert.That(memoryBank.Waves.Single().Memory,Is.True);
            Assert.That(memoryBank.PreloadEntries.Count,Is.EqualTo(1));
            assets[key].Name="mutated";Assert.That(memoryBank.Acb.Name,Is.EqualTo(key));
        }
        [Test]
        public void WrongIndexedTypeAndMissingLocalBytesFailBeforeMetadataReader()
        {
            const string key="sound/l/7331/fixture.acb";
            var assets=new Dictionary<string,UmaDatabaseEntry>{[key]=new UmaDatabaseEntry{Name=key,Type=UmaFileType.movie}};
            Assert.Throws<InvalidDataException>(()=>LiveNativeRosterSoundBank.Resolve(key,assets,_=>true,_=>throw new AssertionException("not read")));
            assets[key].Type=UmaFileType.sound;
            Assert.Throws<FileNotFoundException>(()=>LiveNativeRosterSoundBank.Resolve(key,assets,_=>false,_=>throw new AssertionException("not read")));
        }
    }
}
