using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace A09aDataGridView
{
    public partial class Form1 : Form
    {
        OleDbConnection con;
        OleDbDataAdapter da;
        OleDbCommand cmdsel;
        DataTable dt;
        public Form1()
        {
            InitializeComponent();
            con = new OleDbConnection();
            con.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
            da = new OleDbDataAdapter();
            cmdsel = new OleDbCommand();
            cmdsel.CommandText = "Select PersonalNr, Vorname, Nachname, RaumNr from tAngestellte order by 1 ";
            cmdsel.CommandType = CommandType.Text;
            cmdsel.Connection = con;
            da.SelectCommand = cmdsel;
            dt = new DataTable();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            con.Open();
            da.Fill(dt);
            dgvAngestellte.DataSource = dt;
        }
    }
}