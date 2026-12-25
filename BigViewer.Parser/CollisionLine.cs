namespace BigViewer.Parser
{
    public class CollisionLine : Node
    {
        public override string NodeType { get; } = "CollisionLine";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Tag"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["a"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["b"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}