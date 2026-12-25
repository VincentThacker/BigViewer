using System.Media;
using System.Text.Json;
using System.Text.RegularExpressions;

using BigViewer.Core;
using BigViewer.Parser;

namespace BigViewer.MultiFile
{
    public static class Utils
    {
        public const int enhancedInfoViewerId = -4;
        public const int spriteGluInfoViewerId = -5;
        public const int parserNodeLimit = 50000;
        public const string dummyTreeNodeName = "U";
        public static readonly Regex intRegex = new Regex(@"^-?[1-9][0-9]{0,19}$");
        public static readonly Regex decRegex = new Regex(@"^-?(0|[1-9][0-9]*)\.[0-9]+$");
        public static readonly Regex bytesRegex = new Regex(@"^([0-9a-fA-F]{2}-)*([0-9a-fA-F]{2})$");
        public static readonly Regex resultsBoxIdRegex = new Regex(@"^[0-9]+(?=:)");

        public static string OpenFilePath(string filter)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = filter;
                openDialog.FilterIndex = 1;
                openDialog.RestoreDirectory = true;

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    return openDialog.FileName;
                }
                else
                {
                    return "";
                }
            }
        }

        public static string GetFileTypeFilter(uint type)
        {
            return type switch
            {
                Constants.resourceTypePng => "PNG files (*.png)|*.png",
                Constants.resourceTypeWav => "WAV files (*.wav)|*.wav",
                Constants.resourceTypeString => "Text files (*.txt)|*.txt",
                _ => "Data (*.bin)|*.bin",
            };
        }

        public static string GetTypeExt(uint type)
        {
            return type switch
            {
                Constants.resourceTypePng => ".png",
                Constants.resourceTypeWav => ".wav",
                Constants.resourceTypeString => ".txt",
                _ => ".bin",
            };
        }

        public static int ParseNumber(string input)
        {
            if (intRegex.IsMatch(input))
            {
                if (long.TryParse(input, out long result))
                {
                    if (short.MinValue <= result && result <= ushort.MaxValue)
                    {
                        return 1;
                    }
                    else if (int.MinValue <= result && result <= uint.MaxValue)
                    {
                        return 2;
                    }
                    else
                    {
                        return 3;
                    }
                }
                else
                {
                    return 0;
                }
            }
            else if (decRegex.IsMatch(input))
            {
                if (!Half.IsInfinity(Half.Parse(input)))
                {
                    return 1;
                }
                else if (!float.IsInfinity(float.Parse(input)))
                {
                    return 2;
                }
                else if (!double.IsInfinity(double.Parse(input)))
                {
                    return 3;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        public static byte[] ConvertByteString(string input)
        {
            return bytesRegex.IsMatch(input) ? input.Split('-').Select((x) => byte.Parse(x, System.Globalization.NumberStyles.HexNumber)).ToArray() : [];
        }

        public static bool IsIdAlreadyOpenView((string, int) id, Form form)
        {
            foreach (Form childForm in form.OwnedForms.Where(f => f is not ParserView))
            {
                if (childForm.Tag != null && childForm.Tag.GetType() == typeof((string, int)) && ((string, int))childForm.Tag == id)
                {
                    childForm.Focus();
                    return true;
                }
            }
            return false;
        }

        public static bool IsIdAlreadyOpenParse((string, int) id, Form form)
        {
            foreach (Form childForm in form.OwnedForms.Where(f => f is ParserView))
            {
                if (childForm.Tag != null && childForm.Tag.GetType() == typeof((string, int)) && ((string, int))childForm.Tag == id)
                {
                    childForm.Focus();
                    return true;
                }
            }
            return false;
        }

        /*
        public static void EditInHexEditor(ReadOnlySpan<byte> data, Action<int, byte[]> saveAction, string title, (string, int, int) resId, Form ownerForm)
        {
            // resId is for tracking whether there already exists an open HexEditor for that resource.
            // Action is for updating the resource and the DataGridView of parent Form.
            if (!IsIdAlreadyOpen(resId, ownerForm))
            {
                try
                {
                    new HexEditor(data, saveAction, title, resId).Show(ownerForm);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                }
            }
        }
        */

        public static void View(ReadOnlySpan<byte> data, uint type, string titleSuffix, (string, int) resId, Form ownerForm)
        {
            if (!IsIdAlreadyOpenView(resId, ownerForm))
            {
                switch (type)
                {
                    case Constants.resourceTypePng:
                        try
                        {
                            new ImageViewer(data, titleSuffix, resId).Show(ownerForm);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                        break;

                    case Constants.resourceTypeWav:
                        try
                        {
                            using (MemoryStream ms = new MemoryStream(data.Length))
                            {
                                ms.Write(data);
                                ms.Position = 0;
                                new SoundPlayer(ms).Play();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                        break;

                    default:
                        try
                        {
                            new HexEditor(data, titleSuffix, resId).Show(ownerForm);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + "\n" + ex.StackTrace, "Error");
                        }
                        break;
                }
            }
        }

        public static object? ComboBoxDialog(IEnumerable<object> items, bool allowCustom, string title, Form parentForm)
        {
            if (items.Any())
            {
                using (Form dialog = new Form
                {
                    MinimumSize = Size.Empty,
                    AutoSize = true,
                    ControlBox = false,
                    FormBorderStyle = FormBorderStyle.FixedSingle,
                    Text = title,
                    StartPosition = FormStartPosition.CenterParent
                })
                {
                    ComboBox comboBox = new ComboBox
                    {
                        Left = 12,
                        Top = 12,
                        DropDownStyle = allowCustom ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList
                    };

                    foreach (object item in items)
                    {
                        comboBox.Items.Add(item);
                    }
                    comboBox.SelectedIndex = 0;

                    Button okButton = new Button
                    {
                        Text = "OK",
                        Left = 12,
                        Top = 52,
                        Width = 112,
                        Height = 34,
                        DialogResult = DialogResult.OK
                    };
                    Button cancelButton = new Button
                    {
                        Text = "Cancel",
                        Left = 130,
                        Top = 52,
                        Width = 112,
                        Height = 34,
                        DialogResult = DialogResult.Cancel
                    };

                    dialog.Controls.Add(comboBox);
                    dialog.Controls.Add(okButton);
                    dialog.Controls.Add(cancelButton);
                    // dialog.ShowDialog(parentForm);
                    if (dialog.ShowDialog(parentForm) == DialogResult.OK)
                    {
                        if (allowCustom && comboBox.SelectedIndex < 0)
                        {
                            return comboBox.Text;
                        }
                        else
                        {
                            return comboBox.SelectedItem;
                        }
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            else
            {
                return null;
            }
        }

        /*
        public static void AddNode(JsonElement element, TreeNode inTreeNode)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return;
            }
            else if (element.ValueKind == JsonValueKind.Object)
            {
                using (JsonElement.ObjectEnumerator properties = element.EnumerateObject())
                {
                    if (properties.MoveNext())
                    {
                        if (properties.Current.Name == "Type")
                        {
                            inTreeNode.Text += (": [" + properties.Current.Value.ToString() + "]");
                        }
                        else
                        {
                            inTreeNode.Text += ": [object]";
                            TreeNode childNode = inTreeNode.Nodes.Add(properties.Current.Name);
                            AddNode(properties.Current.Value, childNode);
                        }
                    }
                    else
                    {
                        inTreeNode.Text += ": [empty object]";
                        return;
                    }
                    while (properties.MoveNext())
                    {
                        TreeNode childNode = inTreeNode.Nodes.Add(properties.Current.Name);
                        AddNode(properties.Current.Value, childNode);
                    }
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                int length = element.GetArrayLength();
                if (length == 0)
                {
                    inTreeNode.Text += ": [empty array]";
                    return;
                }
                else
                {
                    inTreeNode.Text += ": [array]";
                    for (int i = 0; i < length; i++)
                    {
                        TreeNode childNode = inTreeNode.Nodes.Add("[" + i.ToString() + "]");
                        AddNode(element[i], childNode);
                    }
                }
            }
            else
            {
                inTreeNode.Text += ": " + element.ToString();
            }
        }
        */

        private static void DisplayArrayDimension(Array arr, int dim, int[] coordinates, TreeNode inTreeNode, ref int nodeCount)
        {
            if (dim < arr.Rank - 1)
            {
                int startingIndex = arr.GetLowerBound(dim);
                int endingIndex = arr.GetUpperBound(dim);
                for (int i = startingIndex; i <= endingIndex; i++)
                {
                    coordinates[dim] = i;
                    TreeNode childNode = inTreeNode.Nodes.Add("[" + i.ToString() + "]");
                    DisplayArrayDimension(arr, dim + 1, coordinates, childNode, ref nodeCount);
                }
            }
            else
            {
                int startingIndex = arr.GetLowerBound(dim);
                int endingIndex = arr.GetUpperBound(dim);
                for (int i = startingIndex; i <= endingIndex; i++)
                {
                    coordinates[dim] = i;
                    TreeNode childNode = inTreeNode.Nodes.Add("[" + i.ToString() + "]");
                    CreateNode(arr.GetValue(coordinates), childNode, ref nodeCount);
                }
            }
            nodeCount += arr.GetLength(dim);
        }

        public static void DisplayArray(Array arr, TreeNode node, ref int nodeCount)
        {
            DisplayArrayDimension(arr, 0, new int[arr.Rank], node, ref nodeCount);
        }

        public static void CreateNode(object? obj, TreeNode inTreeNode, ref int nodeCount)
        {
            if (obj is InfoObject infoObject)
            {
                if (infoObject.Obj is Node node)
                {
                    inTreeNode.Text += (": [" + node.NodeType + "]");
                    inTreeNode.Tag = node;
                    inTreeNode.Nodes.Add(new TreeNode
                    {
                        Name = dummyTreeNodeName
                    });
                    nodeCount++;
                }
                else if (infoObject.Obj is Array arr)
                {
                    if (arr.Length != 0)
                    {
                        inTreeNode.Text += (": [" + arr.Rank.ToString() + "D array]");
                        inTreeNode.Tag = arr;
                        inTreeNode.Nodes.Add(new TreeNode
                        {
                            Name = dummyTreeNodeName
                        });
                        nodeCount++;
                    }
                    else
                    {
                        inTreeNode.Text += (": [empty " + arr.Rank.ToString() + "D array]");
                    }
                }
                else
                {
                    inTreeNode.Text += ": " + (infoObject.Obj?.ToString() ?? "[null]");
                }
                inTreeNode.ToolTipText = $"Size: 0x{infoObject.Size:X}\nOffset: 0x{infoObject.Offset:X}";
            }
            else
            {
                if (obj is Node node)
                {
                    inTreeNode.Text += (": [" + node.NodeType + "]");
                    inTreeNode.Tag = node;
                    inTreeNode.Nodes.Add(new TreeNode
                    {
                        Name = dummyTreeNodeName
                    });
                    nodeCount++;
                }
                else if (obj is Array arr)
                {
                    if (arr.Length != 0)
                    {
                        inTreeNode.Text += (": [" + arr.Rank.ToString() + "D array]");
                        inTreeNode.Tag = arr;
                        inTreeNode.Nodes.Add(new TreeNode
                        {
                            Name = dummyTreeNodeName
                        });
                        nodeCount++;
                    }
                    else
                    {
                        inTreeNode.Text += (": [empty " + arr.Rank.ToString() + "D array]");
                    }
                }
                else
                {
                    inTreeNode.Text += ": " + (obj?.ToString() ?? "[null]");
                }
            }
        }

        public static void PopulateNode(TreeNode inTreeNode, ref int nodeCount)
        {
            if (inTreeNode.Nodes.Count == 1 && inTreeNode.Nodes[0].Name == dummyTreeNodeName)
            {
                if (inTreeNode.Tag is Node node)
                {
                    inTreeNode.Nodes.Clear();
                    int count = node.GetCount();
                    for (int i = 0; i < count; i++)
                    {
                        KeyValuePair<string, object> pair = node.GetPairByIndex(i);
                        TreeNode childNode = inTreeNode.Nodes.Add(pair.Key);
                        CreateNode(pair.Value, childNode, ref nodeCount);
                    }
                    nodeCount += (count - 1);
                }
                else if (inTreeNode.Tag is Array arr)
                {                   
                    inTreeNode.Nodes.Clear();
                    nodeCount--;
                    DisplayArray(arr, inTreeNode, ref nodeCount);
                }
            }
        }

        public static void DepopulateNode(TreeNode inTreeNode, ref int nodeCount)
        {
            if (inTreeNode.Tag is Node or Array)
            {
                int childCount = inTreeNode.GetNodeCount(true);
                inTreeNode.Nodes.Clear();
                inTreeNode.Nodes.Add(new TreeNode
                {
                    Name = dummyTreeNodeName
                });
                inTreeNode.Collapse();
                nodeCount -= (childCount - 1);
            }
        }

        public static void DepopulateAllExcept(TreeNode exceptTreeNode, ref int nodeCount)
        {
            while (exceptTreeNode.Level >= 1)
            {
                foreach (TreeNode sibling in exceptTreeNode.Parent.Nodes.Cast<TreeNode>().Where(node => node != exceptTreeNode))
                {
                    DepopulateNode(sibling, ref nodeCount);
                }
                exceptTreeNode = exceptTreeNode.Parent;
            }
        }
    }
}