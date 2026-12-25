namespace BigViewer.Parser
{
    public class Pickup : Node
    {
        public override string NodeType { get; } = "Pickup";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef onCollectText = new GameAssetRef(5);
            onCollectText.Init(ref reader);
            children["OnCollectText"] = new InfoObject(onCollectText, reader.Position - pos, pos);

            pos = reader.Position;
            GameSpriteGluRef effectSgData = new GameSpriteGluRef();
            effectSgData.Init(ref reader);
            children["EffectSGData"] = new InfoObject(effectSgData, reader.Position - pos, pos);

            pos = reader.Position;
            GameObjectRef particleEffect = new GameObjectRef(11);
            particleEffect.Init(ref reader);
            children["ParticleEffect"] = new InfoObject(particleEffect, reader.Position - pos, pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            InfoObject[] items = new InfoObject[reader.ReadByte()];
            for (int i = 0; i < items.Length; i++)
            {
                int pos2 = reader.Position;
                GameObjectRef item = new GameObjectRef(22);
                item.Init(ref reader);
                items[i] = new InfoObject(item, reader.Position - pos2, pos2);
            }
            children["Item"] = new InfoObject(items, reader.Position - pos, pos);
        }
    }
}