namespace BigViewer.Parser
{
    public class TileLayer : Node
    {
        public override string NodeType { get; } = "TileLayer";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameObjectRef tileSet = new GameObjectRef(24);
            tileSet.Init(ref reader);
            children["TileSet"] = tileSet;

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
            children["Requirements"] = requirements.ToArray();

            object?[] layers = new object?[reader.ReadByte()];
            for (int i = 0; i < layers.Length; i++)
            {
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
                if (mapLayer != null)
                {
                    mapLayer.Init(ref reader);
                    layers[i] = mapLayer;
                    /*
                    if (mapLayer is LayerTile || mapLayer is LayerMovie)
                    {
                        mapLayer.Enabled = true;
                    }
                    else
                    {
                        mapLayer.Enabled = false;
                    }
                    */
                }
                else
                {
                    layers[i] = "[none]";
                }
            }
            children["Layers"] = layers;
        }
    }
}