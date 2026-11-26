namespace BigViewer.Parser
{
    public class Deathmatch : Node
    {
        public override string NodeType { get; } = "Deathmatch";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Param0"] = reader.ReadByte();
            GameObjectRef[] weaponOptions = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < weaponOptions.Length; i++)
            {
                weaponOptions[i] = new GameObjectRef(22);
                weaponOptions[i].Init(ref reader);
            }
            children["WeaponOptions"] = weaponOptions;
            GameObjectRef[] weaponPackages = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < weaponPackages.Length; i++)
            {
                weaponPackages[i] = new GameObjectRef(6);
                weaponPackages[i].Init(ref reader);
            }
            children["WeaponPackages"] = weaponPackages;
            int[] params1 = new int[reader.ReadUInt16()];
            for (int i = 0; i < params1.Length; i++)
            {
                params1[i] = reader.ReadInt32();
            }
            children["Params1"] = params1;
            int[] params2 = new int[reader.ReadUInt16()];
            for (int i = 0; i < params2.Length; i++)
            {
                params2[i] = reader.ReadInt32();
            }
            children["Params2"] = params2;
            int[] params3 = new int[reader.ReadUInt16()];
            for (int i = 0; i < params3.Length; i++)
            {
                params3[i] = reader.ReadInt32();
            }
            children["Params3"] = params3;
            children["Param4"] = reader.ReadUInt16();
            children["Param5"] = reader.ReadUInt16();
            children["Param6"] = reader.ReadUInt16();
            children["Param7"] = reader.ReadUInt16();
        }
    }
}