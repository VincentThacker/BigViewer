namespace BigViewer.Parser
{
    public class PlatformSpawnData : Node
    {
        public override string NodeType { get; } = "PlatformSpawnData";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PathLayer"] = reader.ReadByte();
        }
    }
}