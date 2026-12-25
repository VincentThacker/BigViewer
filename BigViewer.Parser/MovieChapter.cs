namespace BigViewer.Parser
{
    public class MovieChapter : Node
    {
        public override string NodeType { get; } = "MovieChapter";
        private static readonly byte[] firstKeyFrame = [0x00, 0x00, 0x00, 0x00];

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            object[] keyFrames = new object[reader.ReadUInt16() + 1];
            MovieChapterKeyFrame keyFrame0 = new MovieChapterKeyFrame();
            SpanBinaryReader keyFrame0Span = new SpanBinaryReader(firstKeyFrame);
            keyFrame0.Init(ref keyFrame0Span);
            keyFrames[0] = keyFrame0;
            for (int i = 1; i < keyFrames.Length; i++)
            {
                int pos2 = reader.Position;
                MovieChapterKeyFrame keyFrame = new MovieChapterKeyFrame();
                keyFrame.Init(ref reader);
                keyFrames[i] = new InfoObject(keyFrame, reader.Position - pos2, pos2);
            }
            children["KeyFrames"] = new InfoObject(keyFrames, reader.Position - pos, pos);
        }

        public class MovieChapterKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieChapter.MovieChapterKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["TimeMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            }
        }
    }
}