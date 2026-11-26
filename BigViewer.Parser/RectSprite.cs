namespace BigViewer.Parser
{
    public class RectSprite : Node
    {
        public override string NodeType { get; } = "RectSprite";

        public override void Init(ref SpanBinaryReader reader)
        {
            int paramInt = (int)(reader.ReadUInt32() & 0xFF);
            children["Color"] = Common.ColorA8R8G8B8(1, paramInt, paramInt, paramInt);
            children["Width"] = reader.ReadUInt16();
            children["Height"] = reader.ReadUInt16();
            children["Tag"] = reader.ReadByte();
        }
    }
}