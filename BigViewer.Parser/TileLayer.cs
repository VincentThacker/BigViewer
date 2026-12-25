namespace BigViewer.Parser
{
    public class TileLayer : Node
    {
        public override string NodeType { get; } = "TileLayer";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameObjectRef tileSet = new GameObjectRef(24);
            tileSet.Init(ref reader);
            children["TileSet"] = new InfoObject(tileSet, reader.Position - pos, pos);

            pos = reader.Position;
            List<RequirementHash> requirements = [];
            int num = reader.ReadByte();
            for (int i = 0; i < num; i++)
            {
                byte type = reader.ReadByte();
                byte num2 = reader.ReadByte();
                for (int j = 0; j < num2; j++)
                {
                    uint packKey = reader.ReadUInt32();
                    byte index = reader.ReadByte();
                    RequirementHash requirement = new RequirementHash(packKey, type, index);
                    requirements.Add(requirement);
                }
            }
            children["Requirements"] = new InfoObject(requirements.ToArray(), reader.Position - pos, pos);

            pos = reader.Position;
            object?[] layers = new object?[reader.ReadByte()];
            for (int i = 0; i < layers.Length; i++)
            {
                int pos2 = reader.Position;
                Node? mapLayer = reader.ReadByte() switch
                {
                    0 => new LayerTile(), // MALT_TILE
                    1 => new LayerCollision(), // MALT_COLLISION
                    2 => new LayerObject(), // MALT_OBJECT
                    3 => new LayerMovie(), // MALT_MOVIE
                    4 => new LayerCamera(), // MALT_CAMERA
                    5 => new LayerPathLink(), // MALT_PATH
                    6 => new LayerPathMesh(), // MALT_PATH_MESH
                    _ => null,
                };
                mapLayer?.Init(ref reader);
                layers[i] = new InfoObject(mapLayer, reader.Position - pos2, pos2);
            }
            children["Layers"] = new InfoObject(layers, reader.Position - pos, pos);
        }
    }
}