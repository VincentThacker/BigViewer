using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameAssetRef : GameReference
    {
        public override string NodeType { get; } = "GameAssetRef";
        public int SectionNumber { get; protected set; } = -1;

        public GameAssetRef(int sectionNumber)
        {
            // 0: Image, 1: Audio, 2: Binary, 3: Requirements, 5: Strings (Agg)
            SectionNumber = sectionNumber;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            base.Init(ref reader);
            children["LocationInSection"] = reader.ReadInt32();
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey((uint)children["PackKey"]))
            {
                children["PackName"] = pack.GetPackNameByKey((uint)children["PackKey"]);
                if ((int)children["LocationInSection"] >= 0)
                {
                    if (SectionNumber >= 0 && SectionNumber < 4)
                    {
                        ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                        int actualSectionNumber = targetFile.GetObjectScriptCountsItemCount() + SectionNumber;
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(actualSectionNumber);
                        if ((int)children["LocationInSection"] < resourceCount)
                        {
                            children["Section"] = actualSectionNumber + 1;
                            children["Resource"] = startingRealId + (int)children["LocationInSection"];
                            children["Data"] = "[" + Common.GetNameOfGeneralSection(SectionNumber) + "]";
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {(int)children["LocationInSection"]} does not exist in section {SectionNumber}";
                        }
                    }
                    else if (SectionNumber == 5)
                    {
                        ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                        int numAggResources = targetFile.GetAggResourceCount();
                        // (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(SectionNumber);
                        if ((int)children["LocationInSection"] < numAggResources)
                        {
                            children["Section"] = "agg";
                            children["Resource"] = (int)children["LocationInSection"];
                            children["Data"] = System.Text.Encoding.UTF8.GetString(targetFile.GetRawDataInAgg((int)children["Resource"]));
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {(int)children["LocationInSection"]} does not exist in agg";
                        }
                    }
                    else if (SectionNumber == 8)
                    {
                        ResourceFile targetFile = pack.GetResourceFileByKey((uint)children["PackKey"]);
                        if (targetFile.GetDictContainsKey(Constants.dictKeyGluMovieMovie))
                        {
                            int resId = targetFile.VirtualToRealId(BigViewer.Core.Common.GetSmallestFifteenBits(targetFile.GetDictValueByKey(Constants.dictKeyGluMovieMovie))) + (int)children["LocationInSection"];
                            if (resId > 0 && resId < targetFile.ResourceCount)
                            {
                                children["Section"] = "movie";
                                children["Resource"] = resId;
                                children["Data"] = "[movie]";
                            }
                            else
                            {
                                children["Data"] = $"[invalid] resource {resId} does not exist in movies section";
                            }
                        }
                        else
                        {
                            children["Data"] = $"[invalid] movies section does not exist";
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