using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace A04aDataReader
{
    public partial class Form1 : Form
    {
        OleDbConnection connectionObject;
        OleDbCommand cmdGeraeteTypCombobox;
        OleDbCommand cmdListBox;
        OleDbParameter cmdParameter;
        OleDbDataReader dataReaderObject;

        public Form1()
        {
            InitializeComponent();
            cmdGeraeteTypCombobox = new OleDbCommand();
            cmdGeraeteTypCombobox.CommandText = "select distinct GeräteTyp as gt from tGeräte order by 1";
            cmdGeraeteTypCombobox.CommandType = CommandType.Text;
            cmdListBox = new OleDbCommand();
            cmdListBox.CommandType = CommandType.Text;
            cmdListBox.CommandText = "select Name, Gerätetyp, verantwortlicher from tGeräte where Gerätetyp like ? order by 1";
            cmdParameter = new OleDbParameter("p1", OleDbType.VarChar, 10);
            cmdListBox.Parameters.Add(cmdParameter);
            connectionObject = new OleDbConnection();
            cmdListBox.Connection = connectionObject;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string constr;
            OleDbDataReader dr;
           
            constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
            connectionObject.ConnectionString = constr;
            try
            {
                connectionObject.Open();
                cmdGeraeteTypCombobox.Connection = connectionObject;
                dr = cmdGeraeteTypCombobox.ExecuteReader();
                cmbGTyp.Items.Add("<alle>");
                while (dr.Read())
                {
                    cmbGTyp.Items.Add(dr["gt"]);
                }
                connectionObject.Close();
                cmbGTyp.SelectedIndex=0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbGTyp_SelectedIndexChanged(object sender, EventArgs e)
        {  
            string zeile;
            cmdParameter.Value = "%";
            if (cmbGTyp.SelectedIndex != 0) cmdParameter.Value = cmbGTyp.SelectedItem.ToString();
            connectionObject.Open();
            dataReaderObject = cmdListBox.ExecuteReader();
            lstboxGeraete.Items.Clear();
            while (dataReaderObject.Read())
            {
                zeile = dataReaderObject[0] + " " + dataReaderObject["Gerätetyp"] + " " + dataReaderObject["verantwortlicher"];
                lstboxGeraete.Items.Add(zeile);
            }
            dataReaderObject.Close();
            connectionObject.Close();
        }

        private void lstboxGeraete_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show(lstboxGeraete.Items.Count.ToString());
        }
    }
}
