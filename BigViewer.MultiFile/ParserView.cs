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
            treeView.EndUpdate();
            treeView.BeforeExpand += treeView_BeforeExpand;
            treeView.NodeMouseClick += treeView_NodeMouseClick;
            DisplayedNode = nodeToDisplay;
            Cursor.Current = Cursors.Default;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (this.Owner == null || this.Owner.GetType() != typeof(MainWindow))
            {
                Close();
                throw new InvalidOperationException("Owner must be MainWindow!");
            }
            base.OnLoad(e);
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                (string, int) _resId = ((string, int))this.Tag;
                // saveDialog.InitialDirectory = Path.GetDirectoryName(parentResourceFilePath);
                saveDialog.FileName = Path.GetFileNameWithoutExtension(parentResourceFilePath) + "_" + _resId.Item1 + "_resource" + _resId.Item2.ToString() + "_parsed";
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

        private void treeView_NodeMouseClick(object? sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.Node != null)
            {
                if (e.Node.Text.StartsWith("Data: [") && e.Node.Text.EndsWith(']'))
                {
                    if (e.Node.Parent?.Tag is GameObjectRef or GameObjectTypeRef)
                    {
                        Node refNode = (Node)e.Node.Parent.Tag;
                        if (refNode.ContainsKey("Resource"))
                        {
                            ((MainWindow)this.Owner).ViewResource((uint)refNode.GetValueByKey("PackKey"), (int)refNode.GetValueByKey("Resource"));
                        }
                    }
                    else if (e.Node.Parent?.Tag is GameAssetRef gameAssetRef)
                    {
                        if (gameAssetRef.ContainsKey("Resource") && ((gameAssetRef.SectionNumber >= 0 && gameAssetRef.SectionNumber <= 3) || gameAssetRef.SectionNumber == 8))
                        {
                            ((MainWindow)this.Owner).ViewResource((uint)gameAssetRef.GetValueByKey("PackKey"), (int)gameAssetRef.GetValueByKey("Resource"));
                        }
                    }
                    else if (e.Node.Tag is Archetype archetype && e.Node.Parent?.Tag is GameSpriteGluRef or ParticleEmitter or MoveSet)
                    {
                        ((MainWindow)this.Owner).ViewResource((uint)((Node)e.Node.Parent.Tag).GetValueByKey("PackKey"), (int)archetype.GetValueByKey("Resource"));
                    }
                }
                else if (e.Node.Parent?.Text == "ImageResources: [1D array]" && e.Node.Parent.Tag is int[] images && e.Node.Parent.Parent?.Tag is Archetype && (e.Node.Parent.Parent.Parent?.Tag is GameSpriteGluRef or ParticleEmitter or MoveSet))
                {
                    ((MainWindow)this.Owner).ViewResource((uint)((Node)e.Node.Parent.Parent.Parent.Tag).GetValueByKey("PackKey"), images[e.Node.Index]);
                }
                else if (e.Node.Text == "TexturePack: [TexturePack]" && e.Node.Tag is TexturePack pack && e.Node.Parent?.Tag is Archetype && (e.Node.Parent.Parent?.Tag is GameSpriteGluRef or ParticleEmitter or MoveSet))
                {
                    ((MainWindow)this.Owner).ViewResource((uint)((Node)e.Node.Parent.Parent.Tag).GetValueByKey("PackKey"), (int)pack.GetValueByKey("Resource"));
                }
            }
        }
    }
}