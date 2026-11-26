namespace BigViewer.Parser
{
    public class CollisionLine : Node
    {
        public override string NodeType { get; } = "CollisionLine";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Tag"] = reader.ReadByte();
            children["a"] = reader.ReadUInt16();
            children["b"] = reader.ReadUInt16();
        }
    }
}