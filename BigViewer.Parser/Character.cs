namespace BigViewer.Parser
{
    public class Character : Node
    {
        public override string NodeType { get; } = "Character";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["SpriteMaps"] = reader.ReadByte();
            children["LayerMaps"] = 255;
        }
    }
}