namespace BigViewer.Parser
{
    public class CollisionNode : Node
    {
        public override string NodeType { get; } = "CollisionNode";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["LocationX"] = reader.ReadInt32();
            children["LocationY"] = reader.ReadInt32();
        }
    }
}