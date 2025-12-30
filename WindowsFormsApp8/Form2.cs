using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp8
{
    
        public partial class Form2 : Form
        {
            private string _sourceText;

            public Form2(string text)
            {
                InitializeComponent();
                _sourceText = text;
            }
        }
    }
private void btnSplit_Click(object sender, EventArgs e)
{
    string[] parts = _sourceText.Split(',');

    textBox1.Text = parts.Length > 0 ? parts[0].Trim() : "";
    textBox2.Text = parts.Length > 1 ? parts[1].Trim() : "";
    textBox3.Text = parts.Length > 2 ? parts[2].Trim() : "";
    textBox4.Text = parts.Length > 3 ? parts[3].Trim() : "";
}
private void btnJoin_Click(object sender, EventArgs e)
{
    string result = string.Join(",",
        textBox1.Text.Trim(),
        textBox2.Text.Trim(),
        textBox3.Text.Trim(),
        textBox4.Text.Trim());

    richTextBox1.Text = result;
}
public string ResultText { get; private set; }

private void btnClose_Click(object sender, EventArgs e)
{
    ResultText = richTextBox1.Text;
    this.DialogResult = DialogResult.OK;
    this.Close();
}