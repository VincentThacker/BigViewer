namespace BigViewer.Parser
{
    public class MovieTiledSprite : Node
    {
        public override string NodeType { get; } = "MovieTiledSprite";

        public override void Init(ref SpanBinaryReader reader)
        {
            MovieTiledSpriteKeyFrame[] keyFrames = new MovieTiledSpriteKeyFrame[reader.ReadUInt16()];
            for (int i = 0; i < keyFrames.Length; i++)
            {
                keyFrames[i] = new MovieTiledSpriteKeyFrame();
                keyFrames[i].Init(ref reader);
            }
            children["KeyFrames"] = keyFrames;
        }

        public class MovieTiledSpriteKeyFrame : Node
        {
            public override string NodeType { get; } = "MovieTiledSprite.MovieTiledSpriteKeyFrame";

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
                children["Width"] = reader.ReadInt16();
                children["Height"] = reader.ReadInt16();
                children["Visible"] = reader.ReadByte() != 0;
                children["SizeAnchor"] = reader.ReadByte();
                children["WidthAnchorObject"] = reader.ReadByte();
                children["HeightAnchorObject"] = reader.ReadByte();
                children["ArcheTypeID"] = reader.ReadByte();
                children["CharacterID"] = reader.ReadByte();
                children["AnimationID"] = reader.ReadByte();
                children["Loop"] = reader.ReadByte() != 0;
                children["U"] = reader.ReadInt32();
                children["V"] = reader.ReadInt32();
            }
        }
    }
}