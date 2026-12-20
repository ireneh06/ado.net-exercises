using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace A10DataGridView
{
    public partial class Form1 : Form
    {
        OleDbConnection con;
        OleDbDataAdapter da;
        OleDbCommandBuilder cb;
        OleDbCommand cmdsel;
        DataTable dt;
        public Form1()
        {
            InitializeComponent();
            con = new OleDbConnection();
            con.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
            da = new OleDbDataAdapter();
            da.RowUpdating += new OleDbRowUpdatingEventHandler(OnRowUpdating);
            cmdsel = new OleDbCommand();
            cmdsel.CommandText = "Select PersonalNr as Nr, Vorname, Nachname, RaumNr from tAngestellte order by 1 ";
            cmdsel.CommandType = CommandType.Text;
            cmdsel.Connection = con;
            da.SelectCommand = cmdsel;
            cb = new OleDbCommandBuilder(da); //insert, update, delete commands werden automatisch erzeugt
            dt = new DataTable();
        }
        protected static void OnRowUpdating(object sender, OleDbRowUpdatingEventArgs e)
        {
            if (e.StatementType == StatementType.Insert || e.StatementType == StatementType.Update)
            {
                e.Row.SetColumnError("Nr", "");
                if (e.Row["Nr"].ToString() != "") return;
                e.Row.SetColumnError("Nr", "Personalnummer fehlt!");
                e.Status = UpdateStatus.SkipCurrentRow;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            con.Open();
            da.Fill(dt);
            dgvAngestellte.DataSource = dt;
        }

        private void btnSpeichern_Click(object sender, EventArgs e)
        {
            DialogResult ok;
            ok = MessageBox.Show("Wollen Sie wirklich speichern?", "HTL", MessageBoxButtons.YesNo);
            if (ok == DialogResult.Yes)
            {
                try
                {
                    da.Update(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}
