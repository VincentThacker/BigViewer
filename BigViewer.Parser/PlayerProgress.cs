namespace BigViewer.Parser
{
    public class PlayerProgress : Node
    {
        public override string NodeType { get; } = "PlayerProgress";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] experiencePerLevel = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < experiencePerLevel.Length; i++)
            {
                int pos2 = reader.Position;
                experiencePerLevel[i] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos2);
            }
            children["ExperiencePerLevel"] = new InfoObject(experiencePerLevel, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] hitPointMaxAtLevel = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < hitPointMaxAtLevel.Length; i++)
            {
                int pos2 = reader.Position;
                hitPointMaxAtLevel[i] = new InfoObject((ushort)reader.ReadUInt32(), sizeof(uint), pos2);
            }
            children["HitPointAtMaxLevel"] = new InfoObject(hitPointMaxAtLevel, reader.Position - pos, pos);

            pos = reader.Position;
            children["FriendXPBonusPercentage"] = new InfoObject(Math.Ceiling(Common.FromFixed16(reader.ReadInt32()) * 100) / 100, sizeof(int), pos);
            pos = reader.Position;
            children["FriendXPBonusDailyCap"] = new InfoObject((uint)reader.ReadInt32(), sizeof(int), pos);
        }
    }
}