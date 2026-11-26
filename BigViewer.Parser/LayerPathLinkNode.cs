namespace BigViewer.Parser
{
    public class LayerPathLinkNode : Node
    {
        public override string NodeType { get; } = "LayerPathLinkNode";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["LocationX"] = reader.ReadInt16();
            children["LocationY"] = reader.ReadInt16();
            children["Radius"] = reader.ReadInt16();
        }
    }
}