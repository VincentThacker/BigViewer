using BigViewer.Core;
using BigViewer.Parser;
using BigViewer.Utilities;

namespace BigViewer.MultiFile
{
    public partial class ResourceFileUI : UserControl
    {
        internal ResourceFile currentFile;
        public string PackName { get; private set; } = "";
        private int numObjectScriptSections = -1;
        private int[] objectScriptStartingIds = [];
        private MainWindow ownerForm;

        public ResourceFileUI(ResourceFile? _resourceFile, string _packName, MainWindow _ownerForm)
        {
            if (_resourceFile != null && _resourceFile.IsEnhanced)
            {
                currentFile = _resourceFile;
                PackName = _packName;
                ownerForm = _ownerForm;

                InitializeComponent();

                fileOptionsGroupBox.Enabled = true;
                viewButton.Enabled = true;
                parseButton.Enabled = true;
                exportAllButton.Enabled = true;
                additionalInfoButton.Enabled = true;
                spriteGluInfoButton.Enabled = true;
                resourceListContextMenu.Enabled = true;
                resourceListContextMenuItemView.Enabled = true;
                resourceListContextMenuItemExportSelected.Enabled = true;
                resourceListContextMenuItemParse.Enabled = true;

                //searchOptionsGroupBox.Enabled = true;
                //searchTabControl.Enabled = true;
                //foreach (Control control in searchTabPageBinary.Controls)
                //{
                //    control.Enabled = true;
                //}
                //searchTabPageNumberInput.Enabled = true;
                //ChangeSearchTabPageNumberButtons(0);
                //foreach (Control control in searchTabPageString.Controls)
                //{
                //    control.Enabled = true;
                //}
                //searchTabPageNumberInput.TextChanged += searchTabPageNumberInput_TextChanged;

                //searchDataOnlyCheckBox.Enabled = true;
                //searchButton.Enabled = true;
                DisplayInfoUI();

                numObjectScriptSections = currentFile.GetObjectScriptCountsItemCount();
                List<int> sectionIds = new List<int>(numObjectScriptSections + 1);
                int shiftVtoR = currentFile.GetRleEntryStartingId(currentFile.NamedSectionsRleIndex) - currentFile.GetRleEntryStartingVirtualId(currentFile.NamedSectionsRleIndex);
                for (int i = 0; i <= numObjectScriptSections; i++)
                {
                    sectionIds.Add(BigViewer.Core.Common.GetSmallestFifteenBits(currentFile.GetKeysetItem(currentFile.GameTocKeysetIndexInList, i)) + shiftVtoR);
                }
                objectScriptStartingIds = sectionIds.ToArray();
            }
            else
            {
                throw new ArgumentException("Parent resource cannot be null or not self-consistent!");
            }
        }

