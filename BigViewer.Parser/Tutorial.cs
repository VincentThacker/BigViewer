namespace BigViewer.Parser
{
    public class Tutorial : Node
    {
        public override string NodeType { get; } = "Tutorial";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef title = new GameAssetRef(5);
            title.Init(ref reader);
            children["Title"] = new InfoObject(title, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef text = new GameAssetRef(5);
            text.Init(ref reader);
            children["Text"] = new InfoObject(text, reader.Position - pos, pos);

            pos = reader.Position;
            children["Once"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}