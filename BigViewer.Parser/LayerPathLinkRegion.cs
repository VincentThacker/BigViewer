namespace BigViewer.Parser
{
    public class LayerPathLinkRegion : Node
    {
        public override string NodeType { get; } = "LayerPathLinkRegion";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] connections = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < connections.Length; i++)
            {
                int pos2 = reader.Position;
                connections[i] = new InfoObject(reader.ReadByte(), sizeof(byte), pos2);
            }
            children["Connections"] = new InfoObject(connections, reader.Position - pos, pos);

            pos = reader.Position;
            children["AreaRectangleTopLeftX"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["AreaRectangleTopLeftY"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["AreaRectangleWidth"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
            pos = reader.Position;
            children["AreaRectangleHeight"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);
        }
    }
}