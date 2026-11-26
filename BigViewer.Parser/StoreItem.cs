namespace BigViewer.Parser
{
    public class StoreItem : Node
    {
        public override string NodeType { get; } = "StoreItem";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Category"] = reader.ReadByte();
            children["Class"] = reader.ReadByte();
            children["UnusedParam"] = reader.ReadUInt32();
            List<Node> items = new List<Node>();
            byte itemsCount = reader.ReadByte();
            for (byte i = 0; i < itemsCount; i++)
            {
                GameObjectTypeRef gameObjectTypeRef = new GameObjectTypeRef();
                gameObjectTypeRef.Init(ref reader);
                items.Add(gameObjectTypeRef);
            }
            children["Items"] = items.ToArray();
            children["Level"] = reader.ReadUInt16();
            children["CommonCurrency"] = reader.ReadUInt32();
            children["RareCurrency"] = reader.ReadUInt32();
            children["IAP"] = reader.ReadByte() != 0;
            GameAssetRef iapProductName = new GameAssetRef(5);
            iapProductName.Init(ref reader);
            children["IAPProductName"] = iapProductName;
            GameAssetRef thumbnailId = new GameAssetRef(0);
            thumbnailId.Init(ref reader);
            children["ThumbnailID"] = thumbnailId;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = name;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = description;
            GameAssetRef properties = new GameAssetRef(5);
            properties.Init(ref reader);
            children["Properties"] = properties;
            GameAssetRef briefStats = new GameAssetRef(5);
            briefStats.Init(ref reader);
            children["BriefStats"] = briefStats;

            children["StatsArray0"] = InitStatArray(ref reader, 0);
            children["StatsArray1"] = InitStatArray(ref reader, 0);
            children["StatsArray2"] = InitStatArray(ref reader, 0);
            children["StatsArray3"] = InitStatArray(ref reader, 0);
            children["StatsArray4"] = InitStatArray(ref reader, 0);
            children["StatsArray5"] = InitStatArray(ref reader, 0);
            children["StatsArray6"] = InitStatArray(ref reader, 0);
            children["StatsArray7"] = InitStatArray(ref reader, 0);
            children["Index"] = reader.ReadInt16();
        }

        public static int[] InitStatArray(ref SpanBinaryReader reader, int defValue)
        {
            int[] result = Enumerable.Repeat(defValue, 4).ToArray();
            ushort num = reader.ReadUInt16();
            for (int i = 0; i < num; i++)
            {
                if (i < 4)
                {
                    result[i] = reader.ReadInt32();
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