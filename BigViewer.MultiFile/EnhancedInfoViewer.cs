using BigViewer.Core;

namespace BigViewer.MultiFile
{
    public sealed class EnhancedInfoViewer : FixedSizeViewer
    {
        private DataGridViewTextBoxColumn resIdColumn;
        private DataGridViewTextBoxColumn rleColumn;
        private DataGridViewTextBoxColumn sectionColumn;
        private DataGridViewTextBoxColumn positionInSectionColumn;

        public EnhancedInfoViewer(ResourceFile? _parentResourceFile, string _parentResourceFilePath, string _packName) : base(_parentResourceFile, _parentResourceFilePath, (_packName, Utils.enhancedInfoViewerId))
        {
            itemNumberColumn.HeaderText = "Virtual ID";
            itemNumberColumn.Name = "Virtual ID";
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
            rleColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "RLE Block",
                MinimumWidth = 8,
                Name = "rleBlockColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            sectionColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Section",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "sectionColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            positionInSectionColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Pos in Section",
                MaxInputLength = 10,
                MinimumWidth = 8,
                Name = "positionInSectionColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(string),
                Width = 75
            };
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { resIdColumn, rleColumn, sectionColumn, positionInSectionColumn });
            dataGridView.SortCompare += dataGridView_SortCompare;
            SetTitle((this.Tag == null ? "" : (((string, int))this.Tag).Item1) + " in " + parentResourceFilePath);
            DisplayInfoUI();
        }

        public override void SetTitle(string suffix)
        {
            this.Text = "Additional Info of " + suffix;
        }

        public override void DisplayInfoUI()
        {
            exportButton.Enabled = false;
            dataGridView.Rows.Clear();
            for (int i = 0; i < parentResourceFile.RleCount; i++)
            {
                for (int j = 0; j < parentResourceFile.GetRleEntryCount(i); j++)
                {
                    dataGridView.Rows.Add(parentResourceFile.GetRleEntryStartingVirtualId(i) + j, "Res " + (parentResourceFile.GetRleEntryStartingId(i) + j).ToString(), i.ToString(), "-", "-");
                }
            }
            int[] aggVirtualIds = parentResourceFile.GetAggVirtualIds();
            for (int i = 0; i < parentResourceFile.GetAggResourceCount(); i++)
            {
                dataGridView.Rows.Add(aggVirtualIds[i], "Agg " + i.ToString(), "-", "-", "-");
            }
            int namedSectionsRleIndex = parentResourceFile.NamedSectionsRleIndex;
            int shiftVToR = parentResourceFile.GetRleEntryStartingId(namedSectionsRleIndex) - parentResourceFile.GetRleEntryStartingVirtualId(namedSectionsRleIndex);
            int numNamedSections = parentResourceFile.GetObjectScriptCountsItemCount() + 5;
            for (int i = 0; i < numNamedSections - 1; i++)
            {
                int sectionStartRealId = Common.GetSmallestFifteenBits(parentResourceFile.GetKeysetItem(parentResourceFile.GameTocKeysetIndexInList, i)) + shiftVToR;
                int nextSectionStartRealId = Common.GetSmallestFifteenBits(parentResourceFile.GetKeysetItem(parentResourceFile.GameTocKeysetIndexInList, i + 1)) + shiftVToR;
                int posInSection = 0;
                for (int j = sectionStartRealId; j < nextSectionStartRealId; j++)
                {
                    dataGridView.Rows[j].Cells[3].Value = (i + 1).ToString();
                    dataGridView.Rows[j].Cells[4].Value = posInSection.ToString();
                    posInSection++;
                }
            }
            dataGridView.Rows[parentResourceFile.ObjectScriptCountsResId].Cells[3].Value = numNamedSections.ToString();
            dataGridView.Rows[parentResourceFile.ObjectScriptCountsResId].Cells[4].Value = "0";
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
            else if (e.Column == rleColumn || e.Column == sectionColumn || e.Column == positionInSectionColumn)
            {
                if ((string)e.CellValue1 == "-" && (string)e.CellValue2 == "-")
                {
                    e.SortResult = ((int)dataGridView.Rows[e.RowIndex1].Cells[0].Value).CompareTo((int)dataGridView.Rows[e.RowIndex2].Cells[0].Value);
                }
                else if ((string)e.CellValue1 != "-" && (string)e.CellValue2 != "-")
                {
                    e.SortResult = int.Parse((string)e.CellValue1).CompareTo(int.Parse((string)e.CellValue2));
                    if (e.SortResult == 0)
                    {
                        e.SortResult = ((int)dataGridView.Rows[e.RowIndex1].Cells[0].Value).CompareTo((int)dataGridView.Rows[e.RowIndex2].Cells[0].Value);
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
                // saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(parentResourceFilePath) + "_" + (((string, int))this.Tag).Item1 + "_additionalinfo";
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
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