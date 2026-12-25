namespace BigViewer.Parser
{
    public class ParticleSpawnPatternRect : Node
    {
        public override string NodeType { get; } = "ParticleSpawnPatternRect";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["TopLeftX"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["TopLeftY"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["BottomRightX"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["BottomRightY"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
        }
    }
}