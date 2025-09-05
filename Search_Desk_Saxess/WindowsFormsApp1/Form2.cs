using System;                       //größtenteils automatisch generierte Bibliotheken (Data.SqlClient manuell eingegeben)
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Fm_Volltextsuche : Form
    {
        public Fm_Volltextsuche()
        {
            InitializeComponent();
        }

        private void Fm_Volltextsuche_Load(object sender, EventArgs e)
        {
          //passende Höhe und Breite festlegen
            Height = 710;
            Width = 735;

          //Fenster möglichst oben links positionieren
            Top = 10;
            Left = 10;
        }

        private void bt_Volltextsuche_Click(object sender, EventArgs e)
        {
            string connetionString = //Verbindungszeichenfolge für den SQL-Server
                @"Data Source=w10;Initial Catalog=OCT;Integrated Security=True";

            SqlConnection con = new SqlConnection(connetionString); //SQL-Serververbindung durch Verbindungszeichenfolge


          //SQL-Abfrage zur Volltextsuche bishin zum Ausgabebefehl
            string query = "BEGIN\r\nDECLARE @SearchStr nvarchar(100) = '1035'\r\n" +
                           "DECLARE @Results TABLE (ColumnName nvarchar(370), ColumnValue nvarchar(3630))\r\n " +
                           "\r\nSET NOCOUNT ON\r\n \r\n" +
                           "DECLARE @TableName nvarchar(256), @ColumnName nvarchar(128), @SearchStr2 nvarchar(110)\r\n" +
                           "SET @TableName = ''\r\nSET @SearchStr2 = QUOTENAME('%' + @SearchStr + '%','''')\r\n \r\n" +
                           "WHILE @TableName IS NOT NULL\r\n \r\n" + "BEGIN\r\nSET @ColumnName = ''\r\nSET @TableName =\r\n" +
                           "(\r\nSELECT MIN(QUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME))\r\n" +
                           "FROM INFORMATION_SCHEMA.TABLES\r\n" + "WHERE TABLE_TYPE = 'BASE TABLE'\r\n" +
                           "AND QUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME) > @TableName\r\n" +
                           "AND OBJECTPROPERTY(\r\nOBJECT_ID(\r\nQUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME)\r\n" +
                           "), 'IsMSShipped'\r\n) = 0\r\n)\r\n \r\n" +
                           "WHILE (@TableName IS NOT NULL) AND (@ColumnName IS NOT NULL)\r\n \r\nBEGIN\r\n" +
                           "SET @ColumnName =\r\n(\r\nSELECT MIN(QUOTENAME(COLUMN_NAME))\r\n" +
                           "FROM INFORMATION_SCHEMA.COLUMNS\r\n" + "WHERE TABLE_SCHEMA = PARSENAME(@TableName, 2)\r\n" +
                           "AND TABLE_NAME = PARSENAME(@TableName, 1)\r\n" +
                           "AND DATA_TYPE IN ('char', 'varchar', 'nchar', 'nvarchar', 'int', 'decimal')\r\n" +
                           "AND COLUMN_NAME = '" + TB_Spaltenname.Text + "'\r\n" +
                           "AND QUOTENAME(COLUMN_NAME) > @ColumnName\r\n)\r\n \r\nIF @ColumnName IS NOT NULL\r\n \r\n" +
                           "BEGIN\r\nINSERT INTO @Results\r\n" +
                           "EXEC\r\n(\r\n'SELECT ''' + @TableName + '.' + @ColumnName + ''', LEFT(' + @ColumnName + ', 3630)\r\n" +
                           "FROM ' + @TableName + ' (NOLOCK) ' +\r\n" +
                           "' WHERE ' + @ColumnName + ' LIKE ' + @SearchStr2\r\n)\r\nEND\r\nEND\r\nEND\r\n \r\n";

          //Volltextsuche nach den Tabellen, wo alle Spalten mit den gesuchten Daten enthalten sind
            string suche = "SELECT DISTINCT ColumnName FROM @Results\r\nEND";
          
          //Suche nach den Spalten mit den gesuchten Daten als Ergebnis
            string ergebnis = "SELECT Bezeichnung FROM wawi.artikel\r\nEND";

            try  //Versuch durchführen
            {
                con.Open(); //SQL-Verbindung aktivieren

                SqlDataAdapter da_suche = new SqlDataAdapter((query+suche), con);   //SQL-Datenadapter für Volltextsuche festlegen
                DataTable tabellenListe = new DataTable();  //Datentabelle für die Liste der gesuchten Tabellen festlegen
                da_suche.Fill(tabellenListe);               //Datentabelle mit dem Inhalt des SQL-Datenadapters füllen
                DG_Suchtext.DataSource = tabellenListe;     //deklarierte Datentabelle als Datenquelle des Datengitters DG_Suchtext

                SqlDataAdapter da_ergebnis = new SqlDataAdapter((query+ergebnis), con); //SQL-Datenadapter fürs Ergebnis festlegen
                DataTable SQL_ergebnis = new DataTable();   //Datentabelle für die Liste der gesuchten Tabellen festlegen
                da_ergebnis.Fill(SQL_ergebnis);             //Datentabelle mit dem Inhalt des SQL-Datenadapters füllen
                DG_Ergebnis.DataSource = SQL_ergebnis;      //deklarierte Datentabelle als Datenquelle des Datengitters DG_Ergebnis
            }

            catch (Exception ex)    //Abfangen bei einer Ausnahme
            {
              //Hinweisfenster mitsamt Nachricht zum Grund für die Ausnahmebedingung als Fehlermeldung
                MessageBox.Show("Bitte eine gültige SQL-Abfrage eingeben!\n\n" + ex.Message);
            }

            finally //schlussendlich
            {
                con.Close();   //SQL-Verbindung deaktivieren
            }

        }

        private void bt_schliessen_Click(object sender, EventArgs e)
        {
            string connectionString =   //Verbindungszeichenfolge für den SQL-Server
                @"Data Source=w10;Initial Catalog=OCT;Integrated Security=True";

            SqlConnection con = new SqlConnection(connectionString);    //SQL-Serververbindung durch Verbindungszeichenfolge

            con.Close();    //SQL-Verbindung deaktivieren (falls noch aktiviert)

            this.Close();   //zweites Formular schließen
        }
    }
}
