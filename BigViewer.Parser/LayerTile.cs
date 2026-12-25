namespace BigViewer.Parser
{
    public class LayerTile : Node
    {
        public override string NodeType { get; } = "LayerTile";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["UnusedParam"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            ushort width = reader.ReadUInt16();
            children["Width"] = new InfoObject(width, sizeof(ushort), pos);
            pos = reader.Position;
            ushort height = reader.ReadUInt16();
            children["Height"] = new InfoObject(height, sizeof(ushort), pos);

            pos = reader.Position;
            InfoObject[] tiles = new InfoObject[width * height];
            for (int i = 0; i < tiles.Length; i++)
            {
                int pos2 = reader.Position;
                Tile tile = new Tile();
                tile.Init(ref reader);
                tiles[i] = new InfoObject(tile, reader.Position - pos2, pos2);
            }
            children["TileMap"] = new InfoObject(tiles, reader.Position - pos, pos);
        }

        public class Tile : Node
        {
            public override string NodeType { get; } = "LayerTile.Tile";

            public override void Init(ref SpanBinaryReader reader)
            {
                int pos = reader.Position;
                children["Tile"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
                pos = reader.Position;
                children["Flip"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            }
        }
    }
}