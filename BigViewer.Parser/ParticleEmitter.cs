using BigViewer.Core;

namespace BigViewer.Parser
{
    public class ParticleEmitter : Node
    {
        public override string NodeType { get; } = "ParticleEmitter";

        public ParticleEmitter(uint packKey)
        {
            children["PackKey"] = packKey;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            // m_Pack = pack;
            children["Archetype"] = reader.ReadByte();
            children["Animations"] = reader.ReadUInt32();
            children["SpawnRateMinimum"] = reader.ReadSingle();
            children["SpawnRateMaximum"] = reader.ReadSingle();
            children["LifeTimeMinimum"] = reader.ReadSingle();
            children["LifeTimeMaximum"] = reader.ReadSingle();
            children["AutoAngle"] = reader.ReadByte();
            children["GravityX"] = reader.ReadSingle();
            children["GravityY"] = reader.ReadSingle();
            // m_VisibilitySet = -1;
            // m_MaximumParticleLifeTime = 0f;
            ParticleInterpolator[][] particlePropertyInterpolators = new ParticleInterpolator[8][];
            for (int i = 0; i < 8; i++)
            {
                particlePropertyInterpolators[i] = new ParticleInterpolator[reader.ReadByte()];
                for (int j = 0; j < particlePropertyInterpolators[i].Length; j++)
                {
                    particlePropertyInterpolators[i][j] = new ParticleInterpolator();
                    particlePropertyInterpolators[i][j].Init(ref reader);
                    /*
                    float num2 = Math.FromMS(particleInterpolator.StartMS + particleInterpolator.DurationMS);
                    if (num2 > m_MaximumParticleLifeTime)
                    {
                        m_MaximumParticleLifeTime = num2;
                    }
                    */
                }
            }

            Node spawnPattern = reader.ReadByte() switch
            {
                0 => new ParticleSpawnPatternLine(), // Line
                1 => new ParticleSpawnPatternRect(), // Rect
                2 => new ParticleSpawnPatternCircle(), // Circle
                _ => throw new InvalidDataException("Invalid ParticleSpawnPattern!"),
            };
            spawnPattern.Init(ref reader);
            children["SpawnPattern"] = spawnPattern;

            Node spawnVelocity = reader.ReadByte() switch
            {
                0 => new ParticleSpawnVelocityLinear(), // Linear
                1 => new ParticleSpawnVelocityRadial(), // Radial
                _ => throw new InvalidDataException("Invalid ParticleSpawnVelocity!"),
            };
            spawnVelocity.Init(ref reader);
            children["SpawnVelocity"] = spawnVelocity;
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                if ((byte)children["Archetype"] >= 0 && (byte)children["Archetype"] < targetFile.GetSpriteGlu().ArchetypeCount)
                {
                    children["Data"] = targetFile.GetSpriteGlu().GetArchetype((byte)children["Archetype"]);
                }
                else
                {
                    children["Data"] = $"[invalid] section {(byte)children["Archetype"]} does not exist";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {(uint)children["PackKey"]} does not exist";
            }
            base.Expand(pack);
        }
    }
}