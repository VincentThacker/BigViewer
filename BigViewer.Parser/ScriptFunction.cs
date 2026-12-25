namespace BigViewer.Parser
{
    public class ScriptFunction : Node
    {
        public override string NodeType { get; } = "ScriptFunction";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            ScriptCode code = new ScriptCode();
            code.Init(ref reader);
            children["Code"] = new InfoObject(code, reader.Position - pos, pos);
        }
    }
}