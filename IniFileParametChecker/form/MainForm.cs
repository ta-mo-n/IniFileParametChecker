using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static IniFileParametChecker.IniDataformat;

namespace IniFileParametChecker
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, System.EventArgs e)
        {
            GridDoubleBuff();
        }

        private void GridDoubleBuff()
        {
            System.Type dgvtype = typeof(DataGridView);
            System.Reflection.PropertyInfo dgvPropertyInfo = dgvtype.GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            dgvPropertyInfo.SetValue(DataGridView, true, null);
        }

        /// <summary>
        /// DataGridView_DragEnter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGridView_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        /// <summary>
        /// DataGridView_DragDrop
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGridView_DragDrop(object sender, DragEventArgs e)
        {
            List<Dataformat> inputData;
            DataGridView.Rows.Clear();
            foreach (string inputPath in (string[])e.Data.GetData(DataFormats.FileDrop))
            {
                inputData = ReadFile(inputPath);

                DiplayDataGrid(inputData);

                this.Text = this.Text + "  " + inputPath;
                break;
            }
        }

        /// <summary>
        /// ReadFile
        /// </summary>
        /// <param name="argumentFilePath"></param>
        private List<Dataformat> ReadFile(string argumentFilePath)
        {
            List<Dataformat> result = new List<Dataformat>();
            string currentSection = string.Empty;
            using (var reader = new StreamReader(argumentFilePath, Encoding.GetEncoding("shift_jis")))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (IsCommentout(line)) continue;

                    string trimmed = line.Trim();

                    if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                    {
                        currentSection = trimmed.Substring(1, trimmed.Length - 2).Trim();
                    }
                    else
                    {
                        string[] parts = line.Split(new char[] { '=' }, 2);

                        Dataformat data = new Dataformat();

                        if (parts.Length == 2)
                        {
                            string key = parts[0].Trim();
                            string value = parts[1].Trim();
                            data.Section = currentSection;
                            data.Key = key;
                            data.Val = value;
                            result.Add(data);
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// DiplayDataGrid
        /// </summary>
        /// <param name="argumentList"></param>
        private void DiplayDataGrid(List<Dataformat> argumentList)
        {
            for (int ii = 0; ii < argumentList.Count; ii++)
            {
                DataGridView.Rows.Add(argumentList[ii].Section, argumentList[ii].Key, argumentList[ii].Val);
            }

        }

        private bool IsCommentout(string str)
        {
            string[] commentoutArry = CommentOutTextBox.Text.Split(',');
            for (int ii = 0; ii < commentoutArry.Length; ii++)
            {
                if (str.StartsWith(commentoutArry[ii]))
                {
                    return true;
                }
            }
            return false;
        }


        private void AdditionButton_Click(object sender, System.EventArgs e)
        {
            string text = AdditionString.Text;
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            CommentOutTextBox.Text = CommentOutTextBox.Text + "," + text;
        }
    }
}
