using BigViewer.Core;

namespace BigViewer.Parser
{
    public class GameAssetRef : GameReference
    {
        public override string NodeType { get; } = "GameAssetRef";
        public int SectionNumber { get; protected set; } = -1;
        protected int locationInSection = -1;
        public GameAssetRef(int sectionNumber)
        {
            // 0: Image, 1: Audio, 2: Binary, 3: Requirements, 5: Strings (Agg), 8: Movie
            SectionNumber = sectionNumber;
        }

        public override void Init(ref SpanBinaryReader reader)
        {
            base.Init(ref reader);
            int pos = reader.Position;
            locationInSection = reader.ReadInt32();
            children["LocationInSection"] = new InfoObject(locationInSection, sizeof(int), pos);
        }

        public override void Expand(ResourcePack pack)
        {
            if (pack.ContainsPackKey(packKey))
            {
                children["PackName"] = pack.GetPackNameByKey(packKey);
                if (locationInSection >= 0)
                {
                    if (SectionNumber >= 0 && SectionNumber <= 3)
                    {
                        ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                        int actualSectionNumber = targetFile.GetObjectScriptCountsItemCount() + SectionNumber;
                        (int startingRealId, _, int resourceCount) = targetFile.GetSectionInfo(actualSectionNumber);
                        if (locationInSection < resourceCount)
                        {
                            children["Section"] = actualSectionNumber + 1;
                            children["Resource"] = startingRealId + locationInSection;
                            children["Data"] = "[" + Common.GetNameOfGeneralSection(SectionNumber) + "]";
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {locationInSection} does not exist in section {SectionNumber}";
                        }
                    }
                    else if (SectionNumber == 5)
                    {
                        ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                        int numAggResources = targetFile.GetAggResourceCount();
                        if (locationInSection < numAggResources)
                        {
                            children["Section"] = "agg";
                            children["Resource"] = locationInSection;
                            children["Data"] = System.Text.Encoding.UTF8.GetString(targetFile.GetRawDataInAgg(locationInSection));
                        }
                        else
                        {
                            children["Data"] = $"[invalid] resource {locationInSection} does not exist in agg";
                        }
                    }
                    else if (SectionNumber == 8)
                    {
                        ResourceFile targetFile = pack.GetResourceFileByKey(packKey);
                        if (targetFile.GetDictContainsKey(Constants.dictKeyGluMovieMovie))
                        {
                            int virtualId = BigViewer.Core.Common.GetSmallestFifteenBits(targetFile.GetDictValueByKey(Constants.dictKeyGluMovieMovie)) + locationInSection;
                            int resId = targetFile.VirtualToRealId(virtualId);
                            if (resId > 0)
                            {
                                children["Section"] = "movie";
                                children["Resource"] = resId;
                                Movie movie;
                                int dictEntryCount = targetFile.GetDictItemCount();
                                string keyName = "";
                                bool matchMovieName = false;
                                for (int i = 0; i < dictEntryCount; i++)
                                {
                                    KeyValuePair<uint, int> pair = targetFile.GetDictPairByIndex(i);
                                    if (virtualId == BigViewer.Core.Common.GetSmallestFifteenBits(pair.Value))
                                    {
                                        keyName = BigViewer.Core.Common.GetDictKeyName(pair.Key);
                                        if (keyName.Contains("GLU_MOVIE") && keyName != "GLU_MOVIE__SOUNDS_")
                                        {
                                            matchMovieName = true;
                                        }
                                        break;
                                    }
                                }
                                if (matchMovieName)
                                {
                                    movie = new Movie(keyName);
                                }
                                else
                                {
                                    movie = new Movie();
                                }
                                SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData(resId));
                                movie.Init(ref sbr);
                                movie.Expand(pack);
                                children["Data"] = movie;
                                // children["Data"] = "[movie]";
                            }
                            else
                            {
                                children["Data"] = $"[invalid] resource {resId} does not exist";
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
                children["Data"] = $"[invalid] pack {packKey} does not exist";
            }
        }
    }
}