namespace BigViewer.Parser
{
    public class ParticleSpawnPatternCircle : Node
    {
        public override string NodeType { get; } = "ParticleSpawnPatternCircle";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["LocationX"] = reader.ReadSingle();
            children["LocationY"] = reader.ReadSingle();
            children["RadiusMinimum"] = reader.ReadSingle();
            children["RadiusMaximum"] = reader.ReadSingle();
            children["InsetMinimum"] = reader.ReadSingle();
            children["InsetMaximum"] = reader.ReadSingle();
        }
    }
}