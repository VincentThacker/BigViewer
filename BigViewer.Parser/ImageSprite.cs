namespace BigViewer.Parser
{
    public class ImageSprite : Node
    {
        public override string NodeType { get; } = "ImageSprite";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Tint"] = reader.ReadUInt16();
            children["Transform"] = reader.ReadByte();
            children["Tag"] = reader.ReadByte();
        }
    }
}