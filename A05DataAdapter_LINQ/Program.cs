using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;

namespace A05DataAdapter_LINQ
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
            //DataRow dr;
            da.Fill(dt);

            var query = from geraet in dt.AsEnumerable() //notwendig, da DataTable die Schnittstelle IEnumberable nicht unterstützt
                        select geraet; 
            foreach (var geraet in query)
            {
                Console.WriteLine("{0}, {1}, {2}", geraet.Field<string>("GeräteNr"), geraet.Field<string>("Name"),
                                                    geraet.Field<string>("GeräteTyp"));
            }

            //anonyme Typen
            Console.WriteLine("Rückgabe anonymer Typ");
            var query1 = from geraet in dt.AsEnumerable()
                         select new
                         {
                             //geraetenr = geraet.Field<string>("GeräteNr"),
                             //name = geraet.Field<string>("Name"),
                             //geraetetyp = geraet.Field<string>("GeräteTyp")
                             geraetenr=geraet["GeräteNr"],
                             name = geraet["Name"],
                             geraetetyp = geraet["GeräteTyp"]
                         };
            foreach (var geraet in query1)
            {

                Console.WriteLine("{0}, {1}, {2}", geraet.geraetenr, geraet.name,
                                                    geraet.geraetetyp);
            }
            Console.ReadLine();
         }
    }
}