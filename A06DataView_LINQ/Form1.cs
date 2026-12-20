using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace A06DataView_LINQ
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
            string constr;
            OleDbConnection con;
            OleDbDataAdapter da;
            OleDbCommand cmd = new OleDbCommand();
            BindingSource bs = new BindingSource();
            con = new OleDbConnection();
            try
            {
                constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
                con.ConnectionString = constr;
                cmd.CommandText = "select RaumNr, Größe, Plätze, Beschreibung, Verantwortlicher, RaumTyp from tRäume order by 1";
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                da = new OleDbDataAdapter();
                da.SelectCommand = cmd;
                DataTable dt = new DataTable();
                da.Fill(dt);

                var query = from raum in dt.AsEnumerable() //notwendig, da DataTable die Schnittstelle IEnumberable nicht unterstützt
                            select raum;

                dv = query.AsDataView();
                //bs.DataSource = dv;
                dgv.DataSource = dv;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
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