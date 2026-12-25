namespace BigViewer.Parser
{
    public class ParticleSpawnVelocityLinear : Node
    {
        public override string NodeType { get; } = "ParticleSpawnVelocityLinear";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["XMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["XMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["YMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["YMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
        }
    }
}