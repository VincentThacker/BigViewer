namespace BigViewer.Parser
{
    public class Animation : Node
    {
        public override string NodeType { get; } = "Animation";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Transforms"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            InfoObject[] timedFrames = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < timedFrames.Length; i++)
            {
                int pos2 = reader.Position;
                TimedFrame timedFrame = new TimedFrame();
                timedFrame.Init(ref reader);
                timedFrames[i] = new InfoObject(timedFrame, reader.Position - pos2, pos2);
            }
            children["TimedFrames"] = new InfoObject(timedFrames, reader.Position - pos, pos);
        }

        public class TimedFrame : Node
        {
            public override string NodeType { get; } = "Animation.TimedFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["SourceFrame"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
                pos = reader.Position;
                children["LengthMS"] = new InfoObject((ushort)(reader.ReadUInt16() * 10), sizeof(ushort), pos);
            }
        }
    }
}