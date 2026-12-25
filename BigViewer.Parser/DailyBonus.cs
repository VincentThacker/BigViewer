namespace BigViewer.Parser
{
    public class DailyBonus : Node
    {
        public override string NodeType { get; } = "DailyBonus";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] bonus = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < bonus.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef bonu = new GameObjectRef(18);
                bonu.Init(ref reader);
                bonus[i] = new InfoObject(bonu, reader.Position - pos2, pos2);
            }
            children["Bonus"] = new InfoObject(bonus, reader.Position - pos, pos);
            pos = reader.Position;
            children["DailyBonusMax"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}