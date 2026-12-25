namespace BigViewer.Parser
{
    public class EnemySpawnData : Node
    {
        public override string NodeType { get; } = "EnemySpawnData";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["PathLayer"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Angle"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
        }
    }
}