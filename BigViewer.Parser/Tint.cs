namespace BigViewer.Parser
{
    public class Tint : Node
    {
        public override string NodeType { get; } = "Tint";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Image"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Palette"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}