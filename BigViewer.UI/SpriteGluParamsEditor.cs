using BigViewer.Core;

namespace BigViewer.UI
{
    public partial class SpriteGluParamsEditor : Form
    {
        private ResourceFile parentResourceFile;
        // private string parentResourceFilePath;
        public SpriteGluParamsEditor(ResourceFile? _parentResourceFile)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                // parentResourceFilePath = _parentResourceFilePath;
                this.Tag = Utils.spriteGluParamsEditorId;

                if (parentResourceFile.GetDictContainsKey(Constants.dictKeySpriteGluPackCount))
                {
                    packCountNumericUpDown.Enabled = true;
                    packCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluPackCount);
                }
                else
                {
                    packCountNumericUpDown.Enabled = false;
                }
                if (parentResourceFile.GetDictContainsKey(Constants.dictKeySpriteGluSpriteCount))
                {
                    spriteCountNumericUpDown.Enabled = true;
                    spriteCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteCount);
                }
                else
                {
                    spriteCountNumericUpDown.Enabled = false;
                }
                if (parentResourceFile.GetDictContainsKey(Constants.dictKeySpriteGluSpriteMapCount))
                {
                    spriteMapCountNumericUpDown.Enabled = true;
                    spriteMapCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluSpriteMapCount);
                }
                else
                {
                    spriteMapCountNumericUpDown.Enabled = false;
                }
                if (parentResourceFile.GetDictContainsKey(Constants.dictKeySpriteGluArchetypeCount))
                {
                    archetypeCountNumericUpDown.Enabled = true;
                    archetypeCountNumericUpDown.Value = parentResourceFile.GetDictValueByKey(Constants.dictKeySpriteGluArchetypeCount);
                }
                else
                {
                    archetypeCountNumericUpDown.Enabled = false;
                }

                // SetTitle(parentResourceFilePath);
                // DisplayInfoUI();
            }
            else
            {
                throw new ArgumentException("Parent resource cannot be null or not in enhanced mode!");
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