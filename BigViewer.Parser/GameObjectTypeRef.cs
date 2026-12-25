using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameObjectTypeRef : GameObjectRef
    {
        public override string NodeType { get; } = "GameObjectTypeRef";

        public GameObjectTypeRef() : base(-1)
        {
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            int pos = reader.Position;
            SectionNumber = reader.ReadByte();
            children["Section"] = new InfoObject(SectionNumber + 1, sizeof(byte), pos);
            base.Init(ref reader);
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey(packKey))
            {
                children["PackName"] = pack.GetPackNameByKey(packKey);
                if (locationInSection >= 0 && locationInSection < byte.MaxValue)
                {
                    ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                    Node? data = Common.CreateReference(SectionNumber);
                    if (data != null)
                    {
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(SectionNumber);
                        if (locationInSection < resourceCount)
                        {
                            children["Resource"] = startingRealId + locationInSection;
                            SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData((int)children["Resource"]));
                            data.Init(ref sbr);
                            data.Expand(pack);
                            children["Data"] = data;
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {locationInSection} does not exist in section {SectionNumber}";
                        }
                    }
                    else
                    {
                        children["Data"] = $"[invalid] section {SectionNumber} does not exist";
                    }
                }
                else
                {
                    children["Data"] = "[unused]";
                }
            }
            else
            {
                children["Data"] = $"[invalid] pack {packKey} does not exist";
            }
        }
    }
}