using BigViewer.Core;

namespace BigViewer.UI
{
    public sealed class KeysetViewer : FixedSizeViewer
    {
        private DataGridViewTextBoxColumn rawValueColumn;
        private DataGridViewTextBoxColumn virtualIdColumn;
        private DataGridViewTextBoxColumn resIdColumn;
        public int KeysetNumber { get; private set; } = -1;
        public KeysetViewer(ResourceFile? _parentResourceFile, string _parentResourceFilePath, int resId) : base(_parentResourceFile, _parentResourceFilePath, resId)
        {
            int keysetNumber = parentResourceFile.GetKeysetResourceIds().IndexOf(resId);
            if (keysetNumber < 0)
            {
                throw new ArgumentException("Invalid keyset resource!");
            }
            else
            {
                KeysetNumber = keysetNumber;
            }
            rawValueColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Key",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "keyColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            virtualIdColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Virtual ID",
                MinimumWidth = 8,
                Name = "virtualIdColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(int),
                Width = 75
            };
            resIdColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Resource",
                MinimumWidth = 8,
                Name = "resourceColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { rawValueColumn, virtualIdColumn, resIdColumn });
            dataGridView.SortCompare += dataGridView_SortCompare;
            SetTitle(parentResourceFilePath);
            DisplayInfoUI();
        }

        public override void SetTitle(string suffix)
        {
            this.Text = "[View] " + (this.Tag?.ToString() ?? "") + " (Keyset " + KeysetNumber.ToString() + ") in " + suffix;
        }

        public override void DisplayInfoUI()
        {
            exportButton.Enabled = false;
            dataGridView.Rows.Clear();
            int[] virtualIds = parentResourceFile.GetAllVirtualIds(true);
            for (int i = 0; i < parentResourceFile.GetKeysetItemCount(KeysetNumber); i++)
            {
                uint item = parentResourceFile.GetKeysetItem(KeysetNumber, i);
                int virtualId = Common.GetSmallestFifteenBits(item);
                int pos = virtualIds.IndexOf(virtualId);
                dataGridView.Rows.Add(i, item.ToString("X8"), virtualId, pos < parentResourceFile.ResourceCount ? "Res " + pos.ToString() : "Agg " + (pos - parentResourceFile.ResourceCount).ToString());
            }
            dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dataGridView.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
            exportButton.Enabled = true;
        }

        private void dataGridView_SortCompare(object? sender, DataGridViewSortCompareEventArgs e)
        {
            if (e.Column == resIdColumn)
            {
                e.SortResult = -string.Compare(((string)e.CellValue1)[0..3], ((string)e.CellValue2)[0..3]);
                if (e.SortResult == 0)
                {
                    e.SortResult = int.Parse(((string)e.CellValue1)[4..]).CompareTo(int.Parse(((string)e.CellValue2)[4..]));
                }
                e.Handled = true;
            }
        }

        protected override void exportButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(parentResourceFilePath) + "_keyset" + KeysetNumber;
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine(dataGridView.Columns[0].HeaderText + "," + dataGridView.Columns[1].HeaderText + "," + dataGridView.Columns[2].HeaderText + "," + dataGridView.Columns[3].HeaderText);
                            for (int i = 0; i < dataGridView.Rows.Count; i++)
                            {
                                DataGridViewCellCollection rowCells = dataGridView.Rows[i].Cells;
                                sw.WriteLine(rowCells[0].Value.ToString() + "," + rowCells[1].Value + "," + rowCells[2].Value.ToString() + "," + rowCells[3].Value);
                            }
                        }
                    }
                }
            }
        }
    }
}