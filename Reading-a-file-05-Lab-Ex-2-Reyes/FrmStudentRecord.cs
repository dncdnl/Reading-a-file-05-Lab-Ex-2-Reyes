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
    public partial class FrmStudentRecord : Form
    {
        public FrmStudentRecord()
        {
            InitializeComponent();
        }
        public void DisplayRecords()
        {
            openFileDialog1.InitialDirectory = @"C:\"; openFileDialog1.Title = "Browse Text Files"; openFileDialog1.DefaultExt = "txt";
            openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"; openFileDialog1.ShowDialog();
            String path = openFileDialog1.FileName;
            using (StreamReader streamReader = File.OpenText(path))
            {
                string _getText = "";
                while ((_getText = streamReader.ReadLine()) != null)
                {
                    Console.WriteLine(_getText); lvRecord.Items.Add(_getText);
                }
            }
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
            //display student records
            DisplayRecords();
        }
    }
}
