using BigViewer.Core;

namespace BigViewer.Parser
{
    public class MoveSet : Node, IPackKey
    {
        public override string NodeType { get; } = "MoveSet";
        public uint PackKey { get; protected set; } = 0;

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            PackKey = reader.ReadUInt32();
            children["PackKey"] = new InfoObject(PackKey, sizeof(uint), pos);
            pos = reader.Position;
            children["Archetype"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Character"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            InfoObject[] moves = new InfoObject[reader.ReadByte()];
            if (moves.Length <= 0)
            {
                return;
            }

            pos = reader.Position;
            children["FlagsSoundsMaxSize"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);

            for (int i = 0; i < moves.Length; i++)
            {
                int pos2 = reader.Position;
                Move move = new Move();
                move.Init(ref reader);
                moves[i] = new InfoObject(move, reader.Position - pos2, pos2);
            }
            children["Moves"] = moves;
        }

        public override void Expand(ResourcePack pack)
        {
            uint packKey = (uint)((InfoObject)children["PackKey"]).Obj;
            if (pack.ContainsPackKey(packKey))
            {
                children["PackName"] = pack.GetPackNameByKey(packKey);
                ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                byte at = (byte)((InfoObject)children["Archetype"]).Obj;
                if (at >= 0 && at < targetFile.GetSpriteGlu().ArchetypeCount)
                {
                    children["Data"] = targetFile.GetSpriteGlu().GetArchetype(at);
                }
                else
                {
                    children["Data"] = $"[invalid] archetype {at} does not exist";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {packKey} does not exist";
            }
        }
    }
}