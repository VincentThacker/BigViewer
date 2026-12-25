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
            int pos = reader.Position;
            InfoObject[] fullColor = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < fullColor.Length; i++)
            {
                int pos2 = reader.Position;
                fullColor[i] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos2);
            }
            children["FullColor"] = new InfoObject(fullColor, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] chunks = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < chunks.Length; i++)
            {
                int pos2 = reader.Position;
                Chunk chunk = new Chunk();
                chunk.Init(ref reader);
                chunks[i] = new InfoObject(chunk, reader.Position - pos2, pos2);
            }
            children["Chunks"] = new InfoObject(chunks, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] indexTable = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < indexTable.Length; i++)
            {
                int pos2 = reader.Position;
                indexTable[i] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos2);
            }
            children["IndexTable"] = new InfoObject(indexTable, reader.Position - pos, pos);
        }

        public class Chunk : Node
        {
            public override string NodeType { get; } = "TexturePack.Chunk";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["Page"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["X"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["Y"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["Width"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["Height"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            }
        }
    }
}