using BigViewer.Core;

namespace BigViewer.Parser
{
    public class LayerObject : Node
    {
        public override string NodeType { get; } = "LayerObject";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["MaxInstanceCount"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            int num = reader.ReadByte();
            List<InfoObject> instances = [];
            for (int i = 0; i < num; i++)
            {
                byte objectScriptSection = reader.ReadByte();
                int num2 = reader.ReadUInt16();
                reader.ReadUInt16(); // num5
                for (int j = 0; j < num2; j++)
                {
                    int pos2 = reader.Position;
                    Instance instance = new Instance(objectScriptSection);
                    instance.Init(ref reader);
                    instances.Add(new InfoObject(instance, reader.Position - pos2, pos2));
                }
            }
            children["Instances"] = new InfoObject(instances.ToArray(), reader.Position - pos, pos);
        }

        public class Instance : Node
        {
            public override string NodeType { get; } = "LayerObject.Instance";
            public int SectionNumber { get; protected set; } = -1;

            public Instance(int objectScriptSection)
            {
                SectionNumber = objectScriptSection;
            }

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["PackKey"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
                children["Section"] = SectionNumber + 1;
                pos = reader.Position;
                children["ID"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                byte b = reader.ReadByte();
                pos = reader.Position;
                children["X"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Y"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
                pos = reader.Position;
                children["Tag"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                if (b == 0)
                {
                    children["SpawnData"] = "[none]";
                }
                else
                {
                    pos = reader.Position;
                    Node? spawnData = InitSpawnData(ref reader, SectionNumber switch
                    {
                        19 => 2, // PROP
                        11 => 3, // PARTICLE_EFFECT
                        15 => 0, // PLAYER
                        3 => 5, // BULLET
                        5 => 1, // ENEMY
                        12 => 4, // PICKUP
                        14 => 6, // PLATFORM
                        _ => 8,
                    });
                    children["SpawnData"] = spawnData != null ? new InfoObject(spawnData, reader.Position - pos, pos) : "[none]";
                }
            }

            public override void Expand(ResourcePack pack)
            {
                children["PackName"] = pack.GetPackNameByKey((uint)((InfoObject)children["PackKey"]).Obj);
            }

            public static Node? InitSpawnData(ref SpanBinaryReader reader, int levelObjectType)
            {

                Node? spawnData = levelObjectType switch
                {
                    6 => new PlatformSpawnData(), // PLATFORM
                    1 => new EnemySpawnData(), // ENEMY
                    0 => new PlayerSpawnData(), // PLAYER
                    _ => null,
                };
                spawnData?.Init(ref reader);
                return spawnData;
            }
        }
    }
}