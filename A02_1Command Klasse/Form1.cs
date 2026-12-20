using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A02_1Command_Klasse
{
    public partial class Form1 : Form
    {
        OleDbParameter p;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string constr;
            int erg;
            string constrFromSettings = Properties.Settings.Default.DB;
            using (OleDbConnection con = new OleDbConnection())
            {
                //constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
                constr = constrFromSettings;
                con.ConnectionString=constr;
                try
                {
                    lblErg.Text = "";
                    con.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    //if (txtEingabe.Text != "") cmd.CommandText = "select count(*) from tRäume where raumnr like '" + txtEingabe.Text + "'";
                    //else cmd.CommandText = "select count(*) from tRäume";

                    if (txtEingabe.Text != "")
                    {
                        cmd.CommandText = "select count(*) from tRäume where raumnr like ?";
                        p = new OleDbParameter("p1", OleDbType.VarChar, 10);
                        p.Value = txtEingabe.Text;
                        cmd.Parameters.Add(p);
                    }
                    else cmd.CommandText = "select count(*) from tRäume";
                  
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    erg = (int) cmd.ExecuteScalar();
                    lblErg.Text = erg.ToString();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}