namespace BigViewer.Parser
{
    public class Tutorial : Node
    {
        public override string NodeType { get; } = "Tutorial";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef title = new GameAssetRef(5);
            title.Init(ref reader);
            children["Title"] = title;
            GameAssetRef text = new GameAssetRef(5);
            text.Init(ref reader);
            children["Text"] = text;
            children["Once"] = reader.ReadByte();
        }
    }
}