        private void viewButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                if (selectedIndex == 0)
                {
                    if (!Utils.IsIdAlreadyOpen((PackName, selectedIndex), ownerForm))
                    {
                        try
                        {
                            new AggEditor(currentFile, ownerForm.pathBox.Text, false, (PackName, selectedIndex)).Show(ownerForm);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else if (selectedIndex == currentFile.DictResId)
                {
                    if (!Utils.IsIdAlreadyOpen((PackName, selectedIndex), ownerForm))
                    {
                        try
                        {
                            new DictViewer(currentFile, ownerForm.pathBox.Text, (PackName, selectedIndex)).Show(ownerForm);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else if (currentFile.GetTypes(selectedIndex) == Constants.resourceTypeKeyset)
                {
                    if (!Utils.IsIdAlreadyOpen((PackName, selectedIndex), ownerForm))
                    {
                        try
                        {
                            new KeysetViewer(currentFile, ownerForm.pathBox.Text, (PackName, selectedIndex)).Show(ownerForm);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else if (selectedIndex == currentFile.ObjectScriptCountsResId)
                {
                    if (!Utils.IsIdAlreadyOpen((PackName, selectedIndex), ownerForm))
                    {
                        try
                        {
                            new ObjectScriptCountsViewer(currentFile, ownerForm.pathBox.Text, (PackName, selectedIndex)).Show(ownerForm);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                    }
                }
                else
                {
                    Utils.View(currentFile.GetRawData(selectedIndex).ToArray(), currentFile.GetTypes(selectedIndex), ownerForm.pathBox.Text, (PackName, selectedIndex), ownerForm);
                }
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }    

        private void parseButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                if (!Utils.IsIdAlreadyOpen((PackName, selectedIndex), ownerForm))
                {
                    try
                    {
                        int i = numObjectScriptSections;
                        while (objectScriptStartingIds[i] > selectedIndex && i > 0)
                        {
                            i--;
                        }
                        Node? node = BigViewer.Parser.Common.CreateReference(i);
                        if (node != null && currentFile.GetObjectScriptCount(i) > 0)
                        {
                            SpanBinaryReader sbr = new SpanBinaryReader(currentFile.GetRawData(selectedIndex));
                            node.Init(ref sbr);
                            ownerForm.ExpandNode(node);
                            new ParserView(node, ownerForm.pathBox.Text, (PackName, selectedIndex)).Show(ownerForm);
                        }
                        else
                        {
                            int dictEntryCount = currentFile.GetDictItemCount();
                            int selectedVirtualId = currentFile.RealToVirtualId(selectedIndex);
                            bool matchMovie = false;
                            for (int j = 0; j < dictEntryCount; j++)
                            {
                                KeyValuePair<uint, int> pair = currentFile.GetDictPairByIndex(j);
                                string keyName = BigViewer.Core.Common.GetDictKeyName(pair.Key);
                                if (keyName.Contains("GLU_MOVIE") && selectedVirtualId == BigViewer.Core.Common.GetSmallestFifteenBits(pair.Value))
                                {
                                    Movie movie = new Movie(keyName);
                                    SpanBinaryReader sbr = new SpanBinaryReader(currentFile.GetRawData(selectedIndex));
                                    movie.Init(ref sbr);
                                    ownerForm.ExpandNode(movie);
                                    new ParserView(movie, ownerForm.pathBox.Text, (PackName, selectedIndex)).Show(ownerForm);
                                    matchMovie = true;
                                    break;
                                }
                            }
                            if (!matchMovie)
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
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }

        private void exportAllButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog openDialog = new FolderBrowserDialog())
            {
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileNameWithoutExtension(ownerForm.pathBox.Text);
                    for (int i = 0; i < currentFile.ResourceCount; i++)
                    {
                        using (FileStream fs = new FileStream(Path.Combine(openDialog.SelectedPath, fileName + "_" + PackName + "_resource" + i.ToString() + Utils.GetTypeExt(currentFile.GetTypes(i))), FileMode.Create, FileAccess.Write))
                        {
                            fs.Write(currentFile.GetRawData(i));
                        }
                    }
                }
            }
        }

        private void additionalInfoButton_Click(object sender, EventArgs e)
        {
            if (!Utils.IsIdAlreadyOpen((PackName, Utils.enhancedInfoViewerId), ownerForm))
            {
                try
                {
                    new EnhancedInfoViewer(currentFile, ownerForm.pathBox.Text, PackName).Show(ownerForm);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
        }

        private void spriteGluInfoButton_Click(object sender, EventArgs e)
        {
            if (!Utils.IsIdAlreadyOpen((PackName, Utils.spriteGluInfoViewerId), ownerForm))
            {
                try
                {
                    new ParserView(currentFile.GetSpriteGlu(), ownerForm.pathBox.Text, (PackName, Utils.spriteGluInfoViewerId)).Show(ownerForm);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
        }

        private void resourceList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Handle the right click
            if (e.Button == MouseButtons.Right)
            {
                if (e.RowIndex >= 0 && e.RowIndex < resourceList.RowCount)
                {
                    resourceList.Rows[e.RowIndex].Selected = true;
                    resourceList.CurrentCell = resourceList.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    resourceListContextMenu.Show(Cursor.Position);
                }
            }
        }

        public void DisplayInfoUI()
        {
            infoBox.Items.Clear();
            resourceList.Rows.Clear();
            // Display file info
            infoBox.Items.Add("Resource count: " + currentFile.ResourceCount.ToString());
            infoBox.Items.Add("Header size: " + "0x" + currentFile.HeaderSize.ToString("X"));
            infoBox.Items.Add("TOC start: " + "0x" + currentFile.TableStart.ToString("X"));
            infoBox.Items.Add("Content start: " + "0x" + currentFile.ContentStart.ToString("X"));
            infoBox.Items.Add("RLE blocks: " + currentFile.RleCount.ToString());
            for (int i = 0; i < currentFile.RleCount; i++)
            {
                infoBox.Items.Add(currentFile.GetRleEntryStartingVirtualId(i).ToString() + " " + currentFile.GetRleEntryCount(i).ToString() + " " + currentFile.GetRleEntryStartingId(i).ToString());
            }
            // Populate DataGridView using resource list
            int[] virtualIds = currentFile.GetAllVirtualIds(false);
            for (int i = 0; i < currentFile.ResourceCount; i++)
            {
                resourceList.Rows.Add(i, currentFile.GetTypeName(i), "0x" + currentFile.GetOffset(i).ToString("X"), "0x" + currentFile.GetSize(i).ToString("X"), "0x" + currentFile.GetRawSize(i).ToString("X"), currentFile.GetFormatName(i), virtualIds[i]);
            }
            resourceList.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            resourceList.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);

            // Color special rows if enhanced
            resourceList.Rows[0].DefaultCellStyle.BackColor = Color.LightBlue;
            resourceList.Rows[currentFile.DictResId].DefaultCellStyle.BackColor = Color.LightCoral;
            foreach (int keysetResId in currentFile.GetKeysetResourceIds())
            {
                resourceList.Rows[keysetResId].DefaultCellStyle.BackColor = Color.LightGreen;
            }
            resourceList.Rows[currentFile.ObjectScriptCountsResId].DefaultCellStyle.BackColor = Color.Plum;
        }

        private void exportSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                // Resource res = currentFile.Resources[resourceList.SelectedRows[0].Index];
                Utils.SaveDataToFile(currentFile.GetRawData(selectedIndex), Utils.GetFileTypeFilter(currentFile.GetTypes(selectedIndex)), ownerForm.pathBox.Text, "_" + PackName + "_resource" + selectedIndex.ToString());
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }
    }
}
