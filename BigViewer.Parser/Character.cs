namespace BigViewer.Parser
{
    public class Character : Node
    {
        public override string NodeType { get; } = "Character";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["SpriteMaps"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            children["LayerMaps"] = 255;
        }
    }
}