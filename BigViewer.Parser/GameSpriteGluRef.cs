using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameSpriteGluRef : GameReference
    {
        public override string NodeType { get; } = "GameSpriteGluRef";
        public byte Archetype { get; protected set; } = byte.MaxValue;
        public byte Character { get; protected set; } = byte.MaxValue;
        public byte Animation { get; protected set; } = byte.MaxValue;

        public override void Init(ref SpanBinaryReader reader)
        {
            base.Init(ref reader);
            int pos = reader.Position;
            Archetype = reader.ReadByte();
            children["Archetype"] = new InfoObject(Archetype, sizeof(byte), pos);
            pos = reader.Position;
            Character = reader.ReadByte();
            children["Character"] = new InfoObject(Character, sizeof(byte), pos);
            pos = reader.Position;
            Animation = reader.ReadByte();
            children["Animation"] = new InfoObject(Animation, sizeof(byte), pos);
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey(packKey);
            if (pack.ContainsPackKey(packKey))
            {
                children["PackName"] = pack.GetPackNameByKey(packKey);
                ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                if (Archetype >= 0 && Archetype < targetFile.GetSpriteGlu().ArchetypeCount)
                {
                    children["Data"] = targetFile.GetSpriteGlu().GetArchetype(Archetype);
                }
                else
                {
                    children["Data"] = $"[invalid] section {Archetype} does not exist";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {packKey} does not exist";
            }
        }
    }
}