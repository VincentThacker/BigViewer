namespace BigViewer.Parser
{
    public class MovieSoundSet : Node
    {
        public override string NodeType { get; } = "MovieSoundSet";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] keyFrames = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                int pos2 = reader.Position;
                MovieSoundSetKeyFrame keyFrame = new MovieSoundSetKeyFrame();
                keyFrame.Init(ref reader);
                keyFrames[i] = new InfoObject(keyFrame, reader.Position - pos2, pos2);
            }
            children["KeyFrames"] = new InfoObject(keyFrames, reader.Position - pos, pos);
        }

        public class MovieSoundSetKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieSoundSet.MovieSoundSetKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["TimeMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
                pos = reader.Position;
                children["SoundID"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["SoundMode"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            }
        }
    }
}