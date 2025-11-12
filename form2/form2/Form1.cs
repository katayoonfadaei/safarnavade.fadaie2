using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using System.IO;

namespace form2
{
    public partial class Form1 : Form
    {
        private string currentFile = "data.txt";
        private System.Timers.Timer autoSaveTimer;
        public Form1()
        {
            InitializeComponent();
            autoSaveTimer = new System.Timers.Timer(30000); // هر 30 ثانیه
            autoSaveTimer.Elapsed += AutoSaveTimer_Elapsed;
            autoSaveTimer.Start();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            currentFile = "data.txt";
            MessageBox.Show("فایل جدید ساخته شد", "New File");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files (*.txt)|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                
               
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.txt)|*.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
               
            }
        }
        private void AutoSaveTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            File.WriteAllText(currentFile, "ذخیره خودکار انجام شد در " + DateTime.Now.ToString());
          
            this.Invoke((MethodInvoker)delegate
            {
                MessageBox.Show("Auto-Save انجام شد!", "خودکار");
            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
