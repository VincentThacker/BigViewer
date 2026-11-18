using BigViewer.Core;

namespace BigViewer.UI
{
    public sealed class DictViewer : FixedSizeViewer
    {
        private DataGridViewTextBoxColumn keyColumn;
        private DataGridViewTextBoxColumn valueColumn;
        private DataGridViewTextBoxColumn resIdColumn;
        private DataGridViewTextBoxColumn nameColumn;
        public DictViewer(ResourceFile _parentResourceFile, string _parentResourceFilePath, int resId) : base(_parentResourceFile, _parentResourceFilePath, resId)
        {
            keyColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Key",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "Key",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            valueColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Value",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "Value",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            resIdColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Resource",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "Resource",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            nameColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Name",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "Name",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { keyColumn, valueColumn, resIdColumn, nameColumn });
            dataGridView.SortCompare += dataGridView_SortCompare;
            SetTitle(parentResourceFilePath);
            DisplayInfoUI();
        }

        public override void SetTitle(string suffix)
        {
            this.Text = "[View] " + (this.Tag?.ToString() ?? "") + " (Dict) in " + suffix;
        }

        public override void DisplayInfoUI()
        {
            dataGridView.Rows.Clear();
            int[] virtualIds = parentResourceFile.GetAllVirtualIds();
            for (int i = 0; i < parentResourceFile.GetDictItemCount(); i++)
            {
                KeyValuePair<uint, int> pair = parentResourceFile.GetPairByIndex(i);
                string resText = "";
                if (pair.Key == Constants.dictKeySpriteGluSpriteMapCount || pair.Key == Constants.dictKeySpriteGluArchetypeCount || pair.Key == Constants.dictKeySpriteGluSpriteCount || pair.Key == Constants.dictKeySpriteGluPackCount || pair.Value == 0x05000000)
                {
                    resText = "-";
                }
                else
                {
                    int pos = virtualIds.IndexOf(Common.GetSmallestFifteenBits(pair.Value));
                    resText = pos < parentResourceFile.ResourceCount ? "Res " + pos.ToString() : "Agg " + (pos - parentResourceFile.ResourceCount).ToString();
                }
                dataGridView.Rows.Add(i, pair.Key.ToString("X8"), pair.Value.ToString("X8"), resText, Common.GetDictKeyName(pair.Key));
            }
            dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dataGridView.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
        }

        private void dataGridView_SortCompare(object? sender, DataGridViewSortCompareEventArgs e)
        {
            if (e.Column == resIdColumn)
            {
                if ((string)e.CellValue1 == "-" && (string)e.CellValue2 == "-")
                {
                    e.SortResult = ((int)dataGridView.Rows[e.RowIndex1].Cells[0].Value).CompareTo((int)dataGridView.Rows[e.RowIndex2].Cells[0].Value);
                }
                else if ((string)e.CellValue1 != "-" && (string)e.CellValue2 != "-")
                {
                    e.SortResult = -string.Compare(((string)e.CellValue1)[0..3], ((string)e.CellValue2)[0..3]);
                    if (e.SortResult == 0)
                    {
                        e.SortResult = int.Parse(((string)e.CellValue1)[4..]).CompareTo(int.Parse(((string)e.CellValue2)[4..]));
                    }
                }
                else if ((string)e.CellValue1 != "-" && (string)e.CellValue2 == "-")
                {
                    e.SortResult = -1;
                }
                else if ((string)e.CellValue1 == "-" && (string)e.CellValue2 != "-")
                {
                    e.SortResult = 1;
                }
                e.Handled = true;
            }
        }

        protected override void exportButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(parentResourceFilePath) + "_dict";
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine(dataGridView.Columns[0].HeaderText + "," + dataGridView.Columns[1].HeaderText + "," + dataGridView.Columns[2].HeaderText + "," + dataGridView.Columns[3].HeaderText + "," + dataGridView.Columns[4].HeaderText);
                            for (int i = 0; i < dataGridView.Rows.Count; i++)
                            {
                                DataGridViewCellCollection rowCells = dataGridView.Rows[i].Cells;
                                sw.WriteLine(rowCells[0].Value.ToString() + "," + rowCells[1].Value + "," + rowCells[2].Value + "," + rowCells[3].Value + "," + rowCells[4].Value);
                            }
                        }
                    }
                }
            }
        }
    }
}