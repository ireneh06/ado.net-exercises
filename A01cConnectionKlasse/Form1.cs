using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Configuration;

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
                lstBox.Items.Add(con.State.ToString());
                if (con.State == ConnectionState.Closed)
                {
                    constr = ConfigurationManager.ConnectionStrings["conStr"].ConnectionString;
                    con.ConnectionString = constr;
                    try
                    {
                        con.Open();
                        lstBox.Items.Add(con.State.ToString());
                       
                    }
                    catch (Exception ex)
                    {
                        lblz1.Text = "Verbindung konnte nicht geöffnet werden!";
                        lblz2.Text = ex.ToString();
                    }
                    finally
                    {
                        con.Close();
                        lstBox.Items.Add(con.State.ToString());
                    }
                 }
            }
        }
    }
}