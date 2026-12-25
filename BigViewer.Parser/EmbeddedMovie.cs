namespace BigViewer.Parser
{
    public class EmbeddedMovie : Node
    {
        public override string NodeType { get; } = "EmbeddedMovie";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] keyFrames = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                int pos2 = reader.Position;
                EmbeddedMovieKeyFrame keyFrame = new EmbeddedMovieKeyFrame();
                keyFrame.Init(ref reader);
                keyFrames[i] = new InfoObject(keyFrame, reader.Position - pos2, pos2);
            }
            children["KeyFrames"] = new InfoObject(keyFrames, reader.Position - pos, pos);
        }

        public class EmbeddedMovieKeyFrame : Node
        {
            public override string NodeType { get; } = "EmbeddedMovie.EmbeddedMovieKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["TimeMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
                pos = reader.Position;
                children["MovieID"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["Visible"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            }
        }
    }
}