namespace BigViewer.Parser
{
    public class Planet : Node
    {
        public override string NodeType { get; } = "Planet";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = new InfoObject(name, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = new InfoObject(description, reader.Position - pos, pos);

            pos = reader.Position;
            children["GalaxyIdx"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);

            pos = reader.Position;
            GameSpriteGluRef thumb = new GameSpriteGluRef();
            thumb.Init(ref reader);
            children["Thumb"] = new InfoObject(thumb, reader.Position - pos, pos);

            pos = reader.Position;
            GameSpriteGluRef large = new GameSpriteGluRef();
            large.Init(ref reader);
            children["Large"] = new InfoObject(large, reader.Position - pos, pos);

            pos = reader.Position;
            GameSpriteGluRef cleared = new GameSpriteGluRef();
            cleared.Init(ref reader);
            children["Cleared"] = new InfoObject(cleared, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] missions = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < missions.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef mission = new GameObjectRef(9);
                mission.Init(ref reader);
                missions[i] = new InfoObject(mission, reader.Position - pos2, pos2);
            }
            children["Missions"] = new InfoObject(missions, reader.Position - pos, pos);

            pos = reader.Position;
            children["MinLevel"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}