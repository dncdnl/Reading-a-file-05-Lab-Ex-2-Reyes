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
    public partial class FrmOpenTextFile : Form
    {
        public FrmOpenTextFile()
        {
            InitializeComponent();
        }

        public void DisplayToList()
        {
            // Open File Dialog
            openFileDialog1.InitialDirectory = @"C:\"; openFileDialog1.Title = "Browse Text Files"; openFileDialog1.DefaultExt = "txt";
            openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"; openFileDialog1.ShowDialog();
            String path = openFileDialog1.FileName;
            using (StreamReader streamReader = File.OpenText(path))
            {
                string _getText = "";
                while ((_getText = streamReader.ReadLine()) != null)
                {
                    Console.WriteLine(_getText); lvShowText.Items.Add(_getText);
                }
            }

        }
        private void btnOpen_Click(object sender, EventArgs e)
        {
            // Call DisplayToList Method
            DisplayToList();   
        }

        // Event Handler for view Student Record Button
        private void btnRegister1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmStudentRecord studentRecord = new FrmStudentRecord();
            studentRecord.Show();
        }
    }
}
