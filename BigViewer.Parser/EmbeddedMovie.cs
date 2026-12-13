namespace BigViewer.Parser
{
    public class EmbeddedMovie : Node
    {
        public override string NodeType { get; } = "EmbeddedMovie";

        public override void Init(ref SpanBinaryReader reader)
        {
            EmbeddedMovieKeyFrame[] keyFrames = new EmbeddedMovieKeyFrame[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                keyFrames[i] = new EmbeddedMovieKeyFrame();
                keyFrames[i].Init(ref reader);
            }
            children["KeyFrames"] = keyFrames;
        }

        public class EmbeddedMovieKeyFrame : Node
        {
            public override string NodeType { get; } = "EmbeddedMovie.EmbeddedMovieKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["TimeMS"] = reader.ReadUInt32();
                children["MovieID"] = reader.ReadByte();
                children["Visible"] = reader.ReadByte();
            }
        }
    }
}