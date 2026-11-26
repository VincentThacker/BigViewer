namespace BigViewer.Parser
{
    public class TileSet : Node
    {
        public override string NodeType { get; } = "TileSet";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef[] textures = new GameAssetRef[reader.ReadByte()];
            for (int i = 0; i < textures.Length; i++)
            {
                textures[i] = new GameAssetRef(0);
                textures[i].Init(ref reader);
            }
            children["Textures"] = textures;
            int[][] unusedParams = new int[reader.ReadByte()][];
            for (int i = 0; i < unusedParams.Length; i++)
            {
                unusedParams[i] = new int[5];
                unusedParams[i][0] = reader.ReadByte();
                unusedParams[i][1] = reader.ReadUInt16();
                unusedParams[i][2] = reader.ReadUInt16();
                unusedParams[i][3] = reader.ReadUInt16();
                unusedParams[i][4] = reader.ReadUInt16();
            }
            children["UnusedParams"] = unusedParams;
        }
    }
}