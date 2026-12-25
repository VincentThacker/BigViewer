namespace BigViewer.Parser
{
    public class ScriptCode : Node
    {
        public override string NodeType { get; } = "ScriptCode";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            byte b = reader.ReadByte();
            InfoObject[] data = new InfoObject[b + 1];
            data[0] = new InfoObject(b, sizeof(byte), pos);
            for (int i = 1; i <= b; i++)
            {
                int pos2 = reader.Position;
                data[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos2);
            }
            children["Data"] = new InfoObject(data, reader.Position - pos, pos);
        }
    }
}