namespace BigViewer.Parser
{
    public class Mission : Node
    {
        public override string NodeType { get; } = "Mission";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef title = new GameAssetRef(5);
            title.Init(ref reader);
            children["Title"] = title;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = description;
            GameAssetRef requirements = new GameAssetRef(5);
            requirements.Init(ref reader);
            children["Requirements"] = requirements;
            GameAssetRef overview = new GameAssetRef(5);
            overview.Init(ref reader);
            children["Overview"] = overview;
            GameObjectRef levelRef = new GameObjectRef(7);
            levelRef.Init(ref reader);
            children["LevelRef"] = levelRef;
            GameObjectRef[] objectives = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < objectives.Length; i++)
            {
                objectives[i] = new GameObjectRef(10);
                objectives[i].Init(ref reader);
            }
            children["Objectives"] = objectives;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            children["MissionType"] = reader.ReadByte();
            children["WaveFirst"] = reader.ReadUInt16();
            children["WaveRevolution"] = reader.ReadByte();
        }
    }
}