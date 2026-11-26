namespace BigViewer.Parser
{
    public class LayerPathLinkLink : Node
    {
        public override string NodeType { get; } = "LayerPathLinkLink";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["a"] = reader.ReadByte();
            children["b"] = reader.ReadByte();
        }
    }
}