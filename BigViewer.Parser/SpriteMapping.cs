namespace BigViewer.Parser
{
    public class SpriteMapping : Node
    {
        public override string NodeType { get; } = "SpriteMapping";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Before"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["After"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["SpriteMapType"] = new InfoObject(reader.ReadByte() switch
            {
                0 => "replace",
                1 => "before",
                2 => "after",
                _ => "[unknown]",
            }, sizeof(byte), pos);
            pos = reader.Position;
            children["dx"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["dy"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}