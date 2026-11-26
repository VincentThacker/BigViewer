namespace BigViewer.Parser
{
    public class Pickup : Node
    {
        public override string NodeType { get; } = "Pickup";

        public override void Init(ref SpanBinaryReader reader)
        {
            GameAssetRef onCollectText = new GameAssetRef(5);
            onCollectText.Init(ref reader);
            children["OnCollectText"] = onCollectText;
            GameSpriteGluRef effectSgData = new GameSpriteGluRef();
            effectSgData.Init(ref reader);
            children["EffectSGData"] = effectSgData;
            GameObjectRef particleEffect = new GameObjectRef(11);
            particleEffect.Init(ref reader);
            children["ParticleEffect"] = particleEffect;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = script;
            GameObjectRef[] items = new GameObjectRef[reader.ReadByte()];
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = new GameObjectRef(22);
                items[i].Init(ref reader);
            }
            children["Item"] = items;
        }
    }
}