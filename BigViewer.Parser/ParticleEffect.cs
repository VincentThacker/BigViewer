using BigViewer.Core;

namespace BigViewer.Parser
{
    public class ParticleEffect : Node
    {
        public override string NodeType { get; } = "ParticleEffect";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["PackKey"] = reader.ReadUInt32();
            ParticleEmitter[] emitters = new ParticleEmitter[reader.ReadByte()];
            // m_LengthMS = 0;
            for (int i = 0; i < emitters.Length; i++)
            {
                emitters[i] = new ParticleEmitter((uint)children["PackKey"]);
                emitters[i].Init(ref reader);
                /*
                int endTimeMS = m_Emitters[i].GetEndTimeMS();
                if (endTimeMS > m_LengthMS)
                {
                    m_LengthMS = endTimeMS;
                }
                */
            }
            children["Emitters"] = emitters;
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
            base.Expand(pack);
        }
    }
}