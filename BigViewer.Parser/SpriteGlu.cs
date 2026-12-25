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

        public SpriteGlu(ResourceFile? _parentResourceFile)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                parentResourceFile = _parentResourceFile;
                SpanBinaryReader binaryGlobalReader = new SpanBinaryReader(parentResourceFile.GetRawData(parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluBinaryGlobal)))));
                
                int pos = binaryGlobalReader.Position;
                PaletteCount = binaryGlobalReader.ReadByte();
                InfoObject[] spritePalettes = new InfoObject[PaletteCount];
                for (int i = 0; i < PaletteCount; i++)
                {
                    int pos2 = binaryGlobalReader.Position;
                    SpritePalette spritePalette = new SpritePalette();
                    spritePalette.Init(ref binaryGlobalReader);
                    spritePalettes[i] = new InfoObject(spritePalette, binaryGlobalReader.Position - pos2, pos2);
                }
                children["SpritePalettes"] = new InfoObject(spritePalettes, binaryGlobalReader.Position - pos, pos);

                pos = binaryGlobalReader.Position;
                children["UnusedParam1"] = new InfoObject(binaryGlobalReader.ReadUInt16(), sizeof(ushort), pos);

                pos = binaryGlobalReader.Position;
                TintCount = binaryGlobalReader.ReadUInt16();
                InfoObject[] tints = new InfoObject[TintCount];
                for (int i = 0; i < TintCount; i++)
                {
                    int pos2 = binaryGlobalReader.Position;
                    Tint tint = new Tint();
                    tint.Init(ref binaryGlobalReader);
                    tints[i] = new InfoObject(tint, binaryGlobalReader.Position - pos2, pos2);
                }
                children["Tints"] = new InfoObject(tints, binaryGlobalReader.Position - pos, pos);

                pos = binaryGlobalReader.Position;
                ImageSpriteCount = binaryGlobalReader.ReadUInt16();
                InfoObject[] imageSprites = new InfoObject[ImageSpriteCount];
                for (int i = 0; i < ImageSpriteCount; i++)
                {
                    int pos2 = binaryGlobalReader.Position;
                    ImageSprite imageSprite = new ImageSprite();
                    imageSprite.Init(ref binaryGlobalReader);
                    imageSprites[i] = new InfoObject(imageSprite, binaryGlobalReader.Position - pos2, pos2);
                }
                children["ImageSprites"] = new InfoObject(imageSprites, binaryGlobalReader.Position - pos, pos);

                pos = binaryGlobalReader.Position;
                int num = binaryGlobalReader.ReadUInt16();
                InfoObject[] rectSprites = new InfoObject[num];
                SpriteCount = ImageSpriteCount + num;
                if (SpriteCount != parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteCount))
                {
                    throw new InvalidDataException("Sprite count mismatch!");
                }
                for (int i = 0; i < rectSprites.Length; i++)
                {
                    int pos2 = binaryGlobalReader.Position;
                    RectSprite rectSprite = new RectSprite();
                    rectSprite.Init(ref binaryGlobalReader);
                    rectSprites[i] = new InfoObject(rectSprite, binaryGlobalReader.Position - pos2, pos2);
                }
                children["RectSprites"] = new InfoObject(rectSprites, binaryGlobalReader.Position - pos, pos);

                pos = binaryGlobalReader.Position;
                SpriteMapCount = binaryGlobalReader.ReadByte();
                if (SpriteMapCount != (byte)parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteMapCount))
                {
                    throw new InvalidDataException("SpriteMap count mismatch!");
                }
                InfoObject[] spriteMaps = new InfoObject[SpriteMapCount];
                for (int i = 0; i < SpriteMapCount; i++)
                {
                    int pos2 = binaryGlobalReader.Position;
                    SpriteMap spriteMap = new SpriteMap();
                    spriteMap.Init(ref binaryGlobalReader);
                    spriteMaps[i] = new InfoObject(spriteMap, binaryGlobalReader.Position - pos2, pos2);
                }
                children["SpriteMaps"] = new InfoObject(spriteMaps, binaryGlobalReader.Position - pos, pos);


                ArchetypeCount = binaryGlobalReader.ReadByte();
                if (ArchetypeCount != (byte)parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluArchetypeCount))
                {
                    throw new InvalidDataException("Archetype count mismatch!");
                }
                Archetype[] archetypes = new Archetype[ArchetypeCount];

                SpanBinaryReader textureMapGlobalReader = new SpanBinaryReader(parentResourceFile.GetRawData(parentResourceFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(parentResourceFile.GetDictValueByKey(Constants.dictKeyTextureMapGlobal)))));
                children["UnusedParam2"] = textureMapGlobalReader.ReadUInt16(); // unused param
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