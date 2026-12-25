namespace BigViewer.Parser
{
    public class CollisionData : Node
    {
        public override string NodeType { get; } = "CollisionData";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] nodes = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < nodes.Length; i++)
            {
                int pos2 = reader.Position;
                CollisionNode node = new CollisionNode();
                node.Init(ref reader);
                nodes[i] = new InfoObject(node, reader.Position - pos2, pos2);
            }
            children["CollisionNodes"] = new InfoObject(nodes, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] lines = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < lines.Length; i++)
            {
                int pos2 = reader.Position;
                CollisionLine line = new CollisionLine();
                line.Init(ref reader);
                lines[i] = new InfoObject(line, reader.Position - pos2, pos2);
            }
            children["CollisionLines"] = new InfoObject(lines, reader.Position - pos, pos);
            // CalculateBounds();
        }
    }
}