namespace BigViewer.Parser
{
    public class Challenge : Node
    {
        public override string NodeType { get; } = "Challenge";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["Difficulty"] = reader.ReadByte();
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = name;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = description;
            byte[] rewardParticipants = new byte[3];
            for (int i = 0; i < 3; i++)
            {
                rewardParticipants[i] = reader.ReadByte();
            }
            children["RewardParticipants"] = rewardParticipants;
            GameObjectRef[] rewards = new GameObjectRef[3];
            for (int i = 0; i < 3; i++)
            {
                rewards[i] = new GameObjectRef(18);
                rewards[i].Init(ref reader);
            }
            children["Rewards"] = rewards;
            GameObjectRef level = new GameObjectRef(7);
            level.Init(ref reader);
            children["Level"] = level;
            children["SessionCircumstance"] = reader.ReadUInt32();
            children["Kills"] = reader.ReadUInt16();
            children["KillCircumstance"] = reader.ReadUInt32();
            children["KillWeaponAttributes"] = reader.ReadUInt32();
            GameObjectTypeRef[] weapons = new GameObjectTypeRef[reader.ReadByte()];
            for (int i = 0; i < weapons.Length; i++)
            {
                weapons[i] = new GameObjectTypeRef();
                weapons[i].Init(ref reader);
            }
            children["Weapons"] = weapons;
            GameObjectRef[] enemies = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < enemies.Length; i++)
            {
                enemies[i] = new GameObjectRef(5);
                enemies[i].Init(ref reader);
            }
            children["WaveRangeStart"] = reader.ReadUInt16();
            children["WaveRangeEnd"] = reader.ReadUInt16();
            children["PerfectWaves"] = reader.ReadUInt16();
            children["LevelDelta"] = reader.ReadUInt16();
            children["FriendDelta"] = reader.ReadUInt16();
            GameObjectRef[] pickUps = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < pickUps.Length; i++)
            {
                pickUps[i] = new GameObjectRef(12);
                pickUps[i].Init(ref reader);
            }
        }
    }
}