namespace BigViewer.Parser
{
    public class LayerPathLinkNode : Node
    {
        public override string NodeType { get; } = "LayerPathLinkNode";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["LocationX"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["LocationY"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["Radius"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
        }
    }
}