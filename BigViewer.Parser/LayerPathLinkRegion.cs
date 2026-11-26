namespace BigViewer.Parser
{
    public class LayerPathLinkRegion : Node
    {
        public override string NodeType { get; } = "LayerPathLinkRegion";

        public override void Init(ref SpanBinaryReader reader)
        {
            byte[] connections = new byte[reader.ReadByte()];
            for (int i = 0; i < connections.Length; i++)
            {
                connections[i] = reader.ReadByte();
            }
            children["AreaRectangleTopLeftX"] = reader.ReadUInt16();
            children["AreaRectangleTopLeftY"] = reader.ReadUInt16();
            children["AreaRectangleWidth"] = reader.ReadUInt16();
            children["AreaRectangleHeight"] = reader.ReadUInt16();
        }
    }
}