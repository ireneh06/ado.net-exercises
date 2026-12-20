using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A08DataReader
{
    public partial class Form1 : Form
    {
        OleDbConnection con;
        OleDbCommand cmd, cmdaend;
        OleDbParameter p1, p2, p3, p4;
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
                cmdaend = new OleDbCommand();
                cmdaend.Connection = con;
                cmd = new OleDbCommand();
                cmd.Connection = con;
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
            }
        }

        private void btnÄndern_Click(object sender, EventArgs e)
        {
            try
            {
                cmdaend.CommandText = "UPDATE tAngestellte SET nachname=?, vorname=?, Raumnr=? where personalnr=? ";
                p1 = new OleDbParameter("p1", OleDbType.VarChar);
                p2 = new OleDbParameter("p2", OleDbType.VarChar);
                p3 = new OleDbParameter("p3", OleDbType.VarChar);
                p4 = new OleDbParameter("p4", OleDbType.VarChar);
                cmdaend.Parameters.Add(p1);
                cmdaend.Parameters.Add(p2);
                cmdaend.Parameters.Add(p3);
                cmdaend.Parameters.Add(p4);
                p1.Value = txtNachname.Text;
                p2.Value = txtVorname.Text;
                p3.Value = txtRaumNr.Text;
                p4.Value = txtPersonalNr.Text;

                cmdaend.ExecuteNonQuery();
                MessageBox.Show("Person erfolgreich geändert!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnEinfügen_Click(object sender, EventArgs e)
        {
            try
            {
                cmdaend.CommandText = "INSERT INTO tAngestellte (personalnr, nachname, vorname, raumnr) values(?, ?, ?, ?)";
                p1 = new OleDbParameter("p1", OleDbType.VarChar);
                p2 = new OleDbParameter("p2", OleDbType.VarChar);
                p3 = new OleDbParameter("p3", OleDbType.VarChar);
                p4 = new OleDbParameter("p4", OleDbType.VarChar);
                cmdaend.Parameters.Add(p1);
                cmdaend.Parameters.Add(p2);
                cmdaend.Parameters.Add(p3);
                cmdaend.Parameters.Add(p4);
                p1.Value = txtPersonalNr.Text;
                p2.Value = txtNachname.Text;
                p3.Value = txtVorname.Text;
                p4.Value = txtRaumNr.Text;

                cmdaend.ExecuteNonQuery();
                MessageBox.Show("Person erfolgreich eingefügt!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnLöschen_Click(object sender, EventArgs e)
        {
            try
            {
                cmdaend.CommandText = "DELETE FROM tAngestellte WHERE PersonalNr = ?";
                p1 = new OleDbParameter("p1", OleDbType.VarChar);
                cmdaend.Parameters.Add(p1);
                p1.Value = txtPersonalNr.Text;

                cmdaend.ExecuteNonQuery();
                MessageBox.Show("Person erfolgreich gelöscht!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
