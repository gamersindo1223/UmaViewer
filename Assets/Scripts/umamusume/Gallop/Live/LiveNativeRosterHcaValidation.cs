using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>Bounded source validation before allocating Unity audio. Reads AFS2 indices
    /// and HCA header only; never decodes samples, downloads or repairs an authored count.
    /// HCA fmt sample contract: blocks*1024-encoderDelay-padding, matching live ACB metadata.</summary>
    public static class LiveNativeRosterHcaValidation
    {
        public static void Validate(LiveNativeRosterSoundBank bank, Func<UmaDatabaseEntry, Stream> openStream = null)
        {
            if (bank == null) throw new ArgumentNullException(nameof(bank));
            var opened = new Dictionary<string, Stream>(StringComparer.Ordinal);
            try
            {
                foreach (var group in bank.Waves.GroupBy(wave => wave.Memory ? bank.Acb.Name + ":memory" : wave.Entry.Name))
                {
                    var first = group.First();
                    Stream stream = first.Memory ? bank.OpenEmbeddedBank() : openStream != null ? openStream(first.Entry)
                        : new FileStream(LiveNativeRosterSoundBank.LocalPath(first.Entry), FileMode.Open, FileAccess.Read, FileShare.Read);
                    if (stream == null) throw new InvalidDataException("Seekable local AWB is required.");
                    opened.Add(group.Key, stream);
                    if (!stream.CanRead || !stream.CanSeek) throw new InvalidDataException("Seekable local AWB is required.");
                    ValidateBank(stream, group.ToArray());
                }
            }
            finally { foreach (var stream in opened.Values) stream.Dispose(); }
        }
        static void ValidateBank(Stream stream, IReadOnlyList<LiveNativeRosterSoundBank.WaveBinding> selected)
        {
            byte[] prefix = Read(stream, 0, 16);
            if (prefix[0]!='A'||prefix[1]!='F'||prefix[2]!='S'||prefix[3]!='2') throw new InvalidDataException("Expected exact AFS2 stream bank.");
            int offsetWidth=prefix[5],idWidth=U16LE(prefix,6),count=checked((int)U32LE(prefix,8)),alignment=U16LE(prefix,12);
            if((offsetWidth!=2&&offsetWidth!=4)||(idWidth!=2&&idWidth!=4)||count<=0||count>4096||alignment<=0)
                throw new InvalidDataException("Invalid bounded AFS2 index shape.");
            byte[] table=Read(stream,16,checked(count*idWidth+(count+1)*offsetWidth));
            var ids=new Dictionary<int,int>();
            for(int i=0;i<count;i++)
            {
                int id=idWidth==2?U16LE(table,i*idWidth):checked((int)U32LE(table,i*idWidth));
                if(ids.ContainsKey(id))throw new InvalidDataException("Duplicate exact AFS2 waveform ID.");
                ids.Add(id,i);
            }
            foreach(var wave in selected)
            {
                if(!ids.TryGetValue(wave.WaveId,out int index))throw new InvalidDataException("ACB waveform ID is absent from exact AWB.");
                int offset=count*idWidth+index*offsetWidth;
                long start=offsetWidth==2?(long)U16LE(table,offset):U32LE(table,offset);
                long next=offsetWidth==2?(long)U16LE(table,offset+offsetWidth):U32LE(table,offset+offsetWidth);
                start=checked((start+alignment-1)/alignment*alignment);
                if(start<16+table.Length||next<=start||next>stream.Length)throw new InvalidDataException("AFS2 waveform bounds are invalid.");
                byte[] header=Read(stream,start,24);
                if((header[0]&127)!='H'||(header[1]&127)!='C'||(header[2]&127)!='A'||(header[3]&127)!=0)
                    throw new NotSupportedException("Native live waveform is not supported HCA.");
                int headerSize=U16BE(header,6);
                if(headerSize<24||headerSize>8192||start+headerSize>next)throw new InvalidDataException("HCA header bounds are invalid.");
                if((header[8]&127)!='f'||(header[9]&127)!='m'||(header[10]&127)!='t'||(header[11]&127)!=0)
                    throw new InvalidDataException("HCA format chunk not found at its native header position.");
                int channels=header[12],rate=(header[13]<<16)|(header[14]<<8)|header[15];
                long samples=checked((long)U32BE(header,16)*1024-U16BE(header,20)-U16BE(header,22));
                if(samples<=0||samples!=wave.NumSamples||channels!=wave.Channels||rate!=wave.SamplingRate)
                    throw new InvalidDataException("Native ACB/HCA sample count, rate or channels disagree; no tail or voice is substituted.");
            }
        }
        static byte[] Read(Stream stream,long at,int count)
        {
            if(at<0||count<0||at+count>stream.Length)throw new InvalidDataException("Audio header read exceeds source bounds.");
            stream.Position=at;var result=new byte[count];int offset=0;
            while(offset<count){int n=stream.Read(result,offset,count-offset);if(n==0)throw new EndOfStreamException();offset+=n;}
            return result;
        }
        static uint U32LE(byte[] b,int p)=>(uint)b[p]|((uint)b[p+1]<<8)|((uint)b[p+2]<<16)|((uint)b[p+3]<<24);
        static uint U32BE(byte[] b,int p)=>((uint)b[p]<<24)|((uint)b[p+1]<<16)|((uint)b[p+2]<<8)|b[p+3];
        static int U16LE(byte[] b,int p)=>b[p]|(b[p+1]<<8);
        static int U16BE(byte[] b,int p)=>(b[p]<<8)|b[p+1];
    }
}
