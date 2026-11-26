namespace BigViewer.Parser
{
    public class CollisionData : Node
    {
        public override string NodeType { get; } = "CollisionData";

        public override void Init(ref SpanBinaryReader reader)
        {
            CollisionNode[] nodes = new CollisionNode[reader.ReadUInt16()];
            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = new CollisionNode();
                nodes[i].Init(ref reader);
            }
            children["CollisionNodes"] = nodes;
            CollisionLine[] lines = new CollisionLine[reader.ReadUInt16()];
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = new CollisionLine();
                lines[i].Init(ref reader);
            }
            children["CollisionLines"] = lines;
            // CalculateBounds();
        }
    }
}