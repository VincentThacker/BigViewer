using System.Text;

using BigViewer.Core;

namespace BigViewer.UI
{
    public partial class AggEditor : Form, IUpdatableForm
    {
        private ResourceFile parentResourceFile;
        private string parentResourceFilePath;

        public AggEditor(ResourceFile? _parentResourceFile, string _parentResourceFilePath, bool edit, int resId)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                parentResourceFilePath = _parentResourceFilePath;
                this.Tag = resId;

                fileOptionsGroupBox.Enabled = true;
                viewButton.Enabled = true;
                exportSelectedButton.Enabled = true;
                exportAllButton.Enabled = true;
                exportToCsvButton.Enabled = true;

                resourceListContextMenu.Enabled = true;
                resourceListContextMenuItemView.Enabled = true;
                resourceListContextMenuItemExportSelected.Enabled = true;

                if (edit)
                {
                    editButton.Enabled = true;
                    replaceButton.Enabled = true;
                    changeTypeButton.Enabled = parentResourceFile.GetAggFlag(3);
                    changeFormatButton.Enabled = true;
                    addResourceToAggButton.Enabled = true;

                    resourceListContextMenuItemEdit.Enabled = true;
                    resourceListContextMenuItemReplace.Enabled = true;
                    resourceListContextMenuItemChangeType.Enabled = true;
                    resourceListContextMenuItemChangeFormat.Enabled = true;
                }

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

                SetTitle(parentResourceFilePath);
                DisplayInfoUI();
            }
            else
            {
                throw new ArgumentException("Parent resource cannot be null or not in enhanced mode!");
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            if (this.Owner == null || this.Owner.GetType() != typeof(MainWindow))
            {
                Close();
                throw new InvalidOperationException("Owner must be MainWindow!");
            }
            base.OnLoad(e);
        }

