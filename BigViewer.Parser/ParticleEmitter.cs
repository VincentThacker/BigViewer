using BigViewer.Core;

namespace BigViewer.Parser
{
    public class ParticleEmitter : Node, IPackKey
    {
        public override string NodeType { get; } = "ParticleEmitter";
        public uint PackKey { get; protected set; } = 0;

        public ParticleEmitter(uint packKey)
        {
            PackKey = packKey;
            children["PackKey"] = packKey;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            // m_Pack = pack;
            int pos = reader.Position;
            children["Archetype"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["Animations"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            children["SpawnRateMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["SpawnRateMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["LifeTimeMinimum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["LifeTimeMaximum"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["AutoAngle"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["GravityX"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            pos = reader.Position;
            children["GravityY"] = new InfoObject(reader.ReadSingle(), sizeof(float), pos);
            // m_VisibilitySet = -1;
            // m_MaximumParticleLifeTime = 0f;
            pos = reader.Position;
            InfoObject[] particlePropertyInterpolators = new InfoObject[8];
            for (int i = 0; i < 8; i++)
            {
                int pos2 = reader.Position;
                InfoObject[] particlePropertyInterpolatorColumn = new InfoObject[reader.ReadByte()];
                for (int j = 0; j < particlePropertyInterpolatorColumn.Length; j++)
                {
                    int pos3 = reader.Position;
                    ParticleInterpolator particlePropertyInterpolator = new ParticleInterpolator();
                    particlePropertyInterpolator.Init(ref reader);
                    particlePropertyInterpolatorColumn[j] = new InfoObject(particlePropertyInterpolator, reader.Position - pos3, pos3);
                    /*
                    float num2 = Math.FromMS(particleInterpolator.StartMS + particleInterpolator.DurationMS);
                    if (num2 > m_MaximumParticleLifeTime)
                    {
                        m_MaximumParticleLifeTime = num2;
                    }
                    */
                }
                particlePropertyInterpolators[i] = new InfoObject(particlePropertyInterpolatorColumn, reader.Position - pos2, pos2);
            }
            children["ParticlePropertyInterpolators"] = new InfoObject(particlePropertyInterpolators, reader.Position - pos, pos);

            pos = reader.Position;
            Node spawnPattern = reader.ReadByte() switch
            {
                0 => new ParticleSpawnPatternLine(), // Line
                1 => new ParticleSpawnPatternRect(), // Rect
                2 => new ParticleSpawnPatternCircle(), // Circle
                _ => throw new InvalidDataException("Invalid ParticleSpawnPattern!"),
            };
            spawnPattern.Init(ref reader);
            children["SpawnPattern"] = new InfoObject(spawnPattern, reader.Position - pos, pos);

            pos = reader.Position;
            Node spawnVelocity = reader.ReadByte() switch
            {
                0 => new ParticleSpawnVelocityLinear(), // Linear
                1 => new ParticleSpawnVelocityRadial(), // Radial
                _ => throw new InvalidDataException("Invalid ParticleSpawnVelocity!"),
            };
            spawnVelocity.Init(ref reader);
            children["SpawnVelocity"] = new InfoObject(spawnVelocity, reader.Position - pos, pos);
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                byte at = (byte)((InfoObject)children["Archetype"]).Obj;
                if (at >= 0 && at < targetFile.GetSpriteGlu().ArchetypeCount)
                {
                    children["Data"] = targetFile.GetSpriteGlu().GetArchetype(at);
                }
                else
                {
                    children["Data"] = $"[invalid] archetype {at} does not exist";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {(uint)children["PackKey"]} does not exist";
            }
        }
    }
}