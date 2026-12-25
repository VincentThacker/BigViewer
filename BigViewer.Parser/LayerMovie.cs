namespace BigViewer.Parser
{
    public class LayerMovie : Node
    {
        public override string NodeType { get; } = "LayerMovie";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef movie = new GameAssetRef(8);
            movie.Init(ref reader);
            children["Movie"] = new InfoObject(movie, reader.Position - pos, pos);
            pos = reader.Position;
            children["X"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["Y"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
        }
    }
}