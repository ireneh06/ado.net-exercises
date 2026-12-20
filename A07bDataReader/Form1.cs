using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A07bDataReader
{
    public partial class Form1 : Form
    {
        private OleDbConnection con;
        private OleDbCommand cmdSelect, cmdChange;
        private OleDbParameter pNachname, pVorname, pRaumNr, pPersonalNr;
        private OleDbDataReader dr;
        int anz = 0;
        public Form1()
        {
            InitializeComponent();
            con = new OleDbConnection();
            string constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
            con.ConnectionString = constr;
            con.Open();
            cmdChange = new OleDbCommand();
            cmdChange.Connection = con;
            cmdChange.CommandText = "UPDATE tAngestellte SET nachname=?, vorname=?, Raumnr=? where personalnr=? ";

            pNachname = new OleDbParameter("pNachname", OleDbType.VarChar, 50);
            pVorname = new OleDbParameter("pVorname", OleDbType.VarChar, 50);
            pRaumNr = new OleDbParameter("pRaumNr", OleDbType.VarChar, 50);
            pPersonalNr = new OleDbParameter("pPersonalNr", OleDbType.VarChar, 10);

            cmdChange.Parameters.Add(pNachname);
            cmdChange.Parameters.Add(pVorname);
            cmdChange.Parameters.Add(pRaumNr);
            cmdChange.Parameters.Add(pPersonalNr);

            cmdSelect = new OleDbCommand();
            cmdSelect.Connection = con;
            cmdSelect.CommandText = "select PersonalNr, Vorname, Nachname, RaumNr from tAngestellte order by 1 ";
            cmdSelect.CommandType = CommandType.Text;
            cmdSelect.Connection = con;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                dr = cmdSelect.ExecuteReader();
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

        private void btnÄndern_Click(object sender, EventArgs e)
        {
            try
            {
                SetParameterValues(pNachname, pVorname, pRaumNr, pPersonalNr,
                   txtNachname.Text, txtVorname.Text, txtRaumNr.Text, txtPersonalNr.Text);

                anz = cmdChange.ExecuteNonQuery();
                MessageBox.Show(anz + " Personen erfolgreich geändert!");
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

                cmdChange.CommandText = "INSERT INTO tAngestellte (nachname, vorname, raumnr, personalnr) values(?, ?, ?, ?)";

                SetParameterValues(pNachname, pVorname, pRaumNr, pPersonalNr,
                    txtNachname.Text, txtVorname.Text, txtRaumNr.Text, txtPersonalNr.Text);

                anz = cmdChange.ExecuteNonQuery();
                MessageBox.Show(anz + " Personen erfolgreich eingefügt!");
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
                cmdChange.CommandText = "DELETE FROM tAngestellte WHERE PersonalNr = ?";
                cmdChange.Parameters.Clear();
                cmdChange.Parameters.Add(pPersonalNr);
                pPersonalNr.Value = txtPersonalNr.Text;

                anz = cmdChange.ExecuteNonQuery();
                dr.Close();
                dr = cmdSelect.ExecuteReader();
                if (dr.Read())
                {
                    txtPersonalNr.Text = dr["PersonalNr"].ToString();
                    txtNachname.Text = dr["Nachname"].ToString();
                    txtVorname.Text = dr["Vorname"].ToString();
                    txtRaumNr.Text = dr["RaumNr"].ToString();
                }
                MessageBox.Show(anz + " Personen erfolgreich gelöscht!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void SetParameterValues(OleDbParameter pNachname, OleDbParameter pVorname,
                                   OleDbParameter pRaumNr, OleDbParameter pPersonalNr,
                                   string nachname, string vorname, string raumnr, string personalnr)
        {
            pNachname.Value = nachname;
            pVorname.Value = vorname;
            pRaumNr.Value = raumnr;
            pPersonalNr.Value = personalnr;
        }
    }
}