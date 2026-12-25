namespace BigViewer.Parser
{
    public class MissionObjective : Node
    {
        public override string NodeType { get; } = "MissionObjective";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef title = new GameAssetRef(5);
            title.Init(ref reader);
            children["Title"] = new InfoObject(title, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = new InfoObject(description, reader.Position - pos, pos);

            pos = reader.Position;
            children["ObjectiveType"] = new InfoObject(reader.ReadByte() switch
            {
                0 => "normal",
                1 => "main",
                _ => "[unknown]",
            }, sizeof(byte), pos);
            pos = reader.Position;
            children["Xplodium"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["Experience"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}