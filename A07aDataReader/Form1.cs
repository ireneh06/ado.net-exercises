using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A07aDataReader
{
    public partial class Form1 : Form
    {
        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataReader dr;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
                con = new OleDbConnection();
                con.ConnectionString = constr;
                con.Open();
                cmd = new OleDbCommand();
                cmd.CommandText = "select PersonalNr, Vorname, Nachname, RaumNr from tAngestellte order by 1 ";
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtPersonalNr.Text = dr["PersonalNr"].ToString();
                    txtNachname.Text = dr["Nachname"].ToString();
                    txtVorname.Text = dr["Vorname"].ToString();
                    txtRaumNr.Text = dr["RaumNr"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnNaechsterSatz_Click(object sender, EventArgs e)
        {
            if (!dr.IsClosed)
            {
                if (dr.Read())
                {
                    txtPersonalNr.Text = dr["PersonalNr"].ToString();
                    txtNachname.Text = dr["Nachname"].ToString();
                    txtVorname.Text = dr["Vorname"].ToString();
                    txtRaumNr.Text = dr["RaumNr"].ToString();
                }
                else
                {
                    MessageBox.Show("Letzter Satz erreicht!");
                    dr.Close();
                }
            }
        }
    }
}
