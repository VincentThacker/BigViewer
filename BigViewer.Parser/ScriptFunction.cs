namespace BigViewer.Parser
{
    public class ScriptFunction : Node
    {
        public override string NodeType { get; } = "ScriptFunction";

        public override void Init(ref SpanBinaryReader reader)
        {
            ScriptCode code = new ScriptCode();
            code.Init(ref reader);
            children["Code"] = code;
        }
    }
}