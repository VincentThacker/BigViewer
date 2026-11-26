namespace BigViewer.Parser
{
    public class ScriptCode : Node
    {
        public override string NodeType { get; } = "ScriptCode";

        public override void Init(ref SpanBinaryReader reader)
        {
            byte b = reader.ReadByte();
            byte[] data = new byte[b + 1];
            data[0] = b;
            for (int i = 1; i <= b; i++)
            {
                data[i] = reader.ReadByte();
            }
            children["Data"] = data;
        }
    }
}