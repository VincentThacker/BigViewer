namespace BigViewer.Parser
{
    public class PlayerSpawnData : Node
    {
        public override string NodeType { get; } = "PlayerSpawnData";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Angle"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}