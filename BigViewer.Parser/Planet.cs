namespace BigViewer.Parser
{
    public class Planet : Node
    {
        public override string NodeType { get; } = "Planet";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = name;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = description;
            children["GalaxyIdx"] = reader.ReadUInt16();
            GameSpriteGluRef thumb = new GameSpriteGluRef();
            thumb.Init(ref reader);
            children["Thumb"] = thumb;
            GameSpriteGluRef large = new GameSpriteGluRef();
            large.Init(ref reader);
            children["Large"] = large;
            GameSpriteGluRef cleared = new GameSpriteGluRef();
            cleared.Init(ref reader);
            children["Cleared"] = cleared;
            GameObjectRef[] missions = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < missions.Length; i++)
            {
                missions[i] = new GameObjectRef(9);
                missions[i].Init(ref reader);
            }
            children["Missions"] = missions;
            children["MinLevel"] = reader.ReadUInt16();
        }
    }
}