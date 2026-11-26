namespace BigViewer.Parser
{
    public class GameObjectTypeRef : GameObjectRef
    {
        public override string NodeType { get; } = "GameObjectTypeRef";

        public GameObjectTypeRef() : base(-1)
        {
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            SectionNumber = reader.ReadByte();
            base.Init(ref reader);
        }
    }
}