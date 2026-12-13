namespace BigViewer.Parser
{
    public class MovieChapter : Node
    {
        public override string NodeType { get; } = "MovieChapter";
        private static readonly byte[] firstKeyFrame = [0x00, 0x00, 0x00, 0x00];

        public override void Init(ref SpanBinaryReader reader)
        {
            MovieChapterKeyFrame[] keyFrames = new MovieChapterKeyFrame[reader.ReadUInt16() + 1];
            keyFrames[0] = new MovieChapterKeyFrame();
            SpanBinaryReader firstKeyFrameSpan = new SpanBinaryReader(firstKeyFrame);
            keyFrames[0].Init(ref firstKeyFrameSpan);
            for (int i = 1; i < keyFrames.Length; i++)
            {
                keyFrames[i] = new MovieChapterKeyFrame();
                keyFrames[i].Init(ref reader);
            }
            children["KeyFrames"] = keyFrames;
        }

        public class MovieChapterKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieChapter.MovieChapterKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["TimeMS"] = reader.ReadUInt32();
            }
        }
    }
}