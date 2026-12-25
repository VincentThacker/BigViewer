namespace BigViewer.Parser
{
    public class RectSprite : Node
    {
        public override string NodeType { get; } = "RectSprite";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            int paramInt = (int)(reader.ReadUInt32() & 0xFF);
            children["Color"] = new InfoObject(Common.ColorA8R8G8B8(1, paramInt, paramInt, paramInt), sizeof(uint), pos);

            pos = reader.Position;
            children["Width"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Height"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Tag"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}