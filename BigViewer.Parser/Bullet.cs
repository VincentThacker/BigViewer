namespace BigViewer.Parser
{
    public class Bullet : Node
    {
        public override string NodeType { get; } = "Bullet";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameSpriteGluRef bulletSgData = new GameSpriteGluRef();
            bulletSgData.Init(ref reader);
            children["BulletSGData"] = new InfoObject(bulletSgData, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef meshId = new GameAssetRef(2);
            meshId.Init(ref reader);
            children["MeshID"] = new InfoObject(meshId, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef textureId = new GameAssetRef(0);
            textureId.Init(ref reader);
            children["TextureID"] = new InfoObject(textureId, reader.Position - pos, pos);

            pos = reader.Position;
            children["UnusedParam"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["CollisionX"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["CollisionY"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["CollisionRadius"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["Damage"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["SeekRate"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);
            pos = reader.Position;
            children["Attributes"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["Scale"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["MeshScale"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["Acceleration"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["ForceVelocity"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["ForceDurationMS"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["TrajectoryHeight"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["TrajectoryTimeMS"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["TrajectoryType"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}