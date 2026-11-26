namespace BigViewer.Parser
{
    public class ParticleSpawnPatternLine : Node
    {
        public override string NodeType { get; } = "ParticleSpawnPatternLine";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Ax"] = reader.ReadSingle();
            children["Ay"] = reader.ReadSingle();
            children["Bx"] = reader.ReadSingle();
            children["By"] = reader.ReadSingle();
        }
    }
}