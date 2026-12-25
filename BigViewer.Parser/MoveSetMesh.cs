using BigViewer.Core;

namespace BigViewer.Parser
{
    public class MoveSetMesh : Node
    {
        public override string NodeType { get; } = "MoveSetMesh";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["PackKey"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);

            pos = reader.Position;
            InfoObject[] meshConfigs = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < meshConfigs.Length; i++)
            {
                int pos2 = reader.Position;
                MeshConfig meshConfig = new MeshConfig();
                meshConfig.Init(ref reader);
                meshConfigs[i] = new InfoObject(meshConfig, reader.Position - pos2, pos2);
            }
            children["MeshConfigs"] = new InfoObject(meshConfigs, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] moves = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < moves.Length; i++)
            {
                int pos2 = reader.Position;
                Move move = new Move();
                move.Init(ref reader);
                moves[i] = new InfoObject(move, reader.Position - pos2, pos2);
            }
            children["Moves"] = new InfoObject(moves, reader.Position - pos, pos);
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey((uint)((InfoObject)children["PackKey"]).Obj);
        }

        public class MeshConfig : Node
        {
            public override string NodeType { get; } = "MoveSetMesh.MeshConfig";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["MeshID"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["TextureID"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            }
        }

        public class Move : Node
        {
            public override string NodeType { get; } = "MoveSetMesh.Move";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["MeshConfig"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["FrameStart"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["FrameEnd"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["OverrideSelf"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["Speed"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
                pos = reader.Position;
                children["Properties"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);

                pos = reader.Position;
                InfoObject[] soundEffects = new InfoObject[reader.ReadByte()];
                for (int i = 0; i < soundEffects.Length; i++)
                {
                    int pos2 = reader.Position;
                    SoundEffect soundEffect = new SoundEffect();
                    soundEffect.Init(ref reader);
                    soundEffects[i] = new InfoObject(soundEffect, reader.Position - pos2, pos2);
                }
                children["SoundEffects"] = new InfoObject(soundEffects, reader.Position - pos, pos);
            }

            public class SoundEffect : Node
            {
                public override string NodeType { get; } = "MoveSetMesh.Move.SoundEffect";

                public override void Init(ref SpanBinaryReader reader)
                {
                    int pos = reader.Position;
                    children["Frame"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                    pos = reader.Position;
                    children["Sound"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                }
            }
        }
    }
}