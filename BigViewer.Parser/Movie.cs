namespace BigViewer.Parser
{
    public class Movie : Node
    {
        public override string NodeType { get; } = "Movie";

        public Movie()
        {
        }

        public Movie(string dictKeyName)
        {
            NodeType += (" (" + dictKeyName + ")");
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            children["ReferenceWidth"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["ReferenceHeight"] = new InfoObject(reader.ReadInt16(), sizeof(short), pos);
            pos = reader.Position;
            children["Length"] = new InfoObject(reader.ReadUInt32(), sizeof(uint), pos);

            pos = reader.Position;
            InfoObject[] movieObjects = new InfoObject[reader.ReadInt16()];
            // m_DrawList = new Node?[num];
            // m_NumRegions = 0;
            for (int i = 0; i < movieObjects.Length; i++)
            {
                int pos2 = reader.Position;
                Node? movieObject = reader.ReadByte() switch
                {
                    0 => new MovieSprite(), // MOTY_SPRITE
                    1 => new MovieTiledSprite(), // MOTY_TILED_SPRITE
                    3 => new MovieText(), // MOTY_TEXT
                    2 => new EmbeddedMovie(), // MOTY_EMBEDED_MOVIE
                    7 => new MovieFill(), // MOTY_FILL
                    8 => new MovieSoundSet(), // MOTY_SOUND_SET
                    6 => new MovieRegion(), // MOTY_USER_REGION
                    5 => new MovieChapter(), // MOTY_CHAPTER_SET
                    _ => null
                };
                movieObject?.Init(ref reader);
                movieObjects[i] = new InfoObject(movieObject, reader.Position - pos2, pos2);
            }
            children["MovieObjects"] = new InfoObject(movieObjects, reader.Position - pos, pos);
        }
    }
}