namespace BigViewer.Parser
{
    public class MovieFill : Node
    {
        public override string NodeType { get; } = "MovieFill";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] keyFrames = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                int pos2 = reader.Position;
                MovieFillKeyFrame keyFrame = new MovieFillKeyFrame();
                keyFrame.Init(ref reader);
                keyFrames[i] = new InfoObject(keyFrame, reader.Position - pos2, pos2);
            }
            children["KeyFrames"] = new InfoObject(keyFrames, reader.Position - pos, pos);
        }

        public class MovieFillKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieFill.MovieFillKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["TimeMS"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
                pos = reader.Position;
                children["X"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Y"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Alpha"] = new InfoObject(reader.ReadInt32(), sizeof(int), pos);
                pos = reader.Position;
                children["ScaleX"] = new InfoObject(reader.ReadInt32(), sizeof(int), pos);
                pos = reader.Position;
                children["ScaleY"] = new InfoObject(reader.ReadInt32(), sizeof(int), pos);
                pos = reader.Position;
                children["Rotation"] = new InfoObject(reader.ReadInt32(), sizeof(int), pos);
                pos = reader.Position;
                children["ZOrder"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["LocalAnchor"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["DestAnchor"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["AnchorObject"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["Width"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Height"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Visible"] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos);
                pos = reader.Position;
                children["SizeAnchor"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["WidthAnchorObject"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["HeightAnchorObject"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["R1"] = new InfoObject(reader.ReadByte() << 16, sizeof(byte), pos);
                pos = reader.Position;
                children["G1"] = new InfoObject(reader.ReadByte() << 16, sizeof(byte), pos);
                pos = reader.Position;
                children["B1"] = new InfoObject(reader.ReadByte() << 16, sizeof(byte), pos);
                pos = reader.Position;
                children["R2"] = new InfoObject(reader.ReadByte() << 16, sizeof(byte), pos);
                pos = reader.Position;
                children["G2"] = new InfoObject(reader.ReadByte() << 16, sizeof(byte), pos);
                pos = reader.Position;
                children["B2"] = new InfoObject(reader.ReadByte() << 16, sizeof(byte), pos);
            }
        }
    }
}