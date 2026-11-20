using System.Media;
using System.Text.RegularExpressions;

using BigViewer.Core;

namespace BigViewer.UI
{
    internal static class Utils
    {
        public const int enhancedInfoViewerId = -4;
        public const int addResourceToNamedSectionDialogId = -5;
        public const int addResourceToAggDialogId = -6;
        public const int spriteGluParamsEditorId = -7;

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

        public static string OpenFolderPath()
        {
            using (FolderBrowserDialog openDialog = new FolderBrowserDialog())
            {
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    return openDialog.SelectedPath;
                }
                else
                {
                    return "";
                }
            }
        }

        public static void SaveDataToFile(ReadOnlySpan<byte> dataToSave, string filter, string? filePath, string? fileNameAppend)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                if (filePath != null)
                {
                    saveDialog.InitialDirectory = Path.GetDirectoryName(filePath);
                    if (fileNameAppend != null)
                    {
                        saveDialog.FileName = Path.GetFileNameWithoutExtension(filePath) + fileNameAppend;
                    }
                }
                saveDialog.Filter = filter;
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create, FileAccess.Write))
                    {
                        fs.Write(dataToSave);
                    }
                }
            }
        }

        public static string GetFileTypeFilter(uint type)
        {
            return type switch
            {
                Constants.resourceTypePng => "PNG files (*.png)|*.png",
                Constants.resourceTypeWav => "WAV files (*.wav)|*.wav",
                _ => "Data (*.bin)|*.bin",
            };
        }

        public static string GetTypeExt(uint type)
        {
            return type switch
            {
                Constants.resourceTypePng => ".png",
                Constants.resourceTypeWav => ".wav",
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
            if (bytesRegex.IsMatch(input))
            {
                return input.Split('-').Select((x) => byte.Parse(x, System.Globalization.NumberStyles.HexNumber)).ToArray();
            }
            else
            {
                return [];
            }
        }

        public static bool IsIdAlreadyOpen(int id, Form form)
        {
            foreach (Form childForm in form.OwnedForms)
            {
                if (childForm.Tag != null && childForm.Tag.GetType() == typeof(int) && (int)childForm.Tag == id)
                {
                    childForm.Focus();
                    return true;
                }
            }
            return false;
        }

        public static void EditInHexEditor(ReadOnlySpan<byte> data, Action<int, byte[]> saveAction, string title, int resId, Form ownerForm)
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

        public static void View(ReadOnlySpan<byte> data, uint type, string titleSuffix, int resId, Form ownerForm)
        {
            if (!IsIdAlreadyOpen(resId, ownerForm))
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
    }
}