namespace BigViewer.Parser
{
    public class LayerTile : Node
    {
        public override string NodeType { get; } = "LayerTile";

        public override void Init(ref SpanBinaryReader reader)
        {
            children["UnusedParam"] = reader.ReadByte();
            children["Width"] = reader.ReadUInt16();
            children["Height"] = reader.ReadUInt16();
            Tile[] tiles = new Tile[(ushort)children["Width"] * (ushort)children["Height"]];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = new Tile();
                tiles[i].Init(ref reader);
            }
        }

        public class Tile : Node
        {
            public override string NodeType { get; } = "LayerTile.Tile";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["Tile"] = reader.ReadByte();
                children["Flip"] = reader.ReadByte();
            }
        }
    }
}