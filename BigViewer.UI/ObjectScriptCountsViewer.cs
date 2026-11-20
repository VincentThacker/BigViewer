using BigViewer.Core;

namespace BigViewer.UI
{
    public sealed class ObjectScriptCountsViewer : FixedSizeViewer
    {
        private DataGridViewTextBoxColumn valueColumn;
        public ObjectScriptCountsViewer(ResourceFile? _parentResourceFile, string _parentResourceFilePath, int resId) : base(_parentResourceFile, _parentResourceFilePath, resId)
        {
            valueColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Value",
                MinimumWidth = 8,
                Name = "valueColumn",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.Automatic,
                ValueType = typeof(int),
                Width = 75
            };
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { valueColumn });
            SetTitle(parentResourceFilePath);
            DisplayInfoUI();
        }

        public override void SetTitle(string suffix)
        {
            this.Text = "[View] " + (this.Tag?.ToString() ?? "") + " (Object Script Counts) in " + suffix;
        }

        public override void DisplayInfoUI()
        {
            exportButton.Enabled = false;
            dataGridView.Rows.Clear();
            for (int i = 0; i < parentResourceFile.GetObjectScriptCountsItemCount(); i++)
            {
                dataGridView.Rows.Add(i, parentResourceFile.GetObjectScriptCount(i));
            }
            dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dataGridView.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
            exportButton.Enabled = true;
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
                            sw.WriteLine(dataGridView.Columns[0].HeaderText + "," + dataGridView.Columns[1].HeaderText);
                            for (int i = 0; i < dataGridView.Rows.Count; i++)
                            {
                                DataGridViewCellCollection rowCells = dataGridView.Rows[i].Cells;
                                sw.WriteLine(rowCells[0].Value.ToString() + "," + rowCells[1].Value.ToString());
                            }
                        }
                    }
                }
            }
        }
    }
}