using BigViewer.Core;
using BigViewer.Parser;

namespace BigViewer.MultiFile
{
    public partial class MainWindow : Form
    {
        internal ResourcePack? currentPack;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void openFileButton_Click(object sender, EventArgs e)
        {
            Reset();
            string selectedPath = Utils.OpenFilePath("DAT files (*.dat)|*.dat|All files (*.*)|*.*");
            if (selectedPath.Length > 0)
            {
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    currentPack = new ResourcePack(selectedPath);
                    pathBox.Text = selectedPath;
                    DisplayInfoUI();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
                Cursor.Current = Cursors.Default;
            }
        }

        public void DisplayInfoUI()
        {
            if (currentPack != null)
            {
                foreach (uint key in currentPack.GetPackKeys())
                {
                    TabPage resourcePage = new TabPage
                    {
                        Location = new Point(4, 34),
                        Padding = new Padding(3),
                        Size = new Size(1058, 864),
                        Text = currentPack.GetPackNameByKey(key),
                        UseVisualStyleBackColor = true
                    };
                    resourcePage.Controls.Add(new ResourceFileUI(currentPack.GetResourceFileByKey(key), currentPack.GetPackNameByKey(key), this) { Location = new Point(0, 0) });
                    resourceFileTabs.Controls.Add(resourcePage);
                }
            }
        }

        private void Reset()
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                if (Application.OpenForms[i] != this)
                {
                    Application.OpenForms[i].Close();
                }
            }
            currentPack = null;
            pathBox.Clear();
            resourceFileTabs.Controls.Clear();
            GC.Collect();
        }

        internal void ExpandNode(Node node)
        {
            if (currentPack != null)
            {
                node.Expand(currentPack);
            }
        }
    }
}