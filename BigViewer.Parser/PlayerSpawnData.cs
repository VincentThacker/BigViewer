namespace BigViewer.Parser
{
    public class PlayerSpawnData : Node
    {
        public override string NodeType { get; } = "PlayerSpawnData";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Angle"] = reader.ReadUInt16();
        }
    }
}