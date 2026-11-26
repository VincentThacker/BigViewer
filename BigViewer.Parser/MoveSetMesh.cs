using BigViewer.Core;

namespace BigViewer.Parser
{
    public class MoveSetMesh : Node
    {
        public override string NodeType { get; } = "MoveSetMesh";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PackKey"] = reader.ReadUInt32();
            MeshConfig[] meshConfigs = new MeshConfig[reader.ReadByte()];
            for (int i = 0; i < meshConfigs.Length; i++)
            {
                meshConfigs[i] = new MeshConfig();
                meshConfigs[i].Init(ref reader);
            }
            children["MeshConfigs"] = meshConfigs;
            Move[] moves = new Move[reader.ReadByte()];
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
            base.Expand(pack);
        }

        public class MeshConfig : Node
        {
            public override string NodeType { get; } = "MoveSetMesh.MeshConfig";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["MeshID"] = reader.ReadByte();
                children["TextureID"] = reader.ReadByte();
            }
        }

        public class Move : Node
        {
            public override string NodeType { get; } = "MoveSetMesh.Move";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["MeshConfig"] = reader.ReadByte();
                children["FrameStart"] = reader.ReadUInt16();
                children["FrameEnd"] = reader.ReadUInt16();
                children["OverrideSelf"] = reader.ReadByte();
                children["Speed"] = Common.FromFixed16(reader.ReadInt32());
                children["Properties"] = reader.ReadUInt32();
                SoundEffect[] soundEffects = new SoundEffect[reader.ReadByte()];
                for (int i = 0; i < soundEffects.Length; i++)
                {
                    soundEffects[i] = new SoundEffect();
                    soundEffects[i].Init(ref reader);
                }
                children["SoundEffects"] = soundEffects;
            }

            public class SoundEffect : Node
            {
                public override string NodeType { get; } = "MoveSetMesh.Move.SoundEffect";

                public override void Init(ref SpanBinaryReader reader)
                {
                    children["Frame"] = reader.ReadUInt16();
                    children["Sound"] = reader.ReadByte();
                }
            }
        }
    }
}