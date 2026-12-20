using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace A01aConnectionKlasse
{
    public partial class Form1 : Form
    {
        OleDbConnection con;
        //SqlConnection con;

        public Form1()
        {
            InitializeComponent();
            con = new OleDbConnection();
            //con = new SqlConnection();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string constr;
            lblz1.Text = "";
            lblz2.Text = "";
            if (con.State == ConnectionState.Open) con.Close();
            if (con.State == ConnectionState.Closed)
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    constr = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=" + openFileDialog1.FileName;
                    //constr = "Server=tcp:fur.database.windows.net,1433;Initial Catalog=furDB;Persist Security Info=False;User ID=fur;Password=Fu100465$;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                    //constr = "Server=DESKTOP-UM401QS; Initial Catalog = furDB;Integrated Security=True;Connect Timeout=30;";
                    con.ConnectionString = constr;
                    try
                    {
                        con.Open();
                        MessageBox.Show("Verbindung ist " + con.State.ToString());
                    }
                    catch (Exception ex)
                    {
                        lblz1.Text = "Verbindung konnte nicht geöffnet werden!";
                        lblz2.Text = ex.ToString();
                    }
                    finally
                    {
                        con.Close();
                        MessageBox.Show("Verbindung ist " + con.State.ToString());
                    }
                }
            }
        }
    }
}