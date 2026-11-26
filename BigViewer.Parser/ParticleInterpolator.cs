namespace BigViewer.Parser
{
    public class ParticleInterpolator : Node
    {
        public override string NodeType { get; } = "ParticleInterpolator";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Chain"] = reader.ReadByte() != 0;
            children["StartMS"] = reader.ReadUInt32();
            children["DurationMS"] = reader.ReadUInt32();
            if (!((bool)children["Chain"]))
            {
                children["AMinimum"] = reader.ReadSingle();
                children["AMaximum"] = reader.ReadSingle();
            }
            children["BMinimum"] = reader.ReadSingle();
            children["BMaximum"] = reader.ReadSingle();
        }
    }
}