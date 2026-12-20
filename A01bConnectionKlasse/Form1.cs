using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A01aConnectionKlasse
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string constr;
            lblz1.Text = "";
            lblz2.Text = "";
            using (OleDbConnection con = new OleDbConnection())
            {
                if (con.State == ConnectionState.Open) con.Close();
                if (con.State == ConnectionState.Closed)
                {
                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        constr = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=" + openFileDialog1.FileName;
                        //constr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\HTL\\Lehrstoff\\4INFI\\6 ADO.NET\\Raumverwaltung.mdb";
                        con.ConnectionString = constr;
                        try
                        {
                            con.Open();
                            MessageBox.Show("Verbindung ist " + con.State.ToString());
                            con.Close();
                            MessageBox.Show("Verbindung ist " + con.State.ToString());
                        }
                        catch (Exception ex)
                        {
                            lblz1.Text = "Verbindung konnte nicht geöffnet werden!";
                            lblz2.Text = ex.ToString();
                        }
                    }
                }
            }
        }
    }
}