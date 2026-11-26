namespace BigViewer.Parser
{
    public class MissionObjective : Node
    {
        public override string NodeType { get; } = "MissionObjective";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef title = new GameAssetRef(5);
            title.Init(ref reader);
            children["Title"] = title;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = description;
            children["ObjectiveType"] = reader.ReadByte() switch
            {
                0 => "normal",
                1 => "main",
                _ => "[unknown]",
            };
            children["Xplodium"] = reader.ReadUInt16();
            children["Experience"] = reader.ReadUInt16();
        }
    }
}