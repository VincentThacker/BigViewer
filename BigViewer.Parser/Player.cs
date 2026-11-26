namespace BigViewer.Parser
{
    public class Player : Node
    {
        public override string NodeType { get; } = "Player";

        public override void Init(ref SpanBinaryReader reader)
        {
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            MoveSetMesh moveSetMesh = new MoveSetMesh();
            moveSetMesh.Init(ref reader);
            children["MoveSet"] = moveSetMesh;
            GameObjectRef levelUpEffectRef = new GameObjectRef(11);
            levelUpEffectRef.Init(ref reader);
            children["LevelUpEffectRef"] = levelUpEffectRef;
            children["Scale"] = reader.ReadUInt16();
            GameObjectRef ref1 = new GameObjectRef(-1);
            ref1.Init(ref reader);
            children["UnusedRef1"] = ref1;
            GameObjectRef ref2 = new GameObjectRef(-1);
            ref2.Init(ref reader);
            children["UnusedRef2"] = ref2;
            GameSpriteGluRef shadow = new GameSpriteGluRef();
            shadow.Init(ref reader);
            children["Shadow"] = shadow;
        }
    }
}