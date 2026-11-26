namespace BigViewer.Parser
{
    public class LayerCamera : Node
    {
        public override string NodeType { get; } = "LayerCamera";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["BoundsRectangleTopLeftX"] = reader.ReadInt16();
            children["BoundsRectangleTopLeftY"] = reader.ReadInt16();
            children["BoundsRectangleWidth"] = reader.ReadInt16();
            children["BoundsRectangleHeight"] = reader.ReadInt16();
            children["AutoBoundsRectangleTopLeftX"] = reader.ReadInt16();
            children["AutoBoundsRectangleTopLeftY"] = reader.ReadInt16();
            children["AutoBoundsRectangleWidth"] = reader.ReadInt16();
            children["AutoBoundsRectangleHeight"] = reader.ReadInt16();
        }
    }
}