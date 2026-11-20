using System.Text;

using BigViewer.Core;

namespace BigViewer.UI
{
    public partial class MainWindow : Form, IUpdatableForm
    {
        internal ResourceFile? currentFile;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void viewButton_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                if (resourceList.SelectedRows.Count == 1)
                {
                    int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                    if (currentFile.IsEnhanced)
                    {
                        if (selectedIndex == 0)
                        {
                            if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                            {
                                try
                                {
                                    new AggEditor(currentFile, pathBox.Text, false, selectedIndex).Show(this);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                                }
                            }
                        }
                        else if (selectedIndex == currentFile.DictResId)
                        {
                            if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                            {
                                try
                                {
                                    new DictViewer(currentFile, pathBox.Text, selectedIndex).Show(this);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                                }
                            }
                        }
                        else if (currentFile.GetTypes(selectedIndex) == Constants.resourceTypeKeyset)
                        {
                            if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                            {
                                try
                                {
                                    new KeysetViewer(currentFile, pathBox.Text, selectedIndex).Show(this);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                                }
                            }
                        }
                        else if (selectedIndex == currentFile.ObjectScriptCountsResId)
                        {
                            if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                            {
                                try
                                {
                                    new ObjectScriptCountsViewer(currentFile, pathBox.Text, selectedIndex).Show(this);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                                }
                            }
                        }
                        else
                        {
                            Utils.View(currentFile.GetRawData(selectedIndex).ToArray(), currentFile.GetTypes(selectedIndex), pathBox.Text, selectedIndex, this);
                        }
                    }
                    else
                    {
                        Utils.View(currentFile.GetRawData(selectedIndex).ToArray(), currentFile.GetTypes(selectedIndex), pathBox.Text, selectedIndex, this);
                    }
                }
                else
                {
                    MessageBox.Show("Number of selected items is incorrect!", "Error");
                }
            }
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                if (resourceList.SelectedRows.Count == 1)
                {
                    int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                    if (currentFile.IsEnhanced)
                    {
                        if (selectedIndex == 0)
                        {
                            if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                            {
                                try
                                {
                                    new AggEditor(currentFile, pathBox.Text, true, selectedIndex).Show(this);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                                }
                            }
                        }
                        else if (selectedIndex == currentFile.DictResId || currentFile.GetKeysetResourceIds().Contains(selectedIndex) || selectedIndex == currentFile.ObjectScriptCountsResId)
                        {
                            MessageBox.Show("This resource cannot be directly edited!", "Error");
                        }
                        else
                        {
                            Utils.EditInHexEditor(currentFile.GetRawData(selectedIndex), (int resIdToUpdate, byte[] newRawData) => { currentFile.ReplaceResourceRaw(resIdToUpdate, newRawData); DisplayInfoUI(); }, pathBox.Text, selectedIndex, this);
                        }
                    }
                    else
                    {
                        Utils.EditInHexEditor(currentFile.GetRawData(selectedIndex), (int resIdToUpdate, byte[] newRawData) => { currentFile.ReplaceResourceRaw(resIdToUpdate, newRawData); DisplayInfoUI(); }, pathBox.Text, selectedIndex, this);
                    }
                }
                else
                {
                    MessageBox.Show("Number of selected items is incorrect!", "Error");
                }
            }
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void replaceButton_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                if (resourceList.SelectedRows.Count == 1)
                {
                    int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                    string selectedPath = Utils.OpenFilePath(Utils.GetFileTypeFilter(currentFile.GetTypes(selectedIndex)));
                    if (selectedPath.Length > 0)
                    {
                        try
                        {
                            currentFile.ReplaceResourceRaw(selectedIndex, File.ReadAllBytes(selectedPath));
                            DisplayInfoUI();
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
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void changeTypeButton_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                if (resourceList.SelectedRows.Count == 1)
                {
                    int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                    object? choice = Utils.ComboBoxDialog(["data", "string", "png", "wav"], true, "Select new type", this);
                    uint newType = choice switch
                    {
                        null => 0,
                        "data" => Constants.resourceTypeData,
                        "string" => Constants.resourceTypeString,
                        "png" => Constants.resourceTypePng,
                        "wav" => Constants.resourceTypeWav,
                        _ => (new Func<string, uint>((input) => { try { return Convert.ToUInt32(input, 16); } catch { MessageBox.Show("Invalid input!", "Error"); return 0; } }))((string)choice),
                    };
                    if (newType != 0)
                    {
                        try
                        {
                            currentFile.ChangeResourceType(selectedIndex, newType);
                            resourceList.SelectedRows[0].Cells[1].Value = currentFile.GetTypeName(selectedIndex);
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
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void changeFormatButton_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                if (resourceList.SelectedRows.Count == 1)
                {
                    int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                    object? choice = Utils.ComboBoxDialog(["none", "zlib"], false, "Select new format", this);
                    uint newFormat = choice switch
                    {
                        null => 0u,
                        "none" => 1u,
                        "zlib" => 2u,
                        _ => 0u,
                    };
                    if (newFormat != 0u)
                    {
                        try
                        {
                            currentFile.ChangeResourceFormat(selectedIndex, newFormat);
                            DisplayInfoUI();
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
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            if (searchTabControl.TabPages[searchTabControl.SelectedIndex] == searchTabPageBinary)
            {
                SearchAndDisplayResult(Utils.ConvertByteString(searchTabPageBinaryInput.Text));
            }
            else if (searchTabControl.TabPages[searchTabControl.SelectedIndex] == searchTabPageNumber)
            {
                if (searchTabPageNumber16Bit.Checked == true)
                {
                    if (searchTabPageNumberInput.Text.Contains('.'))
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(Half.Parse(searchTabPageNumberInput.Text)));
                    }
                    else if (searchTabPageNumberInput.Text.Contains('-'))
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(short.Parse(searchTabPageNumberInput.Text)));
                    }
                    else
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(ushort.Parse(searchTabPageNumberInput.Text)));
                    }
                }
                else if (searchTabPageNumber32Bit.Checked == true)
                {
                    if (searchTabPageNumberInput.Text.Contains('.'))
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(float.Parse(searchTabPageNumberInput.Text)));
                    }
                    else if (searchTabPageNumberInput.Text.Contains('-'))
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(int.Parse(searchTabPageNumberInput.Text)));
                    }
                    else
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(uint.Parse(searchTabPageNumberInput.Text)));
                    }
                }
                else if (searchTabPageNumber64Bit.Checked == true)
                {
                    if (searchTabPageNumberInput.Text.Contains('.'))
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(double.Parse(searchTabPageNumberInput.Text)));
                    }
                    else
                    {
                        SearchAndDisplayResult(BitConverter.GetBytes(long.Parse(searchTabPageNumberInput.Text)));
                    }
                }
                else
                {
                    MessageBox.Show("No length selected!", "Error");
                }
            }
            else if (searchTabControl.TabPages[searchTabControl.SelectedIndex] == searchTabPageString)
            {
                if (searchTabPageStringLatin.Checked == true)
                {
                    try
                    {
                        SearchAndDisplayResult(Encoding.Latin1.GetBytes(searchTabPageStringInput.Text));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }
                else if (searchTabPageStringUTF16.Checked == true)
                {
                    try
                    {
                        SearchAndDisplayResult(Encoding.Unicode.GetBytes(searchTabPageStringInput.Text));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }
            }
        }

        private void resultsBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            resourceList.CurrentCell = resourceList.Rows[int.Parse(Utils.resultsBoxIdRegex.Match(resultsBox.GetItemText(resultsBox.SelectedItem) ?? "0:").Value)].Cells[0];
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

        private void searchTabPageNumberInput_TextChanged(object? sender, EventArgs e)
        {
            ChangeSearchTabPageNumberButtons(Utils.ParseNumber(searchTabPageNumberInput.Text));
        }

        private void ChangeSearchTabPageNumberButtons(int mode)
        {
            switch (mode)
            {
                case 1:
                    searchTabPageNumber16Bit.Enabled = true;
                    searchTabPageNumber32Bit.Enabled = true;
                    searchTabPageNumber64Bit.Enabled = true;
                    return;
                case 2:
                    searchTabPageNumber16Bit.Checked = false;
                    searchTabPageNumber16Bit.Enabled = false;
                    searchTabPageNumber32Bit.Enabled = true;
                    searchTabPageNumber64Bit.Enabled = true;
                    return;
                case 3:
                    searchTabPageNumber16Bit.Checked = false;
                    searchTabPageNumber32Bit.Checked = false;
                    searchTabPageNumber16Bit.Enabled = false;
                    searchTabPageNumber32Bit.Enabled = false;
                    searchTabPageNumber64Bit.Enabled = true;
                    return;
                default:
                    searchTabPageNumber16Bit.Checked = false;
                    searchTabPageNumber32Bit.Checked = false;
                    searchTabPageNumber64Bit.Checked = false;
                    searchTabPageNumber16Bit.Enabled = false;
                    searchTabPageNumber32Bit.Enabled = false;
                    searchTabPageNumber64Bit.Enabled = false;
                    return;
            }
        }

        private void SearchAndDisplayResult(byte[] pattern)
        {
            if (currentFile != null && pattern.Length > 0)
            {
                resultsBox.Items.Clear();
                for (int i = 0; i < currentFile.ResourceCount; i++)
                {
                    if (!searchDataOnlyCheckBox.Checked || currentFile.GetTypes(i) == Constants.resourceTypeData)
                    {
                        int[] resu = Common.FindSequence(currentFile.GetRawData(i), pattern);
                        int resCount = resu.Length;
                        if (resCount > 0)
                        {
                            string[] searchResults = new string[resCount];
                            for (int j = 0; j < resCount; j++)
                            {
                                searchResults[j] = "0x" + resu[j].ToString("X");
                            }
                            resultsBox.Items.Add(i + ": " + string.Join(", ", searchResults));
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No file is open or input is invalid!", "Error");
            }
        }

        public void SetTitle(string suffix)
        {
            this.Text = "Big Viewer";
        }

        public void DisplayInfoUI()
        {
            if (currentFile != null)
            {
                int prevSelect = (resourceList.SelectedRows.Count == 1) ? (int)resourceList.SelectedRows[0].Cells[0].Value : -1;
                infoBox.Items.Clear();
                resultsBox.Items.Clear();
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
                if (currentFile.IsEnhanced)
                {
                    resourceList.Rows[0].DefaultCellStyle.BackColor = Color.LightBlue;
                    resourceList.Rows[currentFile.DictResId].DefaultCellStyle.BackColor = Color.LightCoral;
                    foreach (int keysetResId in currentFile.GetKeysetResourceIds())
                    {
                        resourceList.Rows[keysetResId].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    resourceList.Rows[currentFile.ObjectScriptCountsResId].DefaultCellStyle.BackColor = Color.Plum;
                }
                else
                {
                    resourceList.Rows[0].DefaultCellStyle.BackColor = Color.Red;
                }

                // Return to previously selected row
                if (prevSelect >= 0)
                {
                    resourceList.Rows[prevSelect].Selected = true;
                    resourceList.CurrentCell = resourceList.Rows[prevSelect].Cells[0];
                }
            }
        }

        public void DisplayInfoUIFixedSizeViewers()
        {
            foreach (Form childForm in this.OwnedForms.Where(f => f is FixedSizeViewer))
            {
                ((FixedSizeViewer)childForm).DisplayInfoUI();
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
            currentFile = null;
            pathBox.Clear();
            infoBox.Items.Clear();
            resultsBox.Items.Clear();
            resourceList.Rows.Clear();
            GC.Collect();
            editButton.Enabled = false;
            viewButton.Enabled = false;
            replaceButton.Enabled = false;
            changeTypeButton.Enabled = false;
            changeFormatButton.Enabled = false;
            fileOptionsGroupBox.Enabled = false;
            exportSelectedToolStripMenuItem.Enabled = false;
            exportAllToolStripMenuItem.Enabled = false;
            exportToCsvToolStripMenuItem.Enabled = false;
            saveFileToolStripMenuItem.Enabled = false;
            additionalInfoToolStripMenuItem.Enabled = false;
            addResourceToolStripMenuItem.Enabled = false;
            editSpriteGluParamsToolStripMenuItem.Enabled = false;
            resourceListContextMenuItemView.Enabled = false;
            resourceListContextMenuItemExportSelected.Enabled = false;
            resourceListContextMenuItemEdit.Enabled = false;
            resourceListContextMenuItemReplace.Enabled = false;
            resourceListContextMenuItemChangeType.Enabled = false;
            resourceListContextMenuItemChangeFormat.Enabled = false;
            resourceListContextMenu.Enabled = false;

            searchTabPageNumberInput.TextChanged -= searchTabPageNumberInput_TextChanged;
            foreach (Control control in searchTabPageBinary.Controls)
            {
                control.Enabled = false;
            }
            searchTabPageNumberInput.Enabled = false;
            ChangeSearchTabPageNumberButtons(0);
            foreach (Control control in searchTabPageString.Controls)
            {
                control.Enabled = false;
            }
            searchTabControl.Enabled = false;

            searchDataOnlyCheckBox.Enabled = false;
            searchButton.Enabled = false;
            searchOptionsGroupBox.Enabled = false;
        }

        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reset();
            string selectedPath = Utils.OpenFilePath("BIG files (*.big)|*.big|All files (*.*)|*.*");
            if (selectedPath.Length > 0)
            {
                try
                {
                    using (FileStream fs = new FileStream(selectedPath, FileMode.Open, FileAccess.Read))
                    {
                        currentFile = new ResourceFile(fs);
                    }
                    // currentFile = new ResourceFile(File.ReadAllBytes(selectedPath));

                    int[] result = currentFile.ScanForEligibleDict(true);
                    if (result.Length == 1)
                    {
                        MessageBox.Show("Automatically selected dictionary resource found at index " + result[0].ToString(), "Info");
                        currentFile.TryEnableEnhanced();
                        if (currentFile.IsEnhanced)
                        {
                            MessageBox.Show("The current file is self-consistent. Additional information can be viewed.", "Info");
                            additionalInfoToolStripMenuItem.Enabled = true;
                            addResourceToolStripMenuItem.Enabled = true;
                            editSpriteGluParamsToolStripMenuItem.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("The current file is not self-consistent. Additional information cannot be viewed.", "Info");
                        }
                    }
                    else if (result.Length == 0)
                    {
                        MessageBox.Show("No eligible dictionary resources found; operating in manual mode", "Info");
                    }
                    else
                    {
                        object? choice = Utils.ComboBoxDialog(result.Cast<object>(), false, "Select dictionary resource", this);
                        if (choice != null)
                        {
                            currentFile.DictResId = (int)choice;
                            currentFile.TryEnableEnhanced();
                            if (currentFile.IsEnhanced)
                            {
                                MessageBox.Show("The current file is self-consistent. Additional information can be viewed.", "Info");
                                additionalInfoToolStripMenuItem.Enabled = true;
                                addResourceToolStripMenuItem.Enabled = true;
                                editSpriteGluParamsToolStripMenuItem.Enabled = true;
                            }
                            else
                            {
                                MessageBox.Show("The current file is not self-consistent. Additional information cannot be viewed.", "Info");
                            }
                        }
                    }

                    pathBox.Text = selectedPath;

                    fileOptionsGroupBox.Enabled = true;
                    viewButton.Enabled = true;
                    editButton.Enabled = true;
                    replaceButton.Enabled = true;
                    changeTypeButton.Enabled = true;
                    changeFormatButton.Enabled = true;
                    exportSelectedToolStripMenuItem.Enabled = true;
                    exportAllToolStripMenuItem.Enabled = true;
                    exportToCsvToolStripMenuItem.Enabled = true;
                    saveFileToolStripMenuItem.Enabled = true;
                    resourceListContextMenu.Enabled = true;
                    resourceListContextMenuItemView.Enabled = true;
                    resourceListContextMenuItemExportSelected.Enabled = true;
                    resourceListContextMenuItemEdit.Enabled = true;
                    resourceListContextMenuItemReplace.Enabled = true;
                    resourceListContextMenuItemChangeType.Enabled = true;
                    resourceListContextMenuItemChangeFormat.Enabled = true;

                    searchOptionsGroupBox.Enabled = true;
                    searchTabControl.Enabled = true;
                    foreach (Control control in searchTabPageBinary.Controls)
                    {
                        control.Enabled = true;
                    }
                    searchTabPageNumberInput.Enabled = true;
                    ChangeSearchTabPageNumberButtons(0);
                    foreach (Control control in searchTabPageString.Controls)
                    {
                        control.Enabled = true;
                    }
                    searchTabPageNumberInput.TextChanged += searchTabPageNumberInput_TextChanged;

                    searchDataOnlyCheckBox.Enabled = true;
                    searchButton.Enabled = true;

                    DisplayInfoUI();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
        }

        private void exportSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                if (resourceList.SelectedRows.Count == 1)
                {
                    int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                    // Resource res = currentFile.Resources[resourceList.SelectedRows[0].Index];
                    Utils.SaveDataToFile(currentFile.GetRawData(selectedIndex), Utils.GetFileTypeFilter(currentFile.GetTypes(selectedIndex)), pathBox.Text, "_resource" + selectedIndex.ToString());
                }
                else
                {
                    MessageBox.Show("Number of selected items is incorrect!", "Error");
                }
            }
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void exportAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                string folderPath = Utils.OpenFolderPath();
                string fileName = Path.GetFileNameWithoutExtension(pathBox.Text);
                if (folderPath.Length > 0)
                {
                    for (int i = 0; i < currentFile.ResourceCount; i++)
                    {
                        using (FileStream fs = new FileStream(Path.Combine(folderPath, fileName + "_resource" + i.ToString() + Utils.GetTypeExt(currentFile.GetTypes(i))), FileMode.Create, FileAccess.Write))
                        {
                            fs.Write(currentFile.GetRawData(i));
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Path!", "Error");
                }
            }
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void exportToCsvToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.InitialDirectory = Path.GetDirectoryName(pathBox.Text);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(pathBox.Text) + "_resourcelist";
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                    {
                        sw.WriteLine(resourceList.Columns[0].HeaderText + "," + resourceList.Columns[1].HeaderText + "," + resourceList.Columns[2].HeaderText + "," + resourceList.Columns[3].HeaderText + "," + resourceList.Columns[4].HeaderText + "," + resourceList.Columns[5].HeaderText + "," + resourceList.Columns[6].HeaderText);
                        for (int i = 0; i < resourceList.Rows.Count; i++)
                        {
                            DataGridViewCellCollection rowCells = resourceList.Rows[i].Cells;
                            sw.WriteLine(rowCells[0].Value.ToString() + "," + rowCells[1].Value + "," + rowCells[2].Value + "," + rowCells[3].Value + "," + rowCells[4].Value + "," + rowCells[5].Value + "," + rowCells[6].Value.ToString());
                        }
                    }
                }
            }
        }

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.InitialDirectory = Path.GetDirectoryName(pathBox.Text);
                    saveDialog.Filter = "BIG files (*.big)|*.big|All files (*.*)|*.*";
                    saveDialog.FilterIndex = 1;
                    saveDialog.RestoreDirectory = true;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                        {
                            currentFile.ConstructFileAndWrite(fs);
                            // fs.Write(currentFile.ConstructFile());
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No file open!", "Error");
            }
        }

        private void additionalInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile != null && currentFile.IsEnhanced)
            {
                if (!Utils.IsIdAlreadyOpen(Utils.enhancedInfoViewerId, this))
                {
                    try
                    {
                        new EnhancedInfoViewer(currentFile, pathBox.Text).Show(this);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }
            }
            else
            {
                MessageBox.Show("No file open, or current file is not self-consistent!", "Error");
            }
        }

        private void addResourceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile != null && currentFile.IsEnhanced)
            {
                if (!Utils.IsIdAlreadyOpen(Utils.addResourceToNamedSectionDialogId, this))
                {
                    try
                    {
                        using (AddResourceToNamedSectionDialog addDialog = new AddResourceToNamedSectionDialog(currentFile))
                        {
                            if (addDialog.ShowDialog(this) == DialogResult.OK)
                            {
                                DisplayInfoUI();
                                int addPosition = addDialog.AddPosition;
                                bool isInsertion = addDialog.IsInsertion;
                                if (isInsertion)
                                {
                                    foreach (Form childForm in this.OwnedForms.Where(f => f is IUpdatableForm))
                                    {
                                        int oldId = (int)childForm.Tag;
                                        if (oldId >= addPosition)
                                        {
                                            childForm.Tag = oldId + 1;
                                            ((IUpdatableForm)childForm).SetTitle(pathBox.Text);
                                            ((IUpdatableForm)childForm).DisplayInfoUI();
                                        }
                                        else if (oldId == 0)
                                        {
                                            ((IUpdatableForm)childForm).SetTitle(pathBox.Text);
                                            ((IUpdatableForm)childForm).DisplayInfoUI();
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (Form childForm in this.OwnedForms.Where(f => f is ObjectScriptCountsViewer))
                                    {
                                        ((ObjectScriptCountsViewer)childForm).DisplayInfoUI();
                                    }
                                }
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
                MessageBox.Show("No file open, or current file is not self-consistent!", "Error");
            }
        }

        private void editSpriteGluParamsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile != null && currentFile.IsEnhanced)
            {
                if (!Utils.IsIdAlreadyOpen(Utils.spriteGluParamsEditorId, this))
                {
                    try
                    {
                        using (SpriteGluParamsEditor dictParamsEditor = new SpriteGluParamsEditor(currentFile))
                        {
                            if (dictParamsEditor.ShowDialog(this) == DialogResult.OK)
                            {
                                foreach (Form childForm in this.OwnedForms.Where(f => f is DictViewer))
                                {
                                    ((DictViewer)childForm).DisplayInfoUI();
                                }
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
                MessageBox.Show("No file open, or current file is not self-consistent!", "Error");
            }
        }
    }
}