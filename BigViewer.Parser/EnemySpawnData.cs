namespace BigViewer.Parser
{
    public class EnemySpawnData : Node
    {
        public override string NodeType { get; } = "EnemySpawnData";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PathLayer"] = reader.ReadByte();
            children["Angle"] = reader.ReadInt16();
        }
    }
}