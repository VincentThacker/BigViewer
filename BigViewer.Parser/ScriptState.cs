namespace BigViewer.Parser
{
    public class ScriptState : Node
    {
        public override string NodeType { get; } = "ScriptState";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["BaseState"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            InfoObject[] sequence = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < sequence.Length; i++)
            {
                int pos2 = reader.Position;
                sequence[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos2);
            }
            children["Sequence"] = new InfoObject(sequence, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] overrides = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < overrides.Length; i++)
            {
                int pos2 = reader.Position;
                Override overrid = new Override();
                overrid.Init(ref reader);
                overrides[i] = new InfoObject(overrid, reader.Position - pos2, pos2);
            }
            children["Overrides"] = new InfoObject(overrides, reader.Position - pos, pos);

            pos = reader.Position;
            ScriptCode code = new ScriptCode();
            code.Init(ref reader);
            children["Code"] = new InfoObject(code, reader.Position - pos, pos);

            pos = reader.Position;
            ScriptCode finall = new ScriptCode();
            finall.Init(ref reader);
            children["Finally"] = new InfoObject(finall, reader.Position - pos, pos);
        }

        public class Override : Node
        {
            public override string NodeType { get; } = "ScriptState.Override";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["Index"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

                pos = reader.Position;
                ScriptCode code = new ScriptCode();
                code.Init(ref reader);
                children["Code"] = new InfoObject(code, reader.Position - pos, pos);
            }
        }
    }
}