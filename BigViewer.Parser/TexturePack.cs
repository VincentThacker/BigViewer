namespace BigViewer.Parser
{
    public class TexturePack : Node
    {
        public override string NodeType { get; } = "TexturePack";

        public TexturePack(int resId)
        {
            children["Resource"] = resId;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            bool[] fullColor = new bool[reader.ReadByte()];
            for (int i = 0; i < fullColor.Length; i++)
            {
                fullColor[i] = reader.ReadByte() != 0;
            }
            children["FullColor"] = fullColor;
            Chunk[] chunks = new Chunk[reader.ReadUInt16()];
            for (int i = 0; i < chunks.Length; i++)
            {
                chunks[i] = new Chunk();
                chunks[i].Init(ref reader);
            }
            children["Chunks"] = chunks;
            ushort[] indexTable = new ushort[reader.ReadUInt16()];
            for (int i = 0; i < indexTable.Length; i++)
            {
                indexTable[i] = reader.ReadUInt16();
            }
            children["IndexTable"] = indexTable;
        }

        public class Chunk : Node
        {
            public override string NodeType { get; } = "TexturePack.Chunk";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["Page"] = reader.ReadByte();
                children["X"] = reader.ReadUInt16();
                children["Y"] = reader.ReadUInt16();
                children["Width"] = reader.ReadUInt16();
                children["Height"] = reader.ReadUInt16();
            }
        }
    }
}