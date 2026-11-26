namespace BigViewer.Parser
{
    public class Gun : Node
    {
        public override string NodeType { get; } = "Gun";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Category"] = reader.ReadByte();
            GameAssetRef meshId = new GameAssetRef(2);
            meshId.Init(ref reader);
            children["MeshID"] = meshId;
            GameAssetRef textureId = new GameAssetRef(0);
            textureId.Init(ref reader);
            children["TextureID"] = textureId;
            GameObjectRef bulletRef = new GameObjectRef(3);
            bulletRef.Init(ref reader);
            children["BulletRef"] = bulletRef;
            children["FireRateMS"] = reader.ReadUInt16();
            children["MovementMultiplier"] = Common.FromFixed16(reader.ReadInt32());
            children["CriticalHitDamageMultiplier"] = reader.ReadUInt16();
            children["SeekAngle"] = Common.FromFixed16(reader.ReadInt32());
            children["Hand"] = reader.ReadByte();
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            children["MasteryGoals"] = InitMasteryArray(ref reader, 0u, 0u);
            children["MasteryCriticalHitDamageMods"] = InitMasteryArray(ref reader, 0u, 0u);
            children["MasterySpeedMods"] = InitMasteryArray(ref reader, 100u, 100u);
            children["MasteryXPBonus"] = InitMasteryArray(ref reader, 0u, 0u);
            children["MasteryDamageMods"] = InitMasteryArray(ref reader, 100u, 100u);
            children["MasteryFireRateOverrides"] = InitMasteryArray(ref reader, 0u, 0u);
            MoveSetMesh moveSetMesh = new MoveSetMesh();
            moveSetMesh.Init(ref reader);
            children["MoveSet"] = moveSetMesh;
        }

        public static uint[] InitMasteryArray(ref SpanBinaryReader reader, uint defValue, uint minValue)
        {
            uint[] result = Enumerable.Repeat(defValue, 3).ToArray();
            ushort num = reader.ReadUInt16();
            for (int i = 0; i < num; i++)
            {
                if (i < 3)
                {
                    result[i] = reader.ReadUInt32();
                    if (result[i] < minValue)
                    {
                        result[i] = minValue;
                    }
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