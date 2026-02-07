using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week12_winforms_AdrianCASTILLO1
{
    public partial class Form1 : Form
    {
        Dictionary<int, string> _Items = new Dictionary<int, string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int code = Convert.ToInt32(txtboxCode.Text);
                string name = txtboxName.Text;

                _Items.Add(code, name);
                lstboxItems.Items.Add(code + ": " + name);

                txtboxCode.Clear();
                txtboxName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occured: " + ex.Message + "\n" + ex.StackTrace);
            } 
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }

        private void clearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstboxItems.Items.Clear();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                int code = Convert.ToInt32(txtboxCode.Text);
                string name = txtboxName.Text;

                _Items.Add(code, name);
                lstboxItems.Items.Add(code + ": " + name);

                txtboxCode.Clear();
                txtboxName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occured: " + ex.Message + "\n" + ex.StackTrace);
            } 
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            
            
                lstboxItems.Items.RemoveAt(lstboxItems.SelectedIndex);
            
           
        }
    }
}
