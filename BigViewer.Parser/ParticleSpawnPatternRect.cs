namespace BigViewer.Parser
{
    public class ParticleSpawnPatternRect : Node
    {
        public override string NodeType { get; } = "ParticleSpawnPatternRect";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["TopLeftX"] = reader.ReadSingle();
            children["TopLeftY"] = reader.ReadSingle();
            children["BottomRightX"] = reader.ReadSingle();
            children["BottomRightY"] = reader.ReadSingle();
        }
    }
}