using BigViewer.Core;

namespace BigViewer.MultiFile
{
    public partial class ResourceFileUI : UserControl
    {
        private MainWindow parentMainWindow;
        public uint PackKey { get; private set; } = 0;

        public ResourceFileUI(MainWindow _parentMainWindow, uint _packKey)
        {
            parentMainWindow = _parentMainWindow;
            PackKey = _packKey;
            ResourceFile currentFile = parentMainWindow.GetResourceFileByKey(PackKey);

            InitializeComponent();

            fileOptionsGroupBox.Enabled = true;
            viewButton.Enabled = true;
            parseButton.Enabled = true;
            exportAllButton.Enabled = true;
            exportToCsvButton.Enabled = true;
            additionalInfoButton.Enabled = true;
            spriteGluInfoButton.Enabled = true;
            resourceListContextMenu.Enabled = true;
            resourceListContextMenuItemView.Enabled = true;
            resourceListContextMenuItemExportSelected.Enabled = true;
            resourceListContextMenuItemParse.Enabled = true;

            /*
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
            */

            // DisplayInfoUI
            infoBox.Items.Clear();
            resourceList.Rows.Clear();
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

        private void viewButton_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                parentMainWindow.ViewResource(PackKey, (int)resourceList.SelectedRows[0].Cells[0].Value);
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
                parentMainWindow.ParseResource(PackKey, (int)resourceList.SelectedRows[0].Cells[0].Value);
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }

        private void exportAllButton_Click(object sender, EventArgs e)
        {
            parentMainWindow.ExportAllResources(PackKey);
        }

        private void exportToCsvButton_Click(object sender, EventArgs e)
        {
            parentMainWindow.ExportResourceListToCsv(PackKey);
        }

        private void additionalInfoButton_Click(object sender, EventArgs e)
        {
            parentMainWindow.ViewAdditionalInfo(PackKey);
        }

        private void spriteGluInfoButton_Click(object sender, EventArgs e)
        {
            parentMainWindow.ViewSpriteGluInfo(PackKey);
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

        private void exportSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (resourceList.SelectedRows.Count == 1)
            {
                parentMainWindow.ExportResource(PackKey, (int)resourceList.SelectedRows[0].Cells[0].Value);
            }
            else
            {
                MessageBox.Show("Number of selected items is incorrect!", "Error");
            }
        }
    }
}