namespace BigViewer.Parser
{
    public class LayerPathLinkLink : Node
    {
        public override string NodeType { get; } = "LayerPathLinkLink";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["a"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["b"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}