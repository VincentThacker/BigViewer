namespace BigViewer.Parser
{
    public class ParticleSpawnVelocityLinear : Node
    {
        public override string NodeType { get; } = "ParticleSpawnVelocityLinear";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["XMinimum"] = reader.ReadSingle();
            children["XMaximum"] = reader.ReadSingle();
            children["YMinimum"] = reader.ReadSingle();
            children["YMaximum"] = reader.ReadSingle();
        }
    }
}