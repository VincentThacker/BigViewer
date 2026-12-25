using BigViewer.Core;

namespace BigViewer.Parser
{
    public class ParticleEffect : Node
    {
        public override string NodeType { get; } = "ParticleEffect";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["PackKey"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);
            pos = reader.Position;
            InfoObject[] emitters = new InfoObject[reader.ReadByte()];
            // m_LengthMS = 0;
            for (int i = 0; i < emitters.Length; i++)
            {
                int pos2 = reader.Position;
                ParticleEmitter emitter = new ParticleEmitter((uint)((InfoObject)children["PackKey"]).Obj);
                emitter.Init(ref reader);
                emitters[i] = new InfoObject(emitter, reader.Position - pos2, pos2);
                /*
                int endTimeMS = m_Emitters[i].GetEndTimeMS();
                if (endTimeMS > m_LengthMS)
                {
                    m_LengthMS = endTimeMS;
                }
                */
            }
            children["Emitters"] = new InfoObject(emitters, reader.Position - pos, pos);
        }

        public override void Expand(ResourcePack pack)
        {
            children["PackName"] = pack.GetPackNameByKey((uint)((InfoObject)children["PackKey"]).Obj);
            base.Expand(pack);
        }
    }
}