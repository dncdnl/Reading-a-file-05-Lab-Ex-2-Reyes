using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reading_a_file_05_Lab_Ex_2_Reyes
{
    public partial class FrmStudentRecord : Form
    {
        public FrmStudentRecord()
        {
            InitializeComponent();
        }

        // Event Handler for Upload Button
        private void btnUpload_Click(object sender, EventArgs e)
        {
            lvRecord.Items.Clear();
            MessageBox.Show("Successfully Uploaded!");
        }
        // Event Handler for Register Student Button
        private void btnRegister2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmRegistration registration = new FrmRegistration();
            registration.Show();
        }
        // Event Handler for Find Button
        private void btnFind_Click(object sender, EventArgs e)
        {
            //making a relative search of items in the listview
            String relativepath = @"../../Reyes_Danica_ReadingFiles";
            String fullpath = System.IO.Path.GetFullPath(relativepath);
        }
    }
}
