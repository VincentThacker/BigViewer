namespace BigViewer.Parser
{
    public class ParticleSpawnPatternLine : Node
    {
        public override string NodeType { get; } = "ParticleSpawnPatternLine";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Ax"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["Ay"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["Bx"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["By"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
        }
    }
}