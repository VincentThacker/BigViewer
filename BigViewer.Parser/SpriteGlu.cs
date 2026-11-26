using BigViewer.Core;

namespace BigViewer.Parser
{
    public class SpriteGlu : Node
    {
        public override string NodeType { get; } = "SpriteGlu";
        private ResourceFile parentResourceFile;
        public byte PaletteCount { get; private set; }
        public ushort TintCount { get; private set; }
        public ushort ImageSpriteCount { get; private set; }
        public int SpriteCount { get; private set; }
        public int SpriteMapCount { get; private set; }
        public int ArchetypeCount { get; private set; }
        private ushort unusedParam1;
        private ushort unusedParam2;

        public SpriteGlu(ResourceFile? _parentResourceFile)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                parentResourceFile = _parentResourceFile;
                SpanBinaryReader binaryGlobalReader = new SpanBinaryReader(parentResourceFile.GetRawData(parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluBinaryGlobal)))));
                PaletteCount = binaryGlobalReader.ReadByte();
                SpritePalette[] spritePalettes = new SpritePalette[PaletteCount];
                for (int i = 0; i < PaletteCount; i++)
                {
                    spritePalettes[i] = new SpritePalette();
                    spritePalettes[i].Init(ref binaryGlobalReader);
                }
                children["SpritePalettes"] = spritePalettes;
                unusedParam1 = binaryGlobalReader.ReadUInt16();
                TintCount = binaryGlobalReader.ReadUInt16();
                Tint[] tints = new Tint[TintCount];
                for (int i = 0; i < TintCount; i++)
                {
                    tints[i] = new Tint();
                    tints[i].Init(ref binaryGlobalReader);
                }
                children["Tints"] = tints;
                ImageSpriteCount = binaryGlobalReader.ReadUInt16();
                ImageSprite[] imageSprites = new ImageSprite[ImageSpriteCount];
                for (int i = 0; i < ImageSpriteCount; i++)
                {
                    imageSprites[i] = new ImageSprite();
                    imageSprites[i].Init(ref binaryGlobalReader);
                }
                children["ImageSprites"] = imageSprites;
                int num = binaryGlobalReader.ReadUInt16();
                RectSprite[] rectSprites = new RectSprite[num];
                SpriteCount = ImageSpriteCount + num;
                if (SpriteCount != parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteCount))
                {
                    throw new InvalidDataException("Sprite count mismatch!");
                }
                for (int i = 0; i < num; i++)
                {
                    rectSprites[i] = new RectSprite();
                    rectSprites[i].Init(ref binaryGlobalReader);
                }
                children["RectSprites"] = rectSprites;
                SpriteMapCount = binaryGlobalReader.ReadByte();
                if (SpriteMapCount != (byte)parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteMapCount))
                {
                    throw new InvalidDataException("SpriteMap count mismatch!");
                }
                SpriteMap[] spriteMaps = new SpriteMap[SpriteMapCount];
                for (int i = 0; i < SpriteMapCount; i++)
                {
                    spriteMaps[i] = new SpriteMap();
                    spriteMaps[i].Init(ref binaryGlobalReader);
                }
                children["SpriteMaps"] = spriteMaps;
                ArchetypeCount = binaryGlobalReader.ReadByte();
                if (ArchetypeCount != (byte)parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluArchetypeCount))
                {
                    throw new InvalidDataException("Archetype count mismatch!");
                }
                Archetype[] archetypes = new Archetype[ArchetypeCount];

                SpanBinaryReader textureMapGlobalReader = new SpanBinaryReader(parentResourceFile.GetRawData(parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeyTextureMapGlobal)))));
                unusedParam2 = textureMapGlobalReader.ReadUInt16(); // unused param
                int resSpriteGluBinaryArchetype000 = parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluBinaryArchetype000)));
                int resBaseTextureMap = parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeyBaseTextureMap)));
                int resTexture = parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeyBaseTexturePage0)));
                for (int i = 0; i < ArchetypeCount; i++)
                {
                    int textureMapResId = resBaseTextureMap + i;
                    SpanBinaryReader texturePackReader = new SpanBinaryReader(parentResourceFile.GetRawData(textureMapResId));
                    TexturePack texturePack = new TexturePack(textureMapResId);
                    texturePack.Init(ref texturePackReader);
                    byte texturePageCount = textureMapGlobalReader.ReadByte();
                    int archetypeResId = resSpriteGluBinaryArchetype000 + i;
                    SpanBinaryReader archetypeReader = new SpanBinaryReader(parentResourceFile.GetRawData(archetypeResId));
                    int[] imageResources = new int[texturePageCount];
                    for (int j = 0; j < texturePageCount; j++)
                    {
                        imageResources[j] = resTexture++;
                    }
                    archetypes[i] = new Archetype(archetypeResId, ImageSpriteCount, texturePack, imageResources);
                    archetypes[i].Init(ref archetypeReader);
                }
                children["Archetypes"] = archetypes;
            }
            else
            {
                throw new InvalidDataException("Parent resource cannot be null or not self-consistent!");
            }
        }

        public override void Init(ref SpanBinaryReader reader) => throw new NotSupportedException("SpriteGlu cannot be initialized from a single binary stream; use constructor with ResourceFile.");

        public Archetype GetArchetype(int archetypeIndex) => ((Archetype[])children["Archetypes"])[archetypeIndex];
    }
}