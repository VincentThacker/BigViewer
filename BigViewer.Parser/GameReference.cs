namespace BigViewer.Parser
{
    public abstract class GameReference : Node
    {
        public override string NodeType { get; } = "GameReference";
        protected uint packKey = 0;

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            packKey = reader.ReadUInt32();
            children["PackKey"] = new InfoObject(packKey, sizeof(uint), pos);
        }
    }
}