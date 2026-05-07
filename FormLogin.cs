using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sdb
{
    public partial class FormLogin : Form
    {
        public string enryptpwd
        {
            get
            {
                return this.textBox1.Text;
            }
        }
        public string domainName
        {
            get
            {
                return this.comboBox1.Text;
            }
        }

        public FormLogin()
        {
            InitializeComponent();
            this.textBox1.Focus();
            this.comboBox1.Items.AddRange(new string[] { "USER", "COMP", "HOME", "GOVE", "BANK","PRIV","TEMP" });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && textBox1.Text.Length>0)
            {
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}
