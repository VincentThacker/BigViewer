namespace BigViewer.Parser
{
    public class Archetype : Node
    {
        public override string NodeType { get; } = "Archetype";
        private ushort parentImageSpriteCount;

        public Archetype(int resId, ushort _parentImageSpriteCount, TexturePack _texturePack, int[] _imageResources)
        {
            parentImageSpriteCount = _parentImageSpriteCount;
            children["Resource"] = resId;
            children["TexturePack"] = _texturePack;
            children["ImageResources"] = _imageResources;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] layers = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < layers.Length; i++)
            {
                int pos2 = reader.Position;
                Layer layer = new Layer();
                layer.Init(ref reader);
                layers[i] = new InfoObject(layer, reader.Position - pos2, pos2);
            }
            children["Layers"] = new InfoObject(layers, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] frames = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < frames.Length; i++)
            {
                int pos2 = reader.Position;
                Frame frame = new Frame();
                frame.Init(ref reader);
                frames[i] = new InfoObject(frame, reader.Position - pos2, pos2);
            }
            children["Frames"] = new InfoObject(frames, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] animations = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < animations.Length; i++)
            {
                int pos2 = reader.Position;
                Animation animation = new Animation();
                animation.Init(ref reader);
                animations[i] = new InfoObject(animation, reader.Position - pos2, pos2);
            }
            children["Animations"] = new InfoObject(animations, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] characters = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < characters.Length; i++)
            {
                reader.Skip((ushort)((parentImageSpriteCount + 7) / 8));
                int pos2 = reader.Position;
                Character character = new Character();
                character.Init(ref reader);
                characters[i] = new InfoObject(character, reader.Position - pos2, pos2);
            }
            children["Characters"] = new InfoObject(characters, reader.Position - pos, pos);
        }
    }
}