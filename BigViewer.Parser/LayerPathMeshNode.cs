namespace BigViewer.Parser
{
    public class LayerPathMeshNode : Node
    {
        public override string NodeType { get; } = "LayerPathMeshNode";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["LocationX"] = reader.ReadInt16();
            children["LocationY"] = reader.ReadInt16();
        }
    }
}