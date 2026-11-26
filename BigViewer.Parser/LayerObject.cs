using BigViewer.Core;

namespace BigViewer.Parser
{
    public class LayerObject : Node
    {
        public override string NodeType { get; } = "LayerObject";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["MaxInstanceCount"] = reader.ReadUInt16();
            int num2 = reader.ReadByte();
            List<Instance> instances = [];
            for (int i = 0; i < num2; i++)
            {
                byte objectScriptSection = reader.ReadByte();
                int num4 = reader.ReadUInt16();
                int num5 = reader.ReadUInt16();
                for (int j = 0; j < num4; j++)
                {
                    Instance instance = new Instance(objectScriptSection);
                    instance.Init(ref reader);
                    instances.Add(instance);
                }
            }
            children["Instances"] = instances.ToArray();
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
                children["PackKey"] = reader.ReadUInt32();
                children["Section"] = SectionNumber + 1;
                children["ID"] = reader.ReadByte();
                byte b = reader.ReadByte();
                children["X"] = reader.ReadInt16();
                children["Y"] = reader.ReadInt16();
                children["Tag"] = reader.ReadByte();
                if (b == 0)
                {
                    children["SpawnData"] = "[none]";
                }
                else
                {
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
                    children["SpawnData"] = spawnData != null ? spawnData : "[none]";
                }
            }

            public override void Expand(ResourcePack pack)
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                base.Expand(pack);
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