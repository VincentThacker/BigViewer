namespace BigViewer.Parser
{
    public class DailyBonus : Node
    {
        public override string NodeType { get; } = "DailyBonus";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameObjectRef[] bonus = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < bonus.Length; i++)
            {
                bonus[i] = new GameObjectRef(18);
                bonus[i].Init(ref reader);
            }
            children["Bonus"] = bonus;
            children["DailyBonusMax"] = reader.ReadUInt16();
        }
    }
}