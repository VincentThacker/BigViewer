using BinaryTools;

namespace BigViewer.Parser
{
    public class Refinement : Node
    {
        public override string NodeType { get; } = "Refinement";

        public override void Init(ref SpanBinaryReader reader)
        {
            uint[] slotDuration = new uint[reader.ReadUInt16()];
            for (int i = 0; i < slotDuration.Length; i++)
            {
                slotDuration[i] = reader.ReadUInt32();
            }
            children["SlotDuration"] = slotDuration;
            uint[] slotEfficiency = new uint[reader.ReadUInt16()];
            for (ushort i = 0; i < slotEfficiency.Length; i++)
            {
                slotEfficiency[i] = reader.ReadUInt32();
            }
            children["SlotEfficiency"] = slotEfficiency;
            uint[][] slotCost = new uint[2][];
            int siz = reader.ReadUInt16();
            slotCost[0] = new uint[siz];
            slotCost[1] = new uint[siz];
            for (int i = 0; i < siz; i++)
            {
                slotCost[0][i] = reader.ReadUInt32();
            }
            children["UnusedParam"] = reader.ReadUInt16();
            for (int i = 0; i < siz; i++)
            {
                slotCost[1][i] = reader.ReadUInt32();
            }
            children["SlotCost"] = slotCost;
            sbyte[] slotGating = new sbyte[reader.ReadUInt16()];
            for (ushort i = 0; i < slotGating.Length; i++)
            {
                slotGating[i] = (sbyte)reader.ReadUInt32();
            }
            children["SlotGating"] = slotGating;
        }
    }
}