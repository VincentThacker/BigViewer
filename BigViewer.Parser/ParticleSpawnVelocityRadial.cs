namespace BigViewer.Parser
{
    public class ParticleSpawnVelocityRadial : Node
    {
        public override string NodeType { get; } = "ParticleSpawnVelocityRadial";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["AngleMinimum"] = reader.ReadSingle();
            children["AngleMaximum"] = reader.ReadSingle();
            children["VelocityMinimum"] = reader.ReadSingle();
            children["VelocityMaximum"] = reader.ReadSingle();
        }
    }
}