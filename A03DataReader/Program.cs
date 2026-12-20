using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;

namespace A03DataReader
{
    class Program
    {
        static void Main(string[] args)
        {
            string constr;
            OleDbDataReader dr;
            using (OleDbConnection con = new OleDbConnection())
            {
                constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
                con.ConnectionString = constr;
                try
                {
                    con.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.CommandText = "select PersonalNr, Vorname, Nachname from tAngestellte";
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Console.WriteLine("{0}, {1}, {2}", dr["PersonalNr"], dr["Vorname"], dr["Nachname"]);
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
                Console.ReadLine();
            }
        }
    }
}