namespace BigViewer.Parser
{
    public class ScriptState : Node
    {
        public override string NodeType { get; } = "ScriptState";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["BaseState"] = reader.ReadByte();
            byte[] sequence = new byte[reader.ReadByte()];
            for (int i = 0; i < sequence.Length; i++)
            {
                sequence[i] = reader.ReadByte();
            }
            children["Sequence"] = sequence;
            Override[] overrides = new Override[reader.ReadByte()];
            for (int i = 0; i < overrides.Length; i++)
            {
                overrides[i] = new Override();
                overrides[i].Init(ref reader);
            }
            children["Overrides"] = overrides;
            ScriptCode code = new ScriptCode();
            code.Init(ref reader);
            children["Code"] = code;
            ScriptCode finall = new ScriptCode();
            finall.Init(ref reader);
            children["Finally"] = finall;
        }

        public class Override : Node
        {
            public override string NodeType { get; } = "ScriptState.Override";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["Index"] = reader.ReadByte();
                ScriptCode code = new ScriptCode();
                code.Init(ref reader);
                children["Code"] = code;
            }
        }
    }
}