using BigViewer.Core;

namespace BigViewer.Parser
{
    public class MoveSet : Node
    {
        public override string NodeType { get; } = "MoveSet";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PackKey"] = reader.ReadUInt32();
            children["Archetype"] = reader.ReadByte();
            children["Character"] = reader.ReadByte();
            Move[] moves = new Move[reader.ReadByte()];
            if (moves.Length <= 0)
            {
                return;
            }
            children["FlagsSoundsMaxSize"] = reader.ReadUInt16();
            for (int i = 0; i < moves.Length; i++)
            {
                moves[i] = new Move();
                moves[i].Init(ref reader);
            }
            children["Moves"] = moves;
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                if ((byte)children["Archetype"] >= 0 && (byte)children["Archetype"] < targetFile.GetSpriteGlu().ArchetypeCount)
                {
                    children["Data"] = targetFile.GetSpriteGlu().GetArchetype((byte)children["Archetype"]);
                }
                else
                {
                    children["Data"] = $"[invalid] section {(byte)children["Archetype"]} does not exist";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {(uint)children["PackKey"]} does not exist";
            }
            base.Expand(pack);
        }
    }
}