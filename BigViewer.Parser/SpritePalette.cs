namespace BigViewer.Parser
{
    public class SpritePalette : Node
    {
        public override string NodeType { get; } = "SpritePalette";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            ushort size = reader.ReadUInt16();
            children["Size"] = new InfoObject(size, sizeof(ushort), pos);
            pos = reader.Position;
            children["Data"] = new InfoObject(reader.ReadBytes(size), reader.Position - pos, pos);
        }
    }
}