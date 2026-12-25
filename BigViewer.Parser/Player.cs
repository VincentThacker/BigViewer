namespace BigViewer.Parser
{
    public class Player : Node
    {
        public override string NodeType { get; } = "Player";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            MoveSetMesh moveSetMesh = new MoveSetMesh();
            moveSetMesh.Init(ref reader);
            children["MoveSet"] = new InfoObject(moveSetMesh, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef levelUpEffectRef = new GameObjectRef(11);
            levelUpEffectRef.Init(ref reader);
            children["LevelUpEffectRef"] = new InfoObject(levelUpEffectRef, reader.Position - pos, pos);

            pos = reader.Position;
            children["Scale"] = new InfoObject(reader.ReadUInt16(), sizeof(ushort), pos);

            pos = reader.Position;
            GameObjectRef ref1 = new GameObjectRef(-1);
            ref1.Init(ref reader);
            children["UnusedRef1"] = new InfoObject(ref1, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef ref2 = new GameObjectRef(-1);
            ref2.Init(ref reader);
            children["UnusedRef2"] = new InfoObject(ref2, reader.Position - pos, pos);

            pos = reader.Position;
            GameSpriteGluRef shadow = new GameSpriteGluRef();
            shadow.Init(ref reader);
            children["Shadow"] = new InfoObject(shadow, reader.Position - pos, pos);
        }
    }
}