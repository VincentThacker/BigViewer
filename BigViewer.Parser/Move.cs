namespace BigViewer.Parser
{
    public class Move : Node
    {
        public override string NodeType { get; } = "Move";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Animation"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Flip"] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos);
            pos = reader.Position;
            children["Direction"] = new InfoObject(reader.ReadByte() switch
            {
                0 => "none",
                1 => "left",
                2 => "right",
                _ => "[unknown]",
            }, sizeof(byte), pos);
            pos = reader.Position;
            children["AttackPoints"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            int siz = reader.ReadByte();
            InfoObject[] flags = new InfoObject[siz * 3];
            InfoObject[] sounds = new InfoObject[siz];
            for (int i = 0; i < siz; i++)
            {
                int flagPos = i * 3;
                // No need to use separate pos2 since arrays are not contiguous but interlaced; they don't have a size and are not wrapped in InfoObject
                pos = reader.Position;
                flags[flagPos] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                flags[flagPos + 1] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                flags[flagPos + 2] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                sounds[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            }
            children["Flags"] = flags;
            children["Sounds"] = sounds;
        }
    }
}