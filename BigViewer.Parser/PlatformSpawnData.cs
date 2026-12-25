namespace BigViewer.Parser
{
    public class PlatformSpawnData : Node
    {
        public override string NodeType { get; } = "PlatformSpawnData";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["PathLayer"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}