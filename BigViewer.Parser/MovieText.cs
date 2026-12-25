namespace BigViewer.Parser
{
    public class MovieText : Node
    {
        public override string NodeType { get; } = "MovieText";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] keyFrames = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                int pos2 = reader.Position;
                MovieTextKeyFrame keyFrame = new MovieTextKeyFrame();
                keyFrame.Init(ref reader);
                keyFrames[i] = new InfoObject(keyFrame, reader.Position - pos2, pos2);
            }
            children["KeyFrames"] = new InfoObject(keyFrames, reader.Position - pos, pos);
        }

        public class MovieTextKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieText.MovieTextKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["TimeMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
                pos = reader.Position;
                children["X"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Y"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Length"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Visible"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["StringID"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            }
        }
    }
}