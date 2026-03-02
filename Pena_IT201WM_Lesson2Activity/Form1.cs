using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pena_IT201WM_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.jpeg;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            lbCourseNum.Items.Add(txtCourseNum.Text);
            lbCourseCode.Items.Add(txtCourseCode.Text);
            lbCourseDesc.Items.Add(txtCourseDesc.Text);
            lbUnitLec.Items.Add(txtUnitLec.Text);
            lbUnitLab.Items.Add(txtUnitLab.Text);
            lbCreditUnit.Items.Add(txtCredUnit);
            lbTime.Items.Add(txtTime.Text);
            lbDay.Items.Add(txtDay.Text);
      
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtCiscoLabFee.Clear();
            txtCLabFee.Clear();
            txtComLabFee.Clear();
            txtCourseCode.Clear();
            txtCourseDesc.Clear();
            txtCourseNum.Clear();
            txtCredUnit.Clear();
            txtDay.Clear();
            txtExamBooklet.Clear();
            txtExBookFee.Clear();
            txtLabFee.Clear();
            txtMiscFee.Clear();
            txtName.Clear();
            txtScholar.Clear();
            txtStudentNum.Clear();
            txtTime.Clear();
            txtTotalNumUnits.Clear();
            txtTotalOther.Clear();
            txtTotalTuitionAndFee.Clear();
            txtTtlNumUnit.Clear();
            txtTotllTuitionAndFee.Clear();
            txtTuiFee.Clear();
            txtTtlNumUnit.Clear();
            txtTuiFee.Clear();
            txtTuition.Clear();
            txtUnitLab.Clear();
            txtUnitLec.Clear();
            txtYear.Clear();
            TxtTtlMiscFee.Clear();
        }
    }
}
