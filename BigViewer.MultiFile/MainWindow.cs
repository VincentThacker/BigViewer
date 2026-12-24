using BigViewer.Core;
using BigViewer.Parser;
using BigViewer.Utilities;

namespace BigViewer.MultiFile
{
    public partial class MainWindow : Form
    {
        private ResourcePack? currentPack;
        private OrderedDictionary<uint, int[]> objectScriptStartingIds = [];

        public MainWindow()
        {
            InitializeComponent();
        }

        private void openFileButton_Click(object sender, EventArgs e)
        {
            Reset();
            string selectedPath = Utils.OpenFilePath("DAT files (*.dat)|*.dat|All files (*.*)|*.*");
            if (selectedPath.Length > 0)
            {
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    currentPack = new ResourcePack(selectedPath);
                    pathBox.Text = selectedPath;
                    
                    foreach (uint key in currentPack.GetPackKeys())
                    {
                        TabPage resourcePage = new TabPage
                        {
                            Location = new Point(4, 34),
                            Padding = new Padding(3),
                            Size = new Size(1058, 864),
                            Text = currentPack.GetPackNameByKey(key),
                            UseVisualStyleBackColor = true
                        };
                        ResourceFile file = currentPack.GetResourceFileByKey(key);
                        resourcePage.Controls.Add(new ResourceFileUI(this, key) { Location = new Point(0, 0) });
                        int numObjectScriptSections = file.GetObjectScriptCountsItemCount();
                        List<int> sectionIds = new List<int>(numObjectScriptSections + 1);
                        int shiftVtoR = file.GetRleEntryStartingId(file.NamedSectionsRleIndex) - file.GetRleEntryStartingVirtualId(file.NamedSectionsRleIndex);
                        for (int i = 0; i <= numObjectScriptSections; i++)
                        {
                            sectionIds.Add(BigViewer.Core.Common.GetSmallestFifteenBits(file.GetKeysetItem(file.GameTocKeysetIndexInList, i)) + shiftVtoR);
                        }
                        objectScriptStartingIds[key] = sectionIds.ToArray();
                        resourceFileTabs.Controls.Add(resourcePage);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
                Cursor.Current = Cursors.Default;
            }
        }

        private void Reset()
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                if (Application.OpenForms[i] != this)
                {
                    Application.OpenForms[i].Close();
                }
            }
            currentPack = null;
            pathBox.Clear();
            resourceFileTabs.Controls.Clear();
            GC.Collect();
        }

