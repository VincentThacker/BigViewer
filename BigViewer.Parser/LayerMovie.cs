namespace BigViewer.Parser
{
    public class LayerMovie : Node
    {
        public override string NodeType { get; } = "LayerMovie";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef movie = new GameAssetRef(8);
            movie.Init(ref reader);
            children["Movie"] = movie;
            children["X"] = reader.ReadInt16();
            children["Y"] = reader.ReadInt16();
        }
    }
}