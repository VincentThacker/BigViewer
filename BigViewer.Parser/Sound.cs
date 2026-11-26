namespace BigViewer.Parser
{
    public class Sound : Node
    {
        public override string NodeType { get; } = "Sound";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef sound = new GameAssetRef(1);
            sound.Init(ref reader);
            children["Sound"] = sound;
        }
    }
}