        internal void ViewResource(uint packKey, int id)
        {
            if (currentPack != null)
            {
                string packName = currentPack.GetPackNameByKey(packKey);
                ResourceFile targetFile = currentPack.GetResourceFileByKey(packKey);
                if (id == 0)
                {
                    if (!Utils.IsIdAlreadyOpenView((packName, id), this))
                    {
                        try
                        {
                            new AggEditor(targetFile, pathBox.Text, false, (packName, id)).Show(this);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else if (id == targetFile.DictResId)
                {
                    if (!Utils.IsIdAlreadyOpenView((packName, id), this))
                    {
                        try
                        {
                            new DictViewer(targetFile, pathBox.Text, (packName, id)).Show(this);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else if (targetFile.GetTypes(id) == Constants.resourceTypeKeyset)
                {
                    if (!Utils.IsIdAlreadyOpenView((packName, id), this))
                    {
                        try
                        {
                            new KeysetViewer(targetFile, pathBox.Text, (packName, id)).Show(this);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else if (id == targetFile.ObjectScriptCountsResId)
                {
                    if (!Utils.IsIdAlreadyOpenView((packName, id), this))
                    {
                        try
                        {
                            new ObjectScriptCountsViewer(targetFile, pathBox.Text, (packName, id)).Show(this);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else
                {
                    Utils.View(targetFile.GetRawData(id).ToArray(), targetFile.GetTypes(id), pathBox.Text, (packName, id), this);
                }
            }
        }

        internal void ViewAdditionalInfo(uint packKey)
        {
            if (currentPack != null)
            {
                string packName = currentPack.GetPackNameByKey(packKey);
                if (!Utils.IsIdAlreadyOpenView((packName, Utils.enhancedInfoViewerId), this))
                {
                    try
                    {
                        new EnhancedInfoViewer(currentPack.GetResourceFileByKey(packKey), pathBox.Text, packName).Show(this);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }
                
            }
        }

        internal void ParseResource(uint packKey, int id)
        {
            if (currentPack != null)
            {
                string packName = currentPack.GetPackNameByKey(packKey);
                ResourceFile targetFile = currentPack.GetResourceFileByKey(packKey);
                int[] objectScriptStartingIdsFile = objectScriptStartingIds[packKey];
                if (!Utils.IsIdAlreadyOpenParse((packName, id), this))
                {
                    try
                    {
                        int i = objectScriptStartingIdsFile.Length - 1;
                        while (objectScriptStartingIdsFile[i] > id && i > 0)
                        {
                            i--;
                        }
                        Node? node = BigViewer.Parser.Common.CreateReference(i);
                        if (node != null && targetFile.GetObjectScriptCount(i) > 0)
                        {
                            SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData(id));
                            node.Init(ref sbr);
                            node.Expand(currentPack);
                            new ParserView(node, pathBox.Text, (packName, id)).Show(this);
                        }
                        else
                        {
                            int dictEntryCount = targetFile.GetDictItemCount();
                            int selectedVirtualId = targetFile.RealToVirtualId(id);
                            bool matchOtherSection = false;
                            for (int j = 0; j < dictEntryCount; j++)
                            {
                                KeyValuePair<uint, int> pair = targetFile.GetDictPairByIndex(j);
                                if (selectedVirtualId == BigViewer.Core.Common.GetSmallestFifteenBits(pair.Value))
                                {
                                    string keyName = BigViewer.Core.Common.GetDictKeyName(pair.Key);
                                    if (keyName.Contains("GLU_MOVIE") && keyName != "GLU_MOVIE__SOUNDS_")
                                    {
                                        Movie movie = new Movie(keyName);
                                        SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData(id));
                                        movie.Init(ref sbr);
                                        movie.Expand(currentPack);
                                        new ParserView(movie, pathBox.Text, (packName, id)).Show(this);
                                        matchOtherSection = true;
                                        break;
                                    }
                                    else if (keyName.Contains("BIN_FONT"))
                                    {
                                        GraphicFont font = new GraphicFont();
                                        SpanBinaryReader sbr = new SpanBinaryReader(targetFile.GetRawData(id));
                                        font.Init(ref sbr);
                                        font.Expand(currentPack);
                                        new ParserView(font, pathBox.Text, (packName, id)).Show(this);
                                        matchOtherSection = true;
                                        break;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                            if (!matchOtherSection)
                            {
                                MessageBox.Show("Invalid or empty section!", "Error");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }
            }
        }

        internal void ViewSpriteGluInfo(uint packKey)
        {
            if (currentPack != null)
            {
                string packName = currentPack.GetPackNameByKey(packKey);
                if (!Utils.IsIdAlreadyOpenView((packName, Utils.spriteGluInfoViewerId), this))
                {
                    try
                    {
                        new ParserView(currentPack.GetResourceFileByKey(packKey).GetSpriteGlu(), pathBox.Text, (packName, Utils.spriteGluInfoViewerId)).Show(this);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }

            }
        }

        internal void ExportResource(uint packKey, int id)
        {
            if (currentPack != null)
            {
                ResourceFile targetFile = currentPack.GetResourceFileByKey(packKey);
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    // saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                    saveDialog.FileName = Path.GetFileNameWithoutExtension(pathBox.Text) + "_" + currentPack.GetPackNameByKey(packKey) + "_resource" + id.ToString();
                    saveDialog.Filter = Utils.GetFileTypeFilter(targetFile.GetTypes(id));
                    saveDialog.FilterIndex = 1;
                    saveDialog.RestoreDirectory = true;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                        {
                            fs.Write(targetFile.GetRawData(id));
                        }
                    }
                }
            }
        }

        internal void ExportResourceListToCsv(uint packKey)
        {
            if (currentPack != null)
            {
                ResourceFile targetFile = currentPack.GetResourceFileByKey(packKey);
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    // saveDialog.InitialDirectory = Path.GetDirectoryName(pathBox.Text);
                    saveDialog.FileName = Path.GetFileNameWithoutExtension(pathBox.Text) + "_" + currentPack.GetPackNameByKey(packKey) + "_resourcelist";
                    saveDialog.Filter = "CSV files (*.csv)|*.csv";
                    saveDialog.FilterIndex = 1;
                    saveDialog.RestoreDirectory = true;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                        using (StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8))
                        {
                            int[] virtualIds = targetFile.GetAllVirtualIds(false);
                            sw.WriteLine("No.,Type,Offset,Size,Data Size,Format,Virtual ID");
                            for (int i = 0; i < targetFile.ResourceCount; i++)
                            {
                                sw.WriteLine(i.ToString() + "," + targetFile.GetTypeName(i) + ",0x" + targetFile.GetOffset(i).ToString("X") + ",0x" + targetFile.GetSize(i).ToString("X") + ",0x" + targetFile.GetRawSize(i).ToString("X") + "," + targetFile.GetFormatName(i) + "," + virtualIds[i].ToString());
                            }
                        }
                    }
                }
            }
        }

        internal void ExportAllResources(uint packKey)
        {
            if (currentPack != null)
            {
                string packName = currentPack.GetPackNameByKey(packKey);
                ResourceFile targetFile = currentPack.GetResourceFileByKey(packKey);
                using (FolderBrowserDialog openDialog = new FolderBrowserDialog())
                {
                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(pathBox.Text);
                        for (int i = 0; i < targetFile.ResourceCount; i++)
                        {
                            using (FileStream fs = new FileStream(Path.Combine(openDialog.SelectedPath, fileName + "_" + packName + "_resource" + i.ToString() + Utils.GetTypeExt(targetFile.GetTypes(i))), FileMode.Create, FileAccess.Write))
                            {
                                fs.Write(targetFile.GetRawData(i));
                            }
                        }
                    }
                }
            }
        }

        internal ResourceFile GetResourceFileByKey(uint packKey) => currentPack.GetResourceFileByKey(packKey);
    }
}