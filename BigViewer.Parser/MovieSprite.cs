namespace BigViewer.Parser
{
    public class MovieSprite : Node
    {
        public override string NodeType { get; } = "MovieSprite";

        public override void Init(ref SpanBinaryReader reader)
        {
            MovieSpriteKeyFrame[] keyFrames = new MovieSpriteKeyFrame[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                keyFrames[i] = new MovieSpriteKeyFrame();
                keyFrames[i].Init(ref reader);
            }
            children["KeyFrames"] = keyFrames;
        }

        public class MovieSpriteKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieSprite.MovieSpriteKeyFrame";

            public override void Init(ref SpanBinaryReader reader)
            {
                children["TimeMS"] = reader.ReadUInt32();
                children["X"] = reader.ReadInt16();
                children["Y"] = reader.ReadInt16();
                children["Alpha"] = reader.ReadInt32();
                children["ScaleX"] = reader.ReadInt32();
                children["ScaleY"] = reader.ReadInt32();
                children["Rotation"] = reader.ReadInt32();
                children["ZOrder"] = reader.ReadByte();
                children["LocalAnchor"] = reader.ReadByte();
                children["DestAnchor"] = reader.ReadByte();
                children["AnchorObject"] = reader.ReadByte();
                children["ArchetypeID"] = reader.ReadByte();
                children["CharacterID"] = reader.ReadByte();
                children["AnimationID"] = reader.ReadByte();
                children["Loop"] = reader.ReadByte() != 0;
                children["Visible"] = reader.ReadByte() != 0;
            }
        }
    }
}