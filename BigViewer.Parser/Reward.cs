namespace BigViewer.Parser
{
    public class Reward : Node
    {
        public override string NodeType { get; } = "Reward";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["CommonCurrency"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["RareCurrency"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["Experience"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);

            pos = reader.Position;
            InfoObject[] items = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < items.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef item = new GameObjectRef(22);
                item.Init(ref reader);
                items[i] = new InfoObject(item, reader.Position - pos2, pos2);
            }
            children["Items"] = new InfoObject(items, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef thumbnail = new GameAssetRef(0);
            thumbnail.Init(ref reader);
            children["Thumbnail"] = new InfoObject(thumbnail, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = new InfoObject(name, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = new InfoObject(description, reader.Position - pos, pos);

            pos = reader.Position;
            children["Weight"] = new InfoObject((uint)(int)Math.Ceiling(Common.FromFixed16(reader.ReadInt32()) * 100f), sizeof(int), pos);
            pos = reader.Position;
            children["Attributes"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
        }
    }
}