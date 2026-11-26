using BigViewer.Core;

namespace BigViewer.SingleFile
{
    public partial class AddRemoveResourceNamedSectionDialog : Form
    {
        private ResourceFile parentResourceFile;
        private string resourcePath = "";
        private int sectionStartingRealId = -1;
        public int Position { get; private set; } = -1;
        public bool ResourceCountChanged { get; private set; } = false;
        public bool IsAddition { get; private set; }

        public AddRemoveResourceNamedSectionDialog(ResourceFile? _parentResourceFile, bool isAdd)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                this.Tag = Utils.addRemoveResourceDialogId;
                if (isAdd)
                {
                    this.Text = "Add Resource";
                    typeSelect.Items.AddRange(["data", "string", "png", "wav"]);
                    typeSelect.SelectedIndex = 0;
                    typeSelect.Enabled = true;
                    formatSelect.Items.AddRange(["none", "zlib"]);
                    formatSelect.SelectedIndex = 0;
                    formatSelect.Enabled = true;
                    openFileButton.Enabled = true;
                    resourcePositionTextLabel.Text = "Resource will be added at:";
                }
                else
                {
                    this.Text = "Remove Resource";
                }
                IsAddition = isAdd;
                sectionNumberSelect.Items.AddRange(Enumerable.Range(1, parentResourceFile.GetObjectScriptCountsItemCount() + 4).Cast<object>().ToArray());
                sectionNumberSelect.SelectedIndex = 0;                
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
            if (IsAddition)
            {
                try
                {
                    uint newType = typeSelect.SelectedIndex switch
                    {
                        0 => Constants.resourceTypeData,
                        1 => Constants.resourceTypeString,
                        2 => Constants.resourceTypePng,
                        3 => Constants.resourceTypeWav,
                        _ => throw new ArgumentException("Unreachable exception since it is not possible for typeSelect to be out of bounds"),
                    };
                    uint newFormat = formatSelect.SelectedIndex switch
                    {
                        0 => 1u,
                        1 => 2u,
                        _ => throw new ArgumentException("Unreachable exception since it is not possible for formatSelect to be out of bounds"),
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
            else
            {
                try
                {
                    parentResourceFile.RemoveResourceFromNamedSection(sectionNumberSelect.SelectedIndex, positionInSectionSelect.SelectedIndex);
                    this.DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    this.DialogResult = DialogResult.None;
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void sectionNumberSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            (sectionStartingRealId, _, int resCount) = parentResourceFile.GetSectionInfo(sectionNumberSelect.SelectedIndex);
            positionInSectionSelect.Items.Clear();
            if (IsAddition)
            {
                ResourceCountChanged = resCount > 0;
                positionInSectionSelect.Items.AddRange(Enumerable.Range(0, resCount + 1).Cast<object>().ToArray());
                positionInSectionSelect.SelectedIndex = positionInSectionSelect.Items.Count - 1;
            }
            else
            {
                ResourceCountChanged = resCount > 1;
                if (resCount > 0)
                {
                    positionInSectionSelect.Items.AddRange(Enumerable.Range(0, resCount).Cast<object>().ToArray());
                    resourcePositionTextLabel.Text = "Resource that will be removed:";
                    positionInSectionSelect.SelectedIndex = positionInSectionSelect.Items.Count - 1;
                    positionInSectionSelect.Enabled = true;
                    okButton.Enabled = true;
                }
                else
                {
                    resourcePositionTextLabel.Text = "Section is already empty";
                    resourcePositionLabel.Text = "";
                    positionInSectionSelect.Enabled = false;
                    okButton.Enabled = false;
                }
            }
        }

        private void positionInSectionSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            Position = sectionStartingRealId + positionInSectionSelect.SelectedIndex;
            resourcePositionLabel.Text = Position.ToString();
        }
    }
}