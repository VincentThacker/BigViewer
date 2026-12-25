namespace BigViewer.Parser
{
    public class Layer : Node
    {
        public override string NodeType { get; } = "Layer";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] positionedSprites = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < positionedSprites.Length; i++)
            {
                int pos2 = reader.Position;
                PositionedSprite positionedSprite = new PositionedSprite();
                positionedSprite.Init(ref reader);
                positionedSprites[i] = new InfoObject(positionedSprite, reader.Position - pos2, pos2);
            }
            children["PositionedSprites"] = new InfoObject(positionedSprites, reader.Position - pos, pos);
        }

        public class PositionedSprite : Node
        {
            public override string NodeType { get; } = "Layer.PositionedSprite";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["SourceSprite"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["dx"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["dy"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            }
        }
    }
}