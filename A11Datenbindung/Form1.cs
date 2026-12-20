using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace A11Datenbindung
{
    public partial class frmKunden : Form
    {
        public frmKunden()
        {
            InitializeComponent();
        }

        private void Kunden_Load(object sender, EventArgs e)
        {
            try
            {
                // TODO: This line of code loads data into the 'dataSet1.Sprachen' table. You can move, or remove it, as needed.
                this.sprachenTableAdapter.Fill(this.dataSet1.Sprachen);
                // TODO: This line of code loads data into the 'dataSet1.Kunden' table. You can move, or remove it, as needed.
                this.kundenTableAdapter.Fill(this.dataSet1.Kunden);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnFiltern_Click(object sender, EventArgs e)
        {
            bs.Filter = txtFilter.Text;
        }

        private void btnSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                bs.EndEdit();
                this.kundenTableAdapter.Update(this.dataSet1.Kunden);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}