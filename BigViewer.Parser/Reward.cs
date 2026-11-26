namespace BigViewer.Parser
{
    public class Reward : Node
    {
        public override string NodeType { get; } = "Reward";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["CommonCurrency"] = reader.ReadUInt32();
            children["RareCurrency"] = reader.ReadUInt32();
            children["Experience"] = reader.ReadUInt32();
            GameObjectRef[] items = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = new GameObjectRef(22);
                items[i].Init(ref reader);
            }
            children["Items"] = items;
            GameAssetRef thumbnail = new GameAssetRef(0);
            thumbnail.Init(ref reader);
            children["Thumbnail"] = thumbnail;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = name;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = description;
            children["Weight"] = (uint)(int)Math.Ceiling(Common.FromFixed16(reader.ReadInt32()) * 100f);
            children["Attributes"] = reader.ReadUInt32();
        }
    }
}