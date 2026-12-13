namespace BigViewer.Parser
{
    public class MovieSoundSet : Node
    {
        public override string NodeType { get; } = "MovieSoundSet";

        public override void Init(ref SpanBinaryReader reader)
        {
            MovieSoundSetKeyFrame[] keyFrames = new MovieSoundSetKeyFrame[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                keyFrames[i] = new MovieSoundSetKeyFrame();
                keyFrames[i].Init(ref reader);
            }
            children["KeyFrames"] = keyFrames;
        }

        public class MovieSoundSetKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieSoundSet.MovieSoundSetKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["TimeMS"] = reader.ReadUInt32();
                children["SoundID"] = reader.ReadByte();
                children["SoundMode"] = reader.ReadByte();
            }
        }
    }
}