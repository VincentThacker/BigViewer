namespace BigViewer.Parser
{
    public class TileSet : Node
    {
        public override string NodeType { get; } = "TileSet";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            InfoObject[] textures = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < textures.Length; i++)
            {
                int pos2 = reader.Position;
                GameAssetRef texture = new GameAssetRef(0);
                texture.Init(ref reader);
                textures[i] = new InfoObject(texture, reader.Position - pos2, pos2);
            }
            children["Textures"] = new InfoObject(textures, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] unusedParams = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < unusedParams.Length; i++)
            {
                int pos2 = reader.Position;
                InfoObject[] unusedParamColumn = new InfoObject[5];
                int pos3 = reader.Position;
                unusedParamColumn[0] = new InfoObject(reader.ReadByte(), sizeof(byte), pos3);
                pos3 = reader.Position;
                unusedParamColumn[1] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos3);
                pos3 = reader.Position;
                unusedParamColumn[2] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos3);
                pos3 = reader.Position;
                unusedParamColumn[3] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos3);
                pos3 = reader.Position;
                unusedParamColumn[4] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos3);
                unusedParams[i] = new InfoObject(unusedParamColumn, reader.Position - pos2, pos2);
            }
            children["UnusedParams"] = new InfoObject(unusedParams, reader.Position - pos, pos);
        }
    }
}