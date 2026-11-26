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
            Layer[] layers = new Layer[reader.ReadUInt16()];
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i] = new Layer();
                layers[i].Init(ref reader);
            }
            children["Layers"] = layers;
            Frame[] frames = new Frame[reader.ReadUInt16()];
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = new Frame();
                frames[i].Init(ref reader);
            }
            children["Frames"] = frames;
            Animation[] animations = new Animation[reader.ReadUInt16()];
            for (int i = 0; i < animations.Length; i++)
            {
                animations[i] = new Animation();
                animations[i].Init(ref reader);
            }
            children["Animations"] = animations;
            Character[] characters = new Character[reader.ReadByte()];
            for (int i = 0; i < characters.Length; i++)
            {
                reader.Skip((ushort)((parentImageSpriteCount + 7) / 8));
                characters[i] = new Character();
                characters[i].Init(ref reader);
            }
            children["Characters"] = characters;
        }
    }
}