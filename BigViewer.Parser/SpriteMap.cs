namespace BigViewer.Parser
{
    public class SpriteMap : Node
    {
        public override string NodeType { get; } = "SpriteMap";

        public override void Init(ref SpanBinaryReader reader)
        {
            SpriteMapping[] spriteMappings = new SpriteMapping[reader.ReadUInt16()];
            for (int i = 0; i < spriteMappings.Length; i++)
            {
                spriteMappings[i] = new SpriteMapping();
                spriteMappings[i].Init(ref reader);
            }
            children["SpriteMappings"] = spriteMappings;
        }
    }
}