using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp8
{
    private void radioButton_CheckedChanged(object sender, EventArgs e)
    {
        RadioButton rb = (RadioButton)sender;
        if (rb.Checked)
        {
            labelResult.Text = rb.Text;
        }
    }
    private void radioDays_CheckedChanged(object sender, EventArgs e)
    {
        comboBox1.Items.Clear();

        if (radioDays.Checked)
        {
            comboBox1.Items.AddRange(new string[] { "Mon", "Tue", "Wed" });
        }
        else
        {
            comboBox1.Items.AddRange(new string[] { "2023", "2024", "2025" });
        }
    }
    private void checkBox_CheckedChanged(object sender, EventArgs e)
    {
        button1.Enabled =
            checkBox1.Checked &&
            checkBox2.Checked &&
            checkBox3.Checked;
    }
    private void radioZoom_CheckedChanged(object sender, EventArgs e)
    {
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
    }

    private void radioStretch_CheckedChanged(object sender, EventArgs e)
    {
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
    }
}
