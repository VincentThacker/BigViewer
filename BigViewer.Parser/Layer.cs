namespace BigViewer.Parser
{
    public class Layer : Node
    {
        public override string NodeType { get; } = "Layer";

        public override void Init(ref SpanBinaryReader reader)
        {
            PositionedSprite[] positionedSprites = new PositionedSprite[reader.ReadByte()];
            for (int i = 0; i < positionedSprites.Length; i++)
            {
                positionedSprites[i] = new PositionedSprite();
                positionedSprites[i].Init(ref reader);
            }
            children["PositionedSprites"] = positionedSprites;
        }

        public class PositionedSprite : Node
        {
            public override string NodeType { get; } = "Layer.PositionedSprite";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["SourceSprite"] = reader.ReadUInt16();
                children["dx"] = reader.ReadInt16();
                children["dy"] = reader.ReadInt16();
            }
        }
    }
}