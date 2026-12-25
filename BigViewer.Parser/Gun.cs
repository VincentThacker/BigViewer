namespace BigViewer.Parser
{
    public class Gun : Node
    {
        public override string NodeType { get; } = "Gun";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Category"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            GameAssetRef meshId = new GameAssetRef(2);
            meshId.Init(ref reader);
            children["MeshID"] = new InfoObject(meshId, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef textureId = new GameAssetRef(0);
            textureId.Init(ref reader);
            children["TextureID"] = new InfoObject(textureId, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef bulletRef = new GameObjectRef(3);
            bulletRef.Init(ref reader);
            children["BulletRef"] = new InfoObject(bulletRef, reader.Position - pos, pos);

            pos = reader.Position;
            children["FireRateMS"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["MovementMultiplier"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["CriticalHitDamageMultiplier"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["SeekAngle"] = new InfoObject(Common.FromFixed16(reader.ReadInt32()), sizeof(int), pos);
            pos = reader.Position;
            children["Hand"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            children["MasteryGoals"] = new InfoObject(InitMasteryArray(ref reader, 0u, 0u), reader.Position - pos, pos);
            pos = reader.Position;
            children["MasteryCriticalHitDamageMods"] = new InfoObject(InitMasteryArray(ref reader, 0u, 0u), reader.Position - pos, pos);
            pos = reader.Position;
            children["MasterySpeedMods"] = new InfoObject(InitMasteryArray(ref reader, 100u, 100u), reader.Position - pos, pos);
            pos = reader.Position;
            children["MasteryXPBonus"] = new InfoObject(InitMasteryArray(ref reader, 0u, 0u), reader.Position - pos, pos);
            pos = reader.Position;
            children["MasteryDamageMods"] = new InfoObject(InitMasteryArray(ref reader, 100u, 100u), reader.Position - pos, pos);
            pos = reader.Position;
            children["MasteryFireRateOverrides"] = new InfoObject(InitMasteryArray(ref reader, 0u, 0u), reader.Position - pos, pos);

            pos = reader.Position;
            MoveSetMesh moveSetMesh = new MoveSetMesh();
            moveSetMesh.Init(ref reader);
            children["MoveSet"] = new InfoObject(moveSetMesh, reader.Position - pos, pos);
        }

        public static object[] InitMasteryArray(ref SpanBinaryReader reader, uint defValue, uint minValue)
        {
            object[] result = Enumerable.Repeat(defValue, 3).Cast<object>().ToArray();
            ushort num = reader.ReadUInt16();
            for (int i = 0; i < num; i++)
            {
                if (i < 3)
                {
                    int pos2 = reader.Position;
                    uint value = reader.ReadUInt32();
                    if (value < minValue)
                    {
                        value = minValue;
                    }
                    result[i] = new InfoObject(value, sizeof(uint), pos2);
                }
                else
                {
                    reader.ReadUInt32();
                }
            }
            return result;
        }
    }
}