namespace BigViewer.Parser
{
    public class LayerPathMeshQuad : Node
    {
        public override string NodeType { get; } = "LayerPathMeshQuad";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Attributes"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            InfoObject[] points = new InfoObject[4];
            for (int i = 0; i < points.Length; i++)
            {
                int pos2 = reader.Position;
                points[i] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            }
            children["Points"] = new InfoObject(points, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] connections = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < connections.Length; i++)
            {
                int pos2 = reader.Position;
                Connection connection = new Connection();
                connection.Init(ref reader);
                connections[i] = new InfoObject(connection, reader.Position - pos2, pos2);
            }
            children["Connections"] = new InfoObject(connections, reader.Position - pos, pos);
        }

        public class Connection : Node
        {
            public override string NodeType { get; } = "LayerPathMeshQuad.Connection";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["Quad"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            }
        }
    }
}