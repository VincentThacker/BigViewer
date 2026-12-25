namespace BigViewer.Parser
{
    public class ParticleSpawnVelocityRadial : Node
    {
        public override string NodeType { get; } = "ParticleSpawnVelocityRadial";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["AngleMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["AngleMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["VelocityMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["VelocityMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
        }
    }
}