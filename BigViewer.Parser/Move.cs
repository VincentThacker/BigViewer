namespace BigViewer.Parser
{
    public class Move : Node
    {
        public override string NodeType { get; } = "Move";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Animation"] = reader.ReadByte();
            children["Flip"] = reader.ReadByte() != 0;
            children["Direction"] = reader.ReadByte() switch
            {
                0 => "none",
                1 => "left",
                2 => "right",
                _ => "[unknown]",
            };
            children["AttackPoints"] = reader.ReadByte();
            int siz = reader.ReadByte();
            byte[] flags = new byte[siz * 3];
            byte[] sounds = new byte[siz];
            for (int i = 0; i < siz; i++)
            {
                int flagPos = i * 3;
                flags[flagPos] = reader.ReadByte();
                flags[flagPos + 1] = reader.ReadByte();
                flags[flagPos + 2] = reader.ReadByte();
                sounds[i] = reader.ReadByte();
            }
            children["Flags"] = flags;
            children["Sounds"] = sounds;
        }
    }
}