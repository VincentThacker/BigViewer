namespace BigViewer.Parser
{
    public class PlayerProgress : Node
    {
        public override string NodeType { get; } = "PlayerProgress";

        public override void Init(ref SpanBinaryReader reader)
        {
            uint[] experiencePerLevel = new uint[reader.ReadUInt16()];
            for (int i = 0; i < experiencePerLevel.Length; i++)
            {
                experiencePerLevel[i] = reader.ReadUInt32();
            }
            children["ExperiencePerLevel"] = experiencePerLevel;
            ushort[] hitPointMaxAtLevel = new ushort[reader.ReadUInt16()];
            for (int i = 0; i < hitPointMaxAtLevel.Length; i++)
            {
                hitPointMaxAtLevel[i] = (ushort)reader.ReadUInt32();
            }
            children["HitPointAtMaxLevel"] = hitPointMaxAtLevel;
            children["FriendXPBonusPercentage"] = Math.Ceiling(Common.FromFixed16(reader.ReadInt32()) * 100) / 100;
            children["FriendXPBonusDailyCap"] = (uint)reader.ReadInt32();
        }
    }
}