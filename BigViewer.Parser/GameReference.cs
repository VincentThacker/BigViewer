namespace BigViewer.Parser
{
    public abstract class GameReference : Node
    {
        public override string NodeType { get; } = "GameReference";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PackKey"] = reader.ReadUInt32();
        }
    }
}