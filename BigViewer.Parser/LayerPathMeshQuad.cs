namespace BigViewer.Parser
{
    public class LayerPathMeshQuad : Node
    {
        public override string NodeType { get; } = "LayerPathMeshQuad";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Attributes"] = reader.ReadByte();
            short[] points = new short[4];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = reader.ReadInt16();
            }
            children["Points"] = points;
            Connection[] connections = new Connection[reader.ReadByte()];
            for (int i = 0; i < connections.Length; i++)
            {
                connections[i] = new Connection();
                connections[i].Init(ref reader);
            }
            children["Connections"] = connections;
        }

        public class Connection : Node
        {
            public override string NodeType { get; } = "LayerPathMeshQuad.Connection";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["Quad"] = reader.ReadUInt16();
            }
        }
    }
}