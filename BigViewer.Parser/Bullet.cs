namespace BigViewer.Parser
{
    public class Bullet : Node
    {
        public override string NodeType { get; } = "Bullet";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameSpriteGluRef bulletSgData = new GameSpriteGluRef();
            bulletSgData.Init(ref reader);
            children["BulletSGData"] = bulletSgData;
            GameAssetRef meshId = new GameAssetRef(2);
            meshId.Init(ref reader);
            children["MeshID"] = meshId;
            GameAssetRef textureId = new GameAssetRef(0);
            textureId.Init(ref reader);
            children["TextureID"] = textureId;
            children["UnusedParam"] = reader.ReadByte();
            children["CollisionX"] = reader.ReadInt16();
            children["CollisionY"] = reader.ReadInt16();
            children["CollisionRadius"] = reader.ReadInt16();
            children["Damage"] = reader.ReadByte();
            children["SeekRate"] = Common.FromFixed16(reader.ReadInt32());
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            children["Attributes"] = reader.ReadUInt32();
            children["Scale"] = Common.FromFixed16(reader.ReadInt32());
            children["MeshScale"] = Common.FromFixed16(reader.ReadInt32());
            children["Acceleration"] = Common.FromFixed16(reader.ReadInt32());
            children["ForceVelocity"] = Common.FromFixed16(reader.ReadInt32());
            children["ForceDurationMS"] = reader.ReadUInt16();
            children["TrajectoryHeight"] = Common.FromFixed16(reader.ReadInt32());
            children["TrajectoryTimeMS"] = reader.ReadUInt16();
            children["TrajectoryType"] = reader.ReadByte();
        }
    }
}