namespace BigViewer.Parser
{
    public class Animation : Node
    {
        public override string NodeType { get; } = "Animation";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Transforms"] = reader.ReadByte();
            TimedFrame[] timedFrames = new TimedFrame[reader.ReadByte()];
            for (int i = 0; i < timedFrames.Length; i++)
            {
                timedFrames[i] = new TimedFrame();
                timedFrames[i].Init(ref reader);
            }
            children["TimedFrames"] = timedFrames;
        }

        public class TimedFrame : Node
        {
            public override string NodeType { get; } = "Animation.TimedFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["SourceFrame"] = reader.ReadUInt16();
                children["LengthMS"] = (ushort)(reader.ReadUInt16() * 10);
            }
        }
    }
}