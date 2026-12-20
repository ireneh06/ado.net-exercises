using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A08DataAdapter
{
    public partial class Form1 : Form
    {
        OleDbConnection con;
        OleDbCommand cmdsel, cmdupd, cmdins, cmddel;
        OleDbDataAdapter da;
        DataTable dt;
        DataRow dr;
        int aktSatz = 0;
        public Form1()
        {
            InitializeComponent();
            dt = new DataTable();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
                con = new OleDbConnection();
                con.ConnectionString = constr;
                con.Open();
                cmdupd = new OleDbCommand();
                cmdupd.Connection = con;
                cmdupd.CommandText = "UPDATE tAngestellte SET nachname=?, vorname=?, Raumnr=? where personalnr=? ";
                cmdupd.Parameters.Add("p1", OleDbType.VarChar, 50, "Nachname");
                cmdupd.Parameters.Add("p2", OleDbType.VarChar, 50, "Vorname");
                cmdupd.Parameters.Add("p3", OleDbType.VarChar, 50, "RaumNr");

                OleDbParameter p4a = new OleDbParameter("p4", OleDbType.VarChar);
                p4a.SourceColumn = "PersonalNr";
                p4a.SourceVersion = DataRowVersion.Original;
                cmdupd.Parameters.Add(p4a);

                cmdins = new OleDbCommand();
                cmdins.Connection = con;
                cmdins.CommandText = "INSERT INTO tAngestellte (PersonalNr, Vorname, Nachname, RaumNr) values(?, ?, ?, ?)";
                cmdins.Parameters.Add("p4", OleDbType.VarChar, 10, "PersonalNr");
                cmdins.Parameters.Add("p1", OleDbType.VarChar, 50, "Vorname");
                cmdins.Parameters.Add("p2", OleDbType.VarChar, 50, "Nachname");
                cmdins.Parameters.Add("p3", OleDbType.VarChar, 50, "RaumNr");

                cmddel = new OleDbCommand();
                cmddel.Connection = con;
                cmddel.CommandText = "DELETE FROM tAngestellte WHERE PersonalNr = ?";
                
                OleDbParameter p4b = new OleDbParameter("p4", OleDbType.VarChar, 10);
                p4b.SourceColumn = "PersonalNr";
                p4b.SourceVersion = DataRowVersion.Original;
                cmddel.Parameters.Add(p4b);

                cmdsel = new OleDbCommand();
                cmdsel.Connection = con;
                cmdsel.CommandText = "select PersonalNr, Vorname, Nachname, RaumNr from tAngestellte order by 1 ";
                cmdsel.CommandType = CommandType.Text;

                da = new OleDbDataAdapter();
                da.SelectCommand = cmdsel;
                da.UpdateCommand = cmdupd;
                da.InsertCommand = cmdins;
                da.DeleteCommand = cmddel;
                da.Fill(dt);
                dr = dt.Rows[aktSatz];
                //var query = from r in dt.AsEnumerable()
                //            select r;
                //dr = query.ElementAt(aktSatz);
                txtPersonalNr.Text = dr["PersonalNr"].ToString();
                txtNachname.Text = dr["Nachname"].ToString();
                txtVorname.Text = dr["Vorname"].ToString();
                txtRaumNr.Text = dr["RaumNr"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnNaechsterSatz_Click(object sender, EventArgs e)
        {
            if (aktSatz < dt.Rows.Count-1)
            {
                aktSatz++;
                dr = dt.Rows[aktSatz];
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
                dr = dt.Rows[aktSatz];
                dr["Nachname"]=txtNachname.Text;
                dr["Vorname"]=txtVorname.Text;
                dr["RaumNr"]=txtRaumNr.Text;
                dr["PersonalNr"] = txtPersonalNr.Text;
                da.Update(dt);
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
                DataRow drn = dt.NewRow();
                drn["PersonalNr"] = txtPersonalNr.Text;
                drn["Nachname"] = txtNachname.Text;
                drn["Vorname"] = txtVorname.Text;
                drn["RaumNr"] = txtRaumNr.Text;
                dt.Rows.Add(drn);

                da.Update(dt);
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
                dt.Rows[aktSatz].Delete();
                da.Update(dt);
                if (aktSatz > 0) aktSatz--;
                dr = dt.Rows[aktSatz];
                txtPersonalNr.Text = dr["PersonalNr"].ToString();
                txtNachname.Text = dr["Nachname"].ToString();
                txtVorname.Text = dr["Vorname"].ToString();
                txtRaumNr.Text = dr["RaumNr"].ToString();
                MessageBox.Show("Person erfolgreich gelöscht!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnVorherigerSatz_Click(object sender, EventArgs e)
        {
            aktSatz--;
            if (aktSatz >= 0)
            {
                dr = dt.Rows[aktSatz];
                txtPersonalNr.Text = dr["PersonalNr"].ToString();
                txtNachname.Text = dr["Nachname"].ToString();
                txtVorname.Text = dr["Vorname"].ToString();
                txtRaumNr.Text = dr["RaumNr"].ToString();
            }
            else
            {
                aktSatz = 0;
                MessageBox.Show("Erster Satz erreicht!");
            }
        }
    }
}
