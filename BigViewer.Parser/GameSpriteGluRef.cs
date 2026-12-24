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
            Archetype = reader.ReadByte();
            Character = reader.ReadByte();
            Animation = reader.ReadByte();
            children["Archetype"] = Archetype;
            children["Character"] = Character;
            children["Animation"] = Animation;
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                if (Archetype >= 0 && Archetype < targetFile.GetSpriteGlu().ArchetypeCount)
                {
                    children["Data"] = targetFile.GetSpriteGlu().GetArchetype((byte)children["Archetype"]);
                }
                else
                {
                    children["Data"] = $"[invalid] section {Archetype} does not exist";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {(uint)children["PackKey"]} does not exist";
            }
        }
    }
}