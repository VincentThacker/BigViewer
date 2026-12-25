namespace BigViewer.Parser
{
    public class LayerCamera : Node
    {
        public override string NodeType { get; } = "LayerCamera";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["BoundsRectangleTopLeftX"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["BoundsRectangleTopLeftY"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["BoundsRectangleWidth"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["BoundsRectangleHeight"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["AutoBoundsRectangleTopLeftX"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["AutoBoundsRectangleTopLeftY"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["AutoBoundsRectangleWidth"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["AutoBoundsRectangleHeight"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
        }
    }
}