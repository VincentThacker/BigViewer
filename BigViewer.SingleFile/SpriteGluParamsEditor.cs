using BigViewer.Core;

namespace BigViewer.SingleFile
{
    public partial class SpriteGluParamsEditor : Form
    {
        private ResourceFile parentResourceFile;
        public SpriteGluParamsEditor(ResourceFile? _parentResourceFile)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                // parentResourceFilePath = _parentResourceFilePath;
                this.Tag = Utils.spriteGluParamsEditorId;
                packCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluPackCount);
                spriteCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteCount);
                spriteMapCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteMapCount);
                archetypeCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluArchetypeCount);
                packCountNumericUpDown.Enabled = true;
                spriteCountNumericUpDown.Enabled = true;
                spriteMapCountNumericUpDown.Enabled = true;
                archetypeCountNumericUpDown.Enabled = true;
            }
            else
            {
                throw new ArgumentException("Resource file cannot be null or not self-consistent!");
            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            parentResourceFile.SetDictSpriteGluParams(Convert.ToInt32(packCountNumericUpDown.Value), Convert.ToInt32(spriteCountNumericUpDown.Value), Convert.ToInt32(spriteMapCountNumericUpDown.Value), Convert.ToInt32(archetypeCountNumericUpDown.Value));
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}