using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameObjectRef : Node
    {
        public override string NodeType { get; } = "GameObjectRef";
        public int SectionNumber { get; protected set; } = -1;

        public GameObjectRef(int sectionNumber)
        {
            SectionNumber = sectionNumber;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            uint packKey = reader.ReadUInt32();
            children["PackKey"] = packKey;
            children["LocationInSection"] = packKey != 0 ? reader.ReadByte() : byte.MaxValue;
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                if ((byte)children["LocationInSection"] >= 0 && (byte)children["LocationInSection"] < byte.MaxValue)
                {
                    ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                    Node? data = Common.CreateReference(SectionNumber);
                    if (data != null)
                    {
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(SectionNumber);
                        if ((byte)children["LocationInSection"] < resourceCount)
                        {
                            children["Section"] = SectionNumber + 1;
                            children["Resource"] = startingRealId + (byte)children["LocationInSection"];
                            SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData((int)children["Resource"]));
                            data.Init(ref sbr);
                            data.Expand(pack);
                            children["Data"] = data;
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {(byte)children["LocationInSection"]} does not exist in section {SectionNumber}";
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
                children["Data"] = $"[invalid] pack {(uint)children["PackKey"]} does not exist";
            }
        }
    }
}