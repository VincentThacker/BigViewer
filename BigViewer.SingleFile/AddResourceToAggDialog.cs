using BigViewer.Core;

namespace BigViewer.SingleFile
{
    public partial class AddResourceToAggDialog : Form
    {
        private ResourceFile parentResourceFile;
        private string resourcePath = "";
        public int AddPosition { get; private set; } = -1;

        public AddResourceToAggDialog(ResourceFile? _parentResourceFile)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                //parentResourceFilePath = _parentResourceFilePath;
                this.Tag = Utils.addResourceToAggDialogId;

                // typeSelect.Items.AddRange(new object[] { "data", "string", "png", "wav" });
                typeSelect.SelectedIndex = 0;
                // formatSelect.Items.AddRange(new object[] { "none", "zlib" });
                formatSelect.SelectedIndex = 0;
                positionSelect.Items.AddRange(Enumerable.Range(0, parentResourceFile.GetAggResourceCount() + 1).Cast<object>().ToArray());
                positionSelect.SelectedIndex = positionSelect.Items.Count - 1;
                virtualIdNumericUpDown.Enabled = !parentResourceFile.GetAggFlag(1);
            }
            else
            {
                throw new ArgumentException("Resource file cannot be null or not self-consistent!");
            }
        }

        private void openFileButton_Click(object sender, EventArgs e)
        {
            resourcePath = Utils.OpenFilePath("All files (*.*)|*.*");
            pathBox.Text = resourcePath;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            try
            {
                /*
                uint newType = typeSelect.SelectedIndex switch
                {
                    0 => Constants.resourceTypeData,
                    1 => Constants.resourceTypeString,
                    2 => Constants.resourceTypePng,
                    3 => Constants.resourceTypeWav,
                    _ => throw new ArgumentException("How did we even get here?"),
                };
                uint newFormat = formatSelect.SelectedIndex switch
                {
                    0 => 1u,
                    1 => 2u,
                    _ => throw new ArgumentException("How did we even get here?"),
                };
                */
                parentResourceFile.AddStringToAgg(positionSelect.SelectedIndex, Convert.ToInt32(virtualIdNumericUpDown.Value), File.ReadAllBytes(resourcePath));
                this.DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                this.DialogResult = DialogResult.None;
                MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void positionSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            AddPosition = positionSelect.SelectedIndex;
        }
    }
}