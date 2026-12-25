namespace BigViewer.Parser
{
    public class Powerup : Node
    {
        public override string NodeType { get; } = "Powerup";

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            GameAssetRef name = new GameAssetRef(5);
            name.Init(ref reader);
            children["Name"] = new InfoObject(name, reader.Position - pos, pos);

            pos = reader.Position;
            GameSpriteGluRef powerupSgData = new GameSpriteGluRef();
            powerupSgData.Init(ref reader);
            children["PowerupSGData"] = new InfoObject(powerupSgData, reader.Position - pos, pos);

            pos = reader.Position;
            children["DisabledAnimation"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["ControlStickAnimation"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);

            pos = reader.Position;
            Script script = new Script();
            script.Init(ref reader);
            children["Script"] = new InfoObject(script, reader.Position - pos, pos);

            pos = reader.Position;
            children["Maximum"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
            pos = reader.Position;
            children["AfterDeath"] = new InfoObject(reader.ReadByte() != 0, sizeof(byte), pos);

            pos = reader.Position;
            GameObjectRef smartilleryEffect = new GameObjectRef(11);
            smartilleryEffect.Init(ref reader);
            children["SmartilleryEffect"] = new InfoObject(smartilleryEffect, reader.Position - pos, pos);

            pos = reader.Position;
            children["UnusedParam"] = new InfoObject(reader.ReadByte(), sizeof(byte), pos);
        }
    }
}