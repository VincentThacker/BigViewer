using System.Buffers.Binary;
using System.Text;

namespace BigViewer.Core
{
    public class ResourcePack
    {
        private OrderedDictionary<uint, string> packNames = [];
        private OrderedDictionary<uint, ResourceFile> resourceFiles = [];
        public string ArtSet { get; private set; } = "";

        public ResourcePack(string packTocDatPath)
        {
            string rawName = Path.GetFileNameWithoutExtension(packTocDatPath);
            string directory = Path.GetDirectoryName(packTocDatPath) ?? throw new ArgumentException("Invalid folder path!");
            if (Path.GetExtension(packTocDatPath) != ".dat" || rawName.Length < 9 || rawName[0..8] != "packTOC_")
            {
                throw new ArgumentException("Wrong file name!");
            }
            ArtSet = rawName[8..];
            byte[] packTocDat = File.ReadAllBytes(packTocDatPath);
            int numBytesRead = 0;

            int packCount = 0;
            List<string> fileNames = [];
            List<string> _packNames = [];
            List<int> tocVirtualIds = [];
            // Read packTOC dat
            while (numBytesRead < packTocDat.Length)
            {
                ushort fileNameLength = BinaryPrimitives.ReadUInt16BigEndian(packTocDat[numBytesRead..(numBytesRead + 2)]);
                numBytesRead += 2;
                string fileInfo = Encoding.UTF8.GetString(packTocDat[numBytesRead..(numBytesRead + fileNameLength)]);
                numBytesRead += fileNameLength;

                string fileName = fileInfo.Split(':')[0]; // pack0_core_xga, packX_xga
                int artSetInd = fileName.IndexOf(ArtSet);
                
                if (artSetInd >= 2)
                {
                    string _packName = fileName[0..(artSetInd - 1)];
                    if (_packNames.Contains(_packName))
                    {
                        throw new InvalidDataException("Duplicate file names!");
                    }
                    else
                    {
                        fileNames.Add(fileName);
                        _packNames.Add(_packName);
                    }
                }
                else
                {
                    throw new ArgumentException("Invalid file name!");
                }

                tocVirtualIds.Add(BinaryPrimitives.ReadInt32BigEndian(packTocDat[numBytesRead..(numBytesRead + 4)]));
                numBytesRead += 4;
                packCount++;
            }
            // Check that there is only one core pack
            if (_packNames.Count(x => x == Constants.corePackName) == 1)
            {
                for(int i = 0; i < packCount; i++)
                {
                    using (FileStream fs = new FileStream(Path.Combine(directory, fileNames[i] + ".big"), FileMode.Open, FileAccess.Read))
                    {
                        uint hash = Common.GetHash(_packNames[i]);
                        if (packNames.ContainsKey(hash) || resourceFiles.ContainsKey(hash))
                        {
                            throw new InvalidDataException("Duplicate pack hashes!");
                        }
                        ResourceFile file = new ResourceFile(fs);
                        file.DictResId = file.VirtualToRealId(tocVirtualIds[i]);
                        file.TryEnableEnhanced();
                        if (file.IsEnhanced)
                        {
                            packNames[hash] = _packNames[i];
                            resourceFiles[hash] = file;
                        }
                        else
                        {
                            packNames.Clear();
                            resourceFiles.Clear();
                            ArtSet = "";
                            throw new InvalidDataException("Resource file " + fileNames[i] + " is not self-consistent!");
                        }
                    }
                }
            }
            else
            {
                packNames.Clear();
                resourceFiles.Clear();
                ArtSet = "";
                throw new InvalidDataException("Number of core packs is incorrect!");
            }
        }

        /// <summary>
        /// Gets whether the pack contains the specified key.
        /// </summary>
        public bool ContainsPackKey(uint key) => packNames.ContainsKey(key);

        /// <summary>
        /// Gets all pack keys. For performance reasons, do not call more than necessary.
        /// </summary>
        public uint[] GetPackKeys() => packNames.Keys.ToArray();

        /// <summary>
        /// Gets the pack name by the specified key.
        /// </summary>
        public string GetPackNameByKey(uint key) => packNames[key];

        /// <summary>
        /// Gets the resource file by the specified key.
        /// </summary>
        public ResourceFile GetResourceFileByKey(uint key) => resourceFiles[key];
    }
}