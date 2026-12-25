namespace BigViewer.Parser
{
    public class ParticleSpawnPatternCircle : Node
    {
        public override string NodeType { get; } = "ParticleSpawnPatternCircle";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["LocationX"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["LocationY"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["RadiusMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["RadiusMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["InsetMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["InsetMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
        }
    }
}