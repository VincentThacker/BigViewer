namespace BigViewer.Parser
{
    public class SpriteMap : Node
    {
        public override string NodeType { get; } = "SpriteMap";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] spriteMappings = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < spriteMappings.Length; i++)
            {
                int pos2 = reader.Position;
                SpriteMapping spriteMapping = new SpriteMapping();
                spriteMapping.Init(ref reader);
                spriteMappings[i] = new InfoObject(spriteMapping, reader.Position - pos2, pos2);
            }
            children["SpriteMappings"] = new InfoObject(spriteMappings, reader.Position - pos, pos);
        }
    }
}