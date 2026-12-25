namespace BigViewer.Parser
{
    public class Deathmatch : Node
    {
        public override string NodeType { get; } = "Deathmatch";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Param0"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            InfoObject[] weaponOptions = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < weaponOptions.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef weaponOption = new GameObjectRef(22);
                weaponOption.Init(ref reader);
                weaponOptions[i] = new InfoObject(weaponOption, reader.Position - pos2, pos2);
            }
            children["WeaponOptions"] = new InfoObject(weaponOptions, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] weaponPackages = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < weaponPackages.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef weaponPackage = new GameObjectRef(6);
                weaponPackage.Init(ref reader);
                weaponPackages[i] = new InfoObject(weaponPackage, reader.Position - pos2, pos2);
            }
            children["WeaponPackages"] = new InfoObject(weaponPackages, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] params1 = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < params1.Length; i++)
            {
                int pos2 = reader.Position;
                params1[i] = new InfoObject(reader.ReadInt32(), sizeof(int), pos2);
            }
            children["Params1"] = new InfoObject(params1, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] params2 = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < params2.Length; i++)
            {
                int pos2 = reader.Position;
                params2[i] = new InfoObject(reader.ReadInt32(), sizeof(int), pos2);
            }
            children["Params2"] = new InfoObject(params2, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] params3 = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < params3.Length; i++)
            {
                int pos2 = reader.Position;
                params3[i] = new InfoObject(reader.ReadInt32(), sizeof(int), pos2);
            }
            children["Params3"] = new InfoObject(params3, reader.Position - pos, pos);

            pos = reader.Position;
            children["Param4"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Param5"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Param6"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Param7"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}