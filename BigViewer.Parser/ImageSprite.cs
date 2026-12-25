namespace BigViewer.Parser
{
    public class ImageSprite : Node
    {
        public override string NodeType { get; } = "ImageSprite";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Tint"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Transform"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Tag"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}