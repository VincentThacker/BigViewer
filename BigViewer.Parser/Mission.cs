namespace BigViewer.Parser
{
    public class Mission : Node
    {
        public override string NodeType { get; } = "Mission";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef title = new GameAssetRef(5);
            title.Init(ref reader);
            children["Title"] = new InfoObject(title, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef description = new GameAssetRef(5);
            description.Init(ref reader);
            children["Description"] = new InfoObject(description, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef requirements = new GameAssetRef(5);
            requirements.Init(ref reader);
            children["Requirements"] = new InfoObject(requirements, reader.Position - pos, pos);

            pos = reader.Position;
            GameAssetRef overview = new GameAssetRef(5);
            overview.Init(ref reader);
            children["Overview"] = new InfoObject(overview, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef levelRef = new GameObjectRef(7);
            levelRef.Init(ref reader);
            children["LevelRef"] = new InfoObject(levelRef, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] objectives = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < objectives.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef objective = new GameObjectRef(10);
                objective.Init(ref reader);
                objectives[i] = new InfoObject(objective, reader.Position - pos2, pos2);
            }
            children["Objectives"] = new InfoObject(objectives, reader.Position - pos, pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            children["MissionType"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["WaveFirst"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["WaveRevolution"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}