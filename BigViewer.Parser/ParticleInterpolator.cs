namespace BigViewer.Parser
{
    public class ParticleInterpolator : Node
    {
        public override string NodeType { get; } = "ParticleInterpolator";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            bool chain = reader.ReadByte() != 0;
            children["Chain"] = new InfoObject(chain, sizeof(byte), pos);
            pos = reader.Position;
            children["StartMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["DurationMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            if (!chain)
            {
                pos = reader.Position;
                children["AMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
                pos = reader.Position;
                children["AMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            }
            pos = reader.Position;
            children["BMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["BMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
        }
    }
}