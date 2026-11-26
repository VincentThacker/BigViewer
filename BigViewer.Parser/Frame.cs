namespace BigViewer.Parser
{
    public class Frame : Node
    {
        public override string NodeType { get; } = "Frame";

        public override void Init(ref SpanBinaryReader reader)
        {
            PositionedLayer[] positionedLayers = new PositionedLayer[reader.ReadByte()];
            for (int i = 0; i < positionedLayers.Length; i++)
            {
                positionedLayers[i] = new PositionedLayer();
                positionedLayers[i].Init(ref reader);
            }
            children["PositionedLayers"] = positionedLayers;
        }

        public class PositionedLayer : Node
        {
            public override string NodeType { get; } = "Frame.PositionedLayer";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["SourceLayer"] = reader.ReadUInt16();
                children["dx"] = reader.ReadInt16();
                children["dy"] = reader.ReadInt16();
            }
        }
    }
}