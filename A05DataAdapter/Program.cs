using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;

namespace A05DataAdapter
{
    class Program
    {
        static void Main(string[] args)
        {
            string constr;
            OleDbConnection con;
            OleDbDataAdapter da;
            OleDbCommand cmd = new OleDbCommand();
            con = new OleDbConnection();
            constr = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=Raumverwaltung.mdb";
            con.ConnectionString = constr;
            cmd.CommandText = "select GeräteNr, Name, GeräteTyp from tGeräte order by 1";
            cmd.CommandType = CommandType.Text;
            cmd.Connection = con;
            da = new OleDbDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            DataRow dr;
            da.Fill(dt);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dr = dt.Rows[i];
                Console.WriteLine("{0}, {1}, {2}", dr["GeräteNr"], dr["Name"], dr["GeräteTyp"]);
            }
            Console.ReadLine();
        }
    }
}