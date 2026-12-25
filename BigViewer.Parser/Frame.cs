namespace BigViewer.Parser
{
    public class Frame : Node
    {
        public override string NodeType { get; } = "Frame";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] positionedLayers = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < positionedLayers.Length; i++)
            {
                int pos2 = reader.Position;
                PositionedLayer positionedLayer = new PositionedLayer();
                positionedLayer.Init(ref reader);
                positionedLayers[i] = new InfoObject(positionedLayer, reader.Position - pos2, pos2);
            }
            children["PositionedLayers"] = new InfoObject(positionedLayers, reader.Position - pos, pos);
        }

        public class PositionedLayer : Node
        {
            public override string NodeType { get; } = "Frame.PositionedLayer";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["SourceLayer"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["dx"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["dy"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            }
        }
    }
}