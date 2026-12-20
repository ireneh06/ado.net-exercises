using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A06DataViewVS
{
    public partial class Form1 : Form
    {
        DataView dv;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: Diese Codezeile lädt Daten in die Tabelle "raumverwaltungDataSet1.tRäume". Sie können sie bei Bedarf verschieben oder entfernen.
            this.tRäumeTableAdapter.Fill(this.raumverwaltungDataSet1.tRäume);
            // TODO: Diese Codezeile lädt Daten in die Tabelle "raumverwaltungDataSet.tAngestellte". Sie können sie bei Bedarf verschieben oder entfernen.

            dv = new DataView(this.raumverwaltungDataSet1.tRäume);
            dataGridView1.DataSource = dv;

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                dv.RowFilter = txtFilter.Text;
                dv.Sort = txtSort.Text;
            }
        }

        private void txtSort_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                dv.RowFilter = txtFilter.Text;
                dv.Sort = txtSort.Text;
            }
        }
    }
}
