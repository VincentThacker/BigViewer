namespace BigViewer.Parser
{
    public class Tint : Node
    {
        public override string NodeType { get; } = "Tint";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Image"] = reader.ReadUInt16();
            children["Palette"] = reader.ReadByte();
        }
    }
}