using System.Text.Json;

using BigViewer.Parser;

namespace BigViewer.MultiFile
{
    public partial class ParserView : Form
    {
        private string parentResourceFilePath;
        public Node DisplayedNode { get; private set; }
        private int nodeCount = 0;

        public ParserView(Node nodeToDisplay, string _parentResourceFilePath, (string, int) resId)
        {
            InitializeComponent();
            Cursor.Current = Cursors.WaitCursor;
            string titleName = resId.Item2 == Utils.spriteGluInfoViewerId ? "SpriteGlu Info of " + resId.Item1 : resId.ToString();
            this.Tag = resId;
            parentResourceFilePath = _parentResourceFilePath;
            this.Text = "[Parse] " + titleName + " in " + parentResourceFilePath;
            treeView.BeginUpdate();
            treeView.Nodes.Clear();
            TreeNode tNode = treeView.Nodes.Add(titleName);
            Utils.CreateNode(nodeToDisplay, tNode, ref nodeCount);
            //int[][,,] layers =
            //{
            //    new int[,,] { { { 1, 2 }, { 3, 4 } },
            //    { { 5, 6 }, { 7, 8 } } },
            //    new int[,,] { { { 9, 8 }, { 11, 13 } },
            //    { { 25, 26 }, { 17, 18 } } },
            //};
            //Utils.DisplayArray(layers, tNode, ref nodeCount);
            treeView.EndUpdate();
            treeView.BeforeExpand += treeView_BeforeExpand;
            DisplayedNode = nodeToDisplay;
            Cursor.Current = Cursors.Default;
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(parentResourceFilePath) + "_parsed";
                saveDialog.Filter = "JSON files (*.json)|*.json";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8))
                    {
                        sw.Write(DisplayedNode.ToString());
                    }
                }
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void treeView_BeforeExpand(object? sender, TreeViewCancelEventArgs e)
        {
            if (e.Node?.Tag != null)
            {
                treeView.BeginUpdate();
                Utils.PopulateNode(e.Node, ref nodeCount);
                if (nodeCount > Utils.parserNodeLimit)
                {
                    Utils.DepopulateAllExcept(e.Node, ref nodeCount);
                }
                treeView.EndUpdate();
            }
        }
    }
}