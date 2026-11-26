using BigViewer.Core;

namespace BigViewer.SingleFile
{
    public partial class AddRemoveResourceOutsideNamedSectionDialog : Form
    {
        private ResourceFile parentResourceFile;
        private string resourcePath = "";
        public int Position { get; private set; } = -1;
        public bool IsAddition { get; private set; }

        public AddRemoveResourceOutsideNamedSectionDialog(ResourceFile? _parentResourceFile, bool isAdd)
        {
            if (_parentResourceFile != null)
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
                    positionSelect.Items.AddRange(Enumerable.Range(0, parentResourceFile.ResourceCount + 1).Cast<object>().ToArray());
                    positionSelect.SelectedIndexChanged += positionSelect_SelectedIndexChanged;
                }
                else
                {
                    this.Text = "Remove Resource";
                    positionSelect.Items.AddRange(Enumerable.Range(0, parentResourceFile.ResourceCount).Cast<object>().ToArray());
                }
                IsAddition = isAdd;
                positionSelect.SelectedIndex = 0;                
            }
            else
            {
                throw new ArgumentException("Resource file cannot be null!");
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
                    parentResourceFile.AddResourceOutsideNamedSection(positionSelect.SelectedIndex, newType, newFormat, File.ReadAllBytes(resourcePath), precedingRleRadioButton.Checked);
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
                    parentResourceFile.RemoveResourceOutsideNamedSection(positionSelect.SelectedIndex);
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

        private void positionSelect_SelectedIndexChanged(object? sender, EventArgs e)
        {
            Position = positionSelect.SelectedIndex;
            if (Position == 0)
            {
                precedingRleRadioButton.Enabled = false;
                followingRleRadioButton.Enabled = false;
                followingRleRadioButton.Checked = true;
            }
            else if (Position == parentResourceFile.ResourceCount)
            {
                precedingRleRadioButton.Enabled = false;
                followingRleRadioButton.Enabled = false;
                precedingRleRadioButton.Checked = true;
            }
            else
            {
                for (int i = 0; i < parentResourceFile.RleCount; i++)
                {
                    if (Position == parentResourceFile.GetRleEntryStartingId(i))
                    {
                        precedingRleRadioButton.Enabled = true;
                        followingRleRadioButton.Enabled = true;
                        // precedingRleRadioButton.Checked = false;
                        followingRleRadioButton.Checked = true;
                        return;
                    }
                    precedingRleRadioButton.Enabled = false;
                    followingRleRadioButton.Enabled = false;
                    precedingRleRadioButton.Checked = false;
                    followingRleRadioButton.Checked = false;
                }
            }
        }
    }
}