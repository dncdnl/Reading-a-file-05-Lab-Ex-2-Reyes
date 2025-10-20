using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reading_a_file_05_Lab_Ex_2_Reyes
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        // Event Handler for Register Button on FrmRegistration
        private void btnRegister3_Click(object sender, EventArgs e)
        {
            String[] list = new String[7];
            list[0] ="Student No.:" + tbStuNo.Text;
            list[1] = "Full Name:" + tbLN.Text + "," + tbFN.Text + "," + tbMI.Text;
            list[2] = "Program:" + cbProgram.Text;
            list[3] = "Gender:" + cbGender.Text;
            list[4] = "Age:" + tbAge.Text;
            list[5] = "Birthday:" + dtpBirthday.Value.ToString("MM/dd/yyyy");
            list[6] = "Contact No.:" + tbContactNo.Text;
            string relativepath = @"../../Reyes_Danica_ReadingFiles";
            string docPath = Path.GetFullPath(relativepath);
            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, tbStuNo.Text + ".txt")))
            {
                foreach (string line in list)
                {
                    outputFile.WriteLine(line);
                }
            }
        }
        // Event Handler for Records Button
        private void btnRecords_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmStudentRecord studentRecord = new FrmStudentRecord();
            studentRecord.Show();
        }
    }
}