        private void viewButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                {
                    Utils.View(parentResourceFile.GetRawDataInAgg(selectedIndex), parentResourceFile.GetTypesInAgg(selectedIndex), this.Text, selectedIndex, this);
                }
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                if (!Utils.IsIdAlreadyOpen(selectedIndex, this))
                {
                    Utils.EditInHexEditor(parentResourceFile.GetRawDataInAgg(selectedIndex), (int resIdToUpdate, byte[] newRawData) => { parentResourceFile.ReplaceResourceRawInAgg(resIdToUpdate, newRawData); DisplayInfoUI(); ((MainWindow)this.Owner).DisplayInfoUI(); }, this.Text, selectedIndex, this);
                }
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }

        private void replaceButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                string selectedPath = Utils.OpenFilePath(Utils.GetFileTypeFilter(parentResourceFile.GetTypesInAgg(selectedIndex)));
                if (selectedPath.Length > 0)
                {
                    try
                    {
                        parentResourceFile.ReplaceResourceRawInAgg(selectedIndex, File.ReadAllBytes(selectedPath));
                        DisplayInfoUI();
                        ((MainWindow)this.Owner).DisplayInfoUI();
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

        private void changeTypeButton_Click(object sender, EventArgs e)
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
                        parentResourceFile.ChangeResourceTypeInAgg(selectedIndex, newType);
                        resourceList.SelectedRows[0].Cells[1].Value = parentResourceFile.GetTypeNameInAgg(selectedIndex);
                        ((MainWindow)this.Owner).DisplayInfoUI();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                    }
                }
            }
        }

        private void changeFormatButton_Click(object sender, EventArgs e)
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
                        parentResourceFile.ChangeResourceFormatInAgg(selectedIndex, newFormat);
                        DisplayInfoUI();
                        ((MainWindow)this.Owner).DisplayInfoUI();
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

        private void exportSelectedButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                int selectedIndex = (int)resourceList.SelectedRows[0].Cells[0].Value;
                // Resource res = currentFile.Resources[resourceList.SelectedRows[0].Index];
                Utils.SaveDataToFile(parentResourceFile.GetRawDataInAgg(selectedIndex), Utils.GetFileTypeFilter(parentResourceFile.GetTypesInAgg(selectedIndex)), parentResourceFilePath, "_aggresource" + selectedIndex.ToString());
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }

        private void exportAllButton_Click(object sender, EventArgs e)
        {
            string folderPath = Utils.OpenFolderPath();
            string fileName = Path.GetFileNameWithoutExtension(parentResourceFilePath);
            if (folderPath.Length > 0)
            {
                for (int i = 0; i < parentResourceFile.GetAggResourceCount(); i++)
                {
                    using (FileStream fs = new FileStream(Path.Combine(folderPath, fileName + "_aggresource" + i.ToString() + Utils.GetTypeExt(parentResourceFile.GetTypesInAgg(i))), FileMode.Create, FileAccess.Write))
                    {
                        fs.Write(parentResourceFile.GetRawDataInAgg(i));
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid Path!", "Error");
            }
        }

        private void exportToCsvButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(parentResourceFilePath) + "_aggresourcelist";
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                    {
                        if (resourceList.Columns.Contains(typeColumn))
                        {
                            sw.WriteLine(resourceList.Columns[0].HeaderText + "," + resourceList.Columns[1].HeaderText + "," + resourceList.Columns[2].HeaderText + "," + resourceList.Columns[3].HeaderText + "," + resourceList.Columns[4].HeaderText + "," + resourceList.Columns[5].HeaderText + "," + resourceList.Columns[6].HeaderText);
                            for (int i = 0; i < resourceList.Rows.Count; i++)
                            {
                                DataGridViewCellCollection rowCells = resourceList.Rows[i].Cells;
                                sw.WriteLine(rowCells[0].Value.ToString() + "," + rowCells[1].Value + "," + rowCells[2].Value + "," + rowCells[3].Value + "," + rowCells[4].Value + "," + rowCells[5].Value + "," + rowCells[6].Value.ToString());
                            }
                        }
                        else
                        {
                            sw.WriteLine(resourceList.Columns[0].HeaderText + "," + resourceList.Columns[1].HeaderText + "," + resourceList.Columns[2].HeaderText + "," + resourceList.Columns[3].HeaderText + "," + resourceList.Columns[4].HeaderText + "," + resourceList.Columns[5].HeaderText);
                            for (int i = 0; i < resourceList.Rows.Count; i++)
                            {
                                DataGridViewCellCollection rowCells = resourceList.Rows[i].Cells;
                                sw.WriteLine(rowCells[0].Value.ToString() + "," + rowCells[1].Value + "," + rowCells[2].Value + "," + rowCells[3].Value + "," + rowCells[4].Value + "," + rowCells[5].Value.ToString());
                            }
                        }
                        
                    }
                }
            }
        }

        private void addResourceToAggButton_Click(object sender, EventArgs e)
        {
            if (!Utils.IsIdAlreadyOpen(Utils.addResourceToAggDialogId, this))
            {
                try
                {
                    using (AddResourceToAggDialog addDialog = new AddResourceToAggDialog(parentResourceFile))
                    {
                        if (addDialog.ShowDialog(this) == DialogResult.OK)
                        {
                            DisplayInfoUI();
                            int addPosition = addDialog.AddPosition;
                            foreach (Form childForm in this.OwnedForms.Where(f => f is IUpdatableForm))
                            {
                                int oldId = (int)childForm.Tag;
                                if (oldId >= addPosition)
                                {
                                    childForm.Tag = oldId + 1;
                                    ((IUpdatableForm)childForm).SetTitle(this.Text);
                                    ((IUpdatableForm)childForm).DisplayInfoUI();
                                }
                            }
                            ((MainWindow)this.Owner).DisplayInfoUI();
                            ((MainWindow)this.Owner).DisplayInfoUIFixedSizeViewers();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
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
            if (pattern.Length > 0)
            {
                resultsBox.Items.Clear();
                for (int i = 0; i < parentResourceFile.GetAggResourceCount(); i++)
                {
                    if (!searchDataOnlyCheckBox.Checked || parentResourceFile.GetTypesInAgg(i) == Constants.resourceTypeData)
                    {
                        int[] resu = Common.FindSequence(parentResourceFile.GetRawDataInAgg(i), pattern);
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
            this.Text = (editButton.Enabled ? "[Edit] " : "[View] ") + (this.Tag?.ToString() ?? "") + " (Agg) in " + suffix;
        }

        public void DisplayInfoUI()
        {
            if (parentResourceFile != null && parentResourceFile.IsEnhanced)
            {
                int prevSelect = (resourceList.SelectedRows.Count == 1) ? resourceList.SelectedRows[0].Index : -1;
                infoBox.Items.Clear();
                resultsBox.Items.Clear();
                resourceList.Rows.Clear();
                // Display file info
                infoBox.Items.Add("Resource count: " + parentResourceFile.GetAggResourceCount().ToString());
                infoBox.Items.Add("Flags: " + parentResourceFile.GetAggFlag(1).ToString() + " " + parentResourceFile.GetAggFlag(2).ToString() + " " + parentResourceFile.GetAggFlag(3).ToString());
                // infoBox.Items.Add("TOC start: " + "0x" + currentFile.TableStart.ToString("X"));
                // infoBox.Items.Add("Content start: " + "0x" + currentFile.ContentStart.ToString("X"));

                // Populate DataGridView using resource list
                if (parentResourceFile.GetAggFlag(3))
                {
                    if (!resourceList.Columns.Contains(typeColumn))
                    {
                        resourceList.Columns.Insert(1, typeColumn);
                    }
                    int[] virtualIds = parentResourceFile.GetAggVirtualIds();
                    for (int i = 0; i < parentResourceFile.GetAggResourceCount(); i++)
                    {
                        resourceList.Rows.Add(i, parentResourceFile.GetTypeNameInAgg(i), "0x" + parentResourceFile.GetOffsetInAgg(i).ToString("X"), "0x" + parentResourceFile.GetSizeInAgg(i).ToString("X"), "0x" + parentResourceFile.GetRawSizeInAgg(i).ToString("X"), parentResourceFile.GetFormatNameInAgg(i), virtualIds[i]);
                    }
                }
                else
                {
                    if (resourceList.Columns.Contains(typeColumn))
                    {
                        resourceList.Columns.Remove(typeColumn);
                    }
                    int[] virtualIds = parentResourceFile.GetAggVirtualIds();
                    for (int i = 0; i < parentResourceFile.GetAggResourceCount(); i++)
                    {
                        resourceList.Rows.Add(i, "0x" + parentResourceFile.GetOffsetInAgg(i).ToString("X"), "0x" + parentResourceFile.GetSizeInAgg(i).ToString("X"), "0x" + parentResourceFile.GetRawSizeInAgg(i).ToString("X"), parentResourceFile.GetFormatNameInAgg(i), virtualIds[i]);
                    }
                }
                resourceList.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                resourceList.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
                // Return to previously selected row
                if (prevSelect >= 0)
                {
                    resourceList.Rows[prevSelect].Selected = true;
                    resourceList.CurrentCell = resourceList.Rows[prevSelect].Cells[0];
                }
            }
        }
    }
}