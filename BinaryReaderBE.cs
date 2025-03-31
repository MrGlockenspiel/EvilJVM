namespace EvilJVM
{
    // add big endian read methods to BinaryReader
    // https://stackoverflow.com/questions/8620885/c-sharp-binary-reader-in-big-endian

    class BinaryReaderBE : BinaryReader
    {
        public BinaryReaderBE(System.IO.Stream stream) : base(stream)
        {
            // inherited
        }

        public ulong ReadUInt64BE()
        {
            byte[] data = base.ReadBytes(8);
            Array.Reverse(data);
            return BitConverter.ToUInt64(data, 0);
        }

        public long ReadInt64BE()
        {
            byte[] data = base.ReadBytes(8);
            Array.Reverse(data);
            return BitConverter.ToInt64(data, 0);
        }

        public uint ReadUInt32BE()
        {
            byte[] data = base.ReadBytes(4);
            Array.Reverse(data);
            return BitConverter.ToUInt32(data, 0);
        }

        public int ReadInt32BE()
        {
            byte[] data = base.ReadBytes(4);
            Array.Reverse(data);
            return BitConverter.ToInt32(data, 0);
        }

        public ushort ReadUInt16BE()
        {
            byte[] data = base.ReadBytes(2);
            Array.Reverse(data);
            return BitConverter.ToUInt16(data, 0);
        }

        public short ReadInt16BE()
        {
            byte[] data = base.ReadBytes(2);
            Array.Reverse(data);
            return BitConverter.ToInt16(data, 0);
        }
    }
}