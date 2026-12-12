using BigViewer.Core;
using BigViewer.Utilities;

using Be.Windows.Forms;

namespace BigViewer.MultiFile
{
    internal partial class HexEditor : Form //, IUpdatableForm
    {
        private Action<int, byte[]>? saveAction;
        private DynamicByteProvider byteProvider;
        private int[] searchResults = [];

        // Editing resource raw form in ResourceFile
        public HexEditor(ReadOnlySpan<byte> displayData, Action<int, byte[]> _saveAction, string titleSuffix, (string, int) resId)
        {
            InitializeComponent();
            saveAction = _saveAction;
            this.Tag = resId;
            this.Width += SystemInformation.VerticalScrollBarWidth;
            saveButton.Enabled = true;
            cancelButton.Enabled = true;
            SetTitle(titleSuffix);
            byteProvider = new DynamicByteProvider(displayData);
            hexBox.ByteProvider = byteProvider;
            hexBox.ReadOnly = false;
        }

        // View only
        public HexEditor(ReadOnlySpan<byte> displayData, string titleSuffix, (string, int) resId)
        {
            InitializeComponent();
            saveAction = null;
            this.Tag = resId;
            this.Width += SystemInformation.VerticalScrollBarWidth;
            saveButton.Enabled = false;
            cancelButton.Enabled = false;
            SetTitle(titleSuffix);
            byteProvider = new DynamicByteProvider(displayData);
            hexBox.ByteProvider = byteProvider;
            hexBox.ReadOnly = true;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (saveAction != null)
            {
                try
                {
                    saveAction((((string, int))this.Tag).Item2, byteProvider.Bytes.ToArray());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            // Enter sequence of bytes to search (separated by -)
            byte[] pattern = Utils.ConvertByteString(searchBox.Text);
            if (pattern.Length > 0)
            {
                searchResults = General.FindSequence(byteProvider.Bytes, pattern);
                resultsBox.Items.Clear();
                hexBox.HighlightedRegions.RemoveAll((x) => { return x.Color == Color.LightGreen; });
                foreach (int i in searchResults)
                {
                    resultsBox.Items.Add("0x" + i.ToString("X"));
                    hexBox.HighlightedRegions.Add(new HexBox.HighlightedRegion(i, pattern.Length, Color.LightGreen));
                }
                hexBox.Refresh();
            }
            else
            {
                MessageBox.Show("Invalid input!", "Error");
            }
        }

        public void SetTitle(string suffix)
        {
            this.Text = (saveButton.Enabled ? "[Edit] " : "[View] ") + (this.Tag?.ToString() ?? "") + " in " + suffix;
        }

        public void DisplayInfoUI()
        {
            return;
        }

        private void resultsBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (resultsBox.SelectedIndex != -1)
            {
                hexBox.ScrollByteIntoView(searchResults[resultsBox.SelectedIndex]);
            }
        }
    }
}