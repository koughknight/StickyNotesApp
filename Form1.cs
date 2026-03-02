using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace StickyNotesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            File.WriteAllText("note.txt", txtNote.Text);
            MessageBox.Show("Note saved successfully!");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

            if (File.Exists("note.txt"))
            {
                txtNote.Text = File.ReadAllText("note.txt");
            }
            else
            {
                MessageBox.Show("No saved note found.");
            }
        }
    }
}
