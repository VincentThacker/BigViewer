using BigViewer.Core;

namespace BigViewer.UI
{
    public partial class AddResourceToNamedSectionDialog : Form
    {
        private ResourceFile parentResourceFile;
        private string resourcePath = "";
        private int sectionStartingRealId = -1;
        public int AddPosition { get; private set; } = -1;
        public bool IsInsertion { get; private set; } = false;

        public AddResourceToNamedSectionDialog(ResourceFile? _parentResourceFile)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                //parentResourceFilePath = _parentResourceFilePath;
                this.Tag = Utils.addResourceToNamedSectionDialogId;

                typeSelect.Items.AddRange(new object[] { "data", "string", "png", "wav" });
                typeSelect.SelectedIndex = 0;
                formatSelect.Items.AddRange(new object[] { "none", "zlib" });
                formatSelect.SelectedIndex = 0;
                sectionNumberSelect.Items.AddRange(Enumerable.Range(1, parentResourceFile.GetObjectScriptCountsItemCount() + 4).Cast<object>().ToArray());
                sectionNumberSelect.SelectedIndex = 0;
            }
            else
            {
                throw new ArgumentException("Parent resource cannot be null or not in enhanced mode!");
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
                parentResourceFile.AddResourceToNamedSection(sectionNumberSelect.SelectedIndex, positionInSectionSelect.SelectedIndex, newType, newFormat, File.ReadAllBytes(resourcePath));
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

        private void sectionNumberSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            (sectionStartingRealId, _, int resCount) = parentResourceFile.GetSectionInfo(sectionNumberSelect.SelectedIndex);
            IsInsertion = resCount > 0;
            positionInSectionSelect.Items.Clear();
            positionInSectionSelect.Items.AddRange(Enumerable.Range(0, resCount + 1).Cast<object>().ToArray());
            positionInSectionSelect.SelectedIndex = positionInSectionSelect.Items.Count - 1;
        }

        private void positionInSectionSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            AddPosition = sectionStartingRealId + positionInSectionSelect.SelectedIndex;
            addResourcePositionLabel.Text = AddPosition.ToString();
        }
    }
}