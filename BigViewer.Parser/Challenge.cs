namespace BigViewer.Parser
{
    public class Challenge : Node
    {
        public override string NodeType { get; } = "Challenge";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["Difficulty"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = new InfoObject(name, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = new InfoObject(description, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] rewardParticipants = new InfoObject[3];
            for (int i = 0; i < rewardParticipants.Length; i++)
            {
                int pos2 = reader.Position;
                rewardParticipants[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos2);
            }
            children["RewardParticipants"] = new InfoObject(rewardParticipants, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] rewards = new InfoObject[3];
            for (int i = 0; i < rewards.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef reward = new GameObjectRef(18);
                reward.Init(ref reader);
                rewards[i] = new InfoObject(reward, reader.Position - pos2, pos2);
            }
            children["Rewards"] = new InfoObject(rewards, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef level = new GameObjectRef(7);
            level.Init(ref reader);
            children["Level"] = new InfoObject(level, reader.Position - pos, pos);

            pos = reader.Position;
            children["SessionCircumstance"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["Kills"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["KillCircumstance"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["KillWeaponAttributes"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);

            pos = reader.Position;
            InfoObject[] weapons = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < weapons.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectTypeRef weapon = new GameObjectTypeRef();
                weapon.Init(ref reader);
                weapons[i] = new InfoObject(weapon, reader.Position - pos2, pos2);
            }
            children["Weapons"] = new InfoObject(weapons, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] enemies = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < enemies.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef enemy = new GameObjectRef(5);
                enemy.Init(ref reader);
                enemies[i] = new InfoObject(enemy, reader.Position - pos2, pos2);
            }
            children["Enemies"] = new InfoObject(enemies, reader.Position - pos, pos);

            pos = reader.Position;
            children["WaveRangeStart"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["WaveRangeEnd"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["PerfectWaves"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["LevelDelta"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["FriendDelta"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);

            pos = reader.Position;
            InfoObject[] pickUps = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < pickUps.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef pickUp = new GameObjectRef(12);
                pickUp.Init(ref reader);
                pickUps[i] = new InfoObject(pickUp, reader.Position - pos2, pos2);
            }
            children["Pickups"] = new InfoObject(pickUps, reader.Position - pos, pos);
        }
    }
}