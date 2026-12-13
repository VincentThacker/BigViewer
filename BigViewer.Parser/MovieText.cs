namespace BigViewer.Parser
{
    public class MovieText : Node
    {
        public override string NodeType { get; } = "MovieText";

        public override void Init(ref SpanBinaryReader reader)
        {
            MovieTextKeyFrame[] keyFrames = new MovieTextKeyFrame[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                keyFrames[i] = new MovieTextKeyFrame();
                keyFrames[i].Init(ref reader);
            }
            children["KeyFrames"] = keyFrames;
        }

        public class MovieTextKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieText.MovieTextKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["TimeMS"] = reader.ReadUInt32();
                children["X"] = reader.ReadInt16();
                children["Y"] = reader.ReadInt16();
                children["Length"] = reader.ReadInt16();
                children["Visible"] = reader.ReadByte();
                children["StringID"] = reader.ReadByte();
            }
        }
    }
}