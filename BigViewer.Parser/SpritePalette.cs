namespace BigViewer.Parser
{
    public class SpritePalette : Node
    {
        public override string NodeType { get; } = "SpritePalette";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Size"] = reader.ReadUInt16();
            children["Data"] = reader.ReadBytes((ushort)children["Size"]);
        }
    }
}