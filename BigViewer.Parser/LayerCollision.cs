namespace BigViewer.Parser
{
    public class LayerCollision : Node
    {
        public override string NodeType { get; } = "LayerCollision";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            CollisionData collisionData = new CollisionData();
            collisionData.Init(ref reader);
            children["CollisionData"] = new InfoObject(collisionData, reader.Position - pos, pos);
        }
    }
}