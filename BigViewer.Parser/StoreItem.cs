namespace BigViewer.Parser
{
    public class StoreItem : Node
    {
        public override string NodeType { get; } = "StoreItem";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Category"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Class"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["UnusedParam"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);

            InfoObject[] items = new InfoObject[reader.ReadByte()];
            for (byte i = 0; i < items.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectTypeRef item = new GameObjectTypeRef();
                item.Init(ref reader);
                items[i] = new InfoObject(item, reader.Position - pos2, pos2);
            }
            children["Items"] = new InfoObject(items, reader.Position - pos, pos);

            pos = reader.Position;
            children["Level"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["CommonCurrency"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["RareCurrency"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["IAP"] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos);

            pos = reader.Position;
            GameAssetRef iapProductName = new GameAssetRef(5);
            iapProductName.Init(ref reader);
            children["IAPProductName"] = new InfoObject(iapProductName, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef thumbnailId = new GameAssetRef(0);
            thumbnailId.Init(ref reader);
            children["ThumbnailID"] = new InfoObject(thumbnailId, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = new InfoObject(name, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = new InfoObject(description, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef properties = new GameAssetRef(5);
            properties.Init(ref reader);
            children["Properties"] = new InfoObject(properties, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef briefStats = new GameAssetRef(5);
            briefStats.Init(ref reader);
            children["BriefStats"] = new InfoObject(briefStats, reader.Position - pos, pos);

            pos = reader.Position;
            children["StatsArray0"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray1"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray2"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray3"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray4"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray5"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray6"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["StatsArray7"] = new InfoObject(InitStatArray(ref reader, 0), reader.Position - pos, pos);
            pos = reader.Position;
            children["Index"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["Param1"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Param2"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Show"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }

        public static object[] InitStatArray(ref SpanBinaryReader reader, int defValue)
        {
            object[] result = Enumerable.Repeat(defValue, 4).Cast<object>().ToArray();
            ushort num = reader.ReadUInt16();
            for (int i = 0; i < num; i++)
            {
                if (i < 4)
                {
                    int pos2 = reader.Position;
                    result[i] = new InfoObject(reader.ReadInt32(), sizeof(int), pos2);
                }
                else
                {
                    reader.ReadInt32();
                }
            }
            return result;
        }
    }
}