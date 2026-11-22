using System.IO;

public class UmaAssetBundleStream : FileStream
{
    private const int headerSize = 256;
    private readonly byte[] baseKeys = Config.Instance.ABKey;
    private readonly byte[] keys;

    public UmaAssetBundleStream(string filename, byte[] keys) : base(filename, FileMode.Open, FileAccess.Read)
    {
        this.keys = keys;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        long StartPosition = Position;
        int res = base.Read(buffer, offset, count);

        // FileStream may fill a nonzero destination slice or return fewer bytes than
        // requested. XOR uses the file position, but must never touch unreturned bytes.
        for (long i = (StartPosition < headerSize ? headerSize - StartPosition : 0); i < res; i++)
        {
            buffer[offset + i] ^= keys[(StartPosition + i) % (baseKeys.Length * 8)];
        }

        return res;
    }
}
