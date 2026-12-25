namespace BigViewer.Parser
{
    public class Refinement : Node
    {
        public override string NodeType { get; } = "Refinement";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] slotDuration = new InfoObject[reader.ReadUInt16()];
            for (int i = 0; i < slotDuration.Length; i++)
            {
                int pos2 = reader.Position;
                slotDuration[i] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos2);
            }
            children["SlotDuration"] = new InfoObject(slotDuration, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] slotEfficiency = new InfoObject[reader.ReadUInt16()];
            for (ushort i = 0; i < slotEfficiency.Length; i++)
            {
                int pos2 = reader.Position;
                slotEfficiency[i] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos2);
            }
            children["SlotEfficiency"] = new InfoObject(slotEfficiency, reader.Position - pos, pos);

            // pos = reader.Position;
            InfoObject[][] slotCost = new InfoObject[2][];
            int siz = reader.ReadUInt16();
            slotCost[0] = new InfoObject[siz];
            slotCost[1] = new InfoObject[siz];
            for (int i = 0; i < siz; i++)
            {
                int pos2 = reader.Position;
                slotCost[0][i] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos2);
            }

            pos = reader.Position;
            children["UnusedParam"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);

            for (int i = 0; i < siz; i++)
            {
                int pos2 = reader.Position;
                slotCost[1][i] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos2);
            }
            children["SlotCost"] = slotCost;

            pos = reader.Position;
            InfoObject[] slotGating = new InfoObject[reader.ReadUInt16()];
            for (ushort i = 0; i < slotGating.Length; i++)
            {
                int pos2 = reader.Position;
                slotGating[i] = new InfoObject((sbyte)reader.ReadUInt32(), sizeof(uint), pos2);
            }
            children["SlotGating"] = new InfoObject(slotGating, reader.Position - pos, pos);
        }
    }
}