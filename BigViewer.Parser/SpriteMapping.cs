namespace BigViewer.Parser
{
    public class SpriteMapping : Node
    {
        public override string NodeType { get; } = "SpriteMapping";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Before"] = reader.ReadUInt16();
            children["After"] = reader.ReadUInt16();
            children["SpriteMapType"] = reader.ReadByte() switch
            {
                0 => "replace",
                1 => "before",
                2 => "after",
                _ => "[unknown]",
            }; ;
            children["dx"] = reader.ReadUInt16();
            children["dy"] = reader.ReadUInt16();
        }
    }
}