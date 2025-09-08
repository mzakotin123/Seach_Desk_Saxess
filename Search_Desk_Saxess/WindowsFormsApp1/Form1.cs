using System;                       //größtenteils automatisch generierte Bibliotheken (Data.SqlClient manuell eingegeben)
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Fm_ServerVerbindung : Form
    {
        public Fm_ServerVerbindung()
        {
            InitializeComponent();
        }

        private void deaktivieren()
        {
          //Angaben zu Benutzername und Kennwort deaktivieren
            L_Benutzername.Enabled = false;
            CB_Benutzername.Enabled = false;
            L_Kennwort.Enabled = false;
            TB_Kennwort.Enabled = false;
            Check_Kennwort.Enabled = false;
            TB_Kennwort.Clear();
        }

        private void Fm_ServerVerbindung_Load(object sender, EventArgs e)
        {
          //passende Höhe und Breite festlegen
            Height = 280;
            Width = 460;

          //Fenster möglichst oben links positionieren
            Top = 10;
            Left = 10;

          //Windows-Authentifizierung als ersten Eintrag im Kombinationsfeld für die Authentifizierung anzeigen
            CB_Authentifizierung.SelectedIndex = 0; //0 -> erster Eintrag

          //Angaben zu Benutzername und Kennwort deaktivieren
            deaktivieren();

          //im Kombinationsfeld für den Benutzernamen trotz Deaktivierung ersten Eintrag anzeigen
            CB_Benutzername.SelectedIndex = 0;

          //Kennwortanzeige aktivieren
            Check_Kennwort.Checked = false;

          //Passwortzeichensystem aktivieren
            TB_Kennwort.UseSystemPasswordChar = true;
        }

        private void aktivieren()
        {
          //Angaben zu Benutzername und Kennwort deaktivieren
            L_Benutzername.Enabled = true;
            CB_Benutzername.Enabled = true;
            L_Kennwort.Enabled = true;
            TB_Kennwort.Enabled = true;
            TB_Kennwort.Clear();
        }

        private void CB_Authentifizierung_KeyPress(object sender, KeyPressEventArgs e)
        {
          //gesamte Tastatur wärend der Bearbeitung des Authentifizierungs-Kombinationsfeldes sperren,
          //nur Auswahl von Einträgen, um einen möglichen Programmabsturz zu verhindern
            e.Handled = true;
        }

        private void CB_Authentifizierung_SelectedIndexChanged(object sender, EventArgs e)
        {
          //mehrseitige Switch-Case-Auswahl der Einträge im Kombinationsfeld für die Authentifizierung  
            switch (CB_Authentifizierung.SelectedIndex)
            {
              //erster Eintrag: Windows-Authentifizierung -> Angaben zu Benutzername und Kennwort deaktivieren
                case 0: deaktivieren();                                         break;

              //zweiter Eintrag: SQL-Server-Authentifizierung -> Angaben zu Benutzername und Kennwort aktivieren
                case 1: aktivieren();                                           break;

              //sonst
                default: MessageBox.Show("Ungültige Authentifizierungsform!");  break; //break = Anweisung beenden
            }
        }

        private void TB_Kennwort_TextChanged(object sender, EventArgs e)    //Verhalten beim Verwenden des Passwortfeldes
        { 
          //wenn Passwortfeld nicht leer, ! -> Nicht-Operator (engl.: NOT)
            if (TB_Kennwort.Text != "")
            {
                Check_Kennwort.Enabled = true;  //Checkbox aktivieren
            }

            else //Verhalten beim leeren Passwortfeld
            {
                if (Check_Kennwort.Checked == true) //wenn Häkchen gesetzt (Passwortwortanzeige aktiviert)
                {
                    Check_Kennwort.Checked = false; //Häckchen entfernen (Passwortanzeige deaktivieren) 
                }

                Check_Kennwort.Enabled = false;     //Checkbox deaktivieren
                TB_Kennwort.UseSystemPasswordChar = true;   //Passwortzeichensystem aktivieren
            }
        }

        private void Check_Kennwort_CheckedChanged(object sender, EventArgs e)
        {
            if (TB_Kennwort.Enabled == true && TB_Kennwort.Text != "" &&
                Check_Kennwort.Enabled == true) //wenn Passworteingabe und Passwortanzeige-Häkchen aktiviert und nicht leer
            {              
                if (Check_Kennwort.Checked == false)    //wenn Passwortanzeige-Häkchen nicht gesetzt
                {
                    TB_Kennwort.UseSystemPasswordChar = true;   //Passwortzeichensystem aktivieren
                }

                else
                {
                    TB_Kennwort.UseSystemPasswordChar = false;  //Passwortzeichensystem deaktivieren
                }
            }
        }

        private void MSSQL_Server_Verbindung()  //selsbt deklarierte Methode zur MSSQL-Serververbindung
        {
            string connetionString = //Verbindungszeichenfolge für den SQL-Server   
                   @"Data Source=w10;Initial Catalog=OCT;Integrated Security=True";

            SqlConnection con = new SqlConnection(connetionString);   //SQL-Serververbindung durch Verbindungszeichenfolge

            try //Versuch durchführen
            {
                con.Open();    //SQL-Verbindung aktivieren

                Fm_Volltextsuche form2 = new Fm_Volltextsuche(); //zweites Formular deklarieren
                form2.Show();   //zweites Formular anzeigen und verwenden, erstes Formular im Hintergrund
            }

            catch (Exception ex)    //Abfangen bei einer Ausnahme
            {
              //Hinweisfenster mitsamt Nachricht zum Grund für die Ausnahmebedingung als Fehlermeldung
                MessageBox.Show("Fehler bei der MSSQL-Verbindung!\n\n" + ex.Message);
                con.Close();   //SQL-Verbindung deaktivieren

            }

            finally //schlussendlich
            {
                TB_Servername.Clear();  //Eingabefeld für den Servernamen leeren
                TB_Kennwort.Clear();    //Eingabefeld fürs Passwort leeren
                Check_Kennwort.Enabled = false; //Checkbox zur Passwortanzeige deaktivieren
                TB_Kennwort.UseSystemPasswordChar = true;   //Passwortzeichensystem aktivieren
            }
        }

        private void bt_verbinden_Click(object sender, EventArgs e)
        {
            if (TB_Servername.Text == @"w10" || TB_Servername.Text == @"w10\sql2017" || TB_Servername.Text == @"w10\sql2019" ||
                TB_Servername.Text == @"W10" || TB_Servername.Text == @"W10\SQL2017" || TB_Servername.Text == @"W10\SQL2019")
            { //wenn richtiger Servername (alle Buchstaben entweder nur in Groß- oder nur in Kleinschreibung)

                if (CB_Authentifizierung.SelectedIndex == 0)    //wenn Windows-Authentifizierung ausgewählt (nur Servername)
                {
                    MSSQL_Server_Verbindung();
                }

                else if (CB_Authentifizierung.SelectedIndex == 1)   //wenn SQL-Server-Authentifizierung ausgewählt
                {
                    if (CB_Benutzername.Text != "" && TB_Kennwort.Text != "" &&
                        TB_Kennwort.Text.Length >= 6 && TB_Kennwort.Text.Length <= 15 &&
                        TB_Kennwort.Text == @"De1§Fg2$")    //Benutzername und Passwort (aus 6 bis 15 Zeichen) eingetragen,
                      //Passwort aus Groß- und Kleinbuchstaben, Zahlen und Sonderzeichen
                      
                      /*Die Saxess Software GmbH verwendete ein kurzes, einfaches Passwort, 
                        welches nicht alle möglichen Arten von Zeichen enthielt und damit nach den jetzigen Richtlinien in der IT 
                        bzgl. Datensicherheit als unsicher gilt. Das Passwort De1§Fg2$, welches ich mir dafür
                        ausgedacht habe, wäre da besser geeignet. 
                        Selbst wenn bei Saxess dieses Passwort verwendet werden könnte und funktionieren würde, würde der Zugriff auf die 
                        Daten und auf das zweite Fenster innerhalb dieser Anwendung nur vom Unternehmen aus möglich, da man außerhalb 
                        von Saxess zum dortigen MSSQL-Server keinen Zugang bzw. Zugriff hat. */
                    {                                       
                        MSSQL_Server_Verbindung();
                    }

                    else MessageBox.Show("Benutzername und/oder Kennwort sind ungültig!"); //Hinweisfenster mit Fehlermeldung
                }
            }
            else MessageBox.Show("Ungültige Serverdaten!"); //Hinweisfenster mit Fehlermeldung
        }

        private void bt_abbrechen_Click(object sender, EventArgs e)
        {
            string connectionString = /*Verbindungszeichenfolge für den SQL-Server*/
                @"Data Source=w10;Initial Catalog=OCT;Integrated Security=True";

            SqlConnection con = new SqlConnection(connectionString); //SQL-Serververbindung durch Verbindungszeichenfolge

            con.Close();   //SQL-Verbindung deaktivieren (falls noch aktiviert)

            this.Close();   //erstes Formular und somit auch die gesamte Anwendung schließen
        }
    }
}

