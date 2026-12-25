namespace BigViewer.Parser
{
    public class CollisionNode : Node
    {
        public override string NodeType { get; } = "CollisionNode";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["LocationX"] = new InfoObject(reader.ReadInt32(), sizeof(int), pos);
            pos = reader.Position;
            children["LocationY"] = new InfoObject(reader.ReadInt32(), sizeof(int), pos);
        }
    }
}