namespace WindowsFormsApp1
{
    partial class Fm_ServerVerbindung
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.Check_Kennwort = new System.Windows.Forms.CheckBox();
            this.bt_abbrechen = new System.Windows.Forms.Button();
            this.bt_verbinden = new System.Windows.Forms.Button();
            this.TB_Kennwort = new System.Windows.Forms.TextBox();
            this.L_Kennwort = new System.Windows.Forms.Label();
            this.CB_Benutzername = new System.Windows.Forms.ComboBox();
            this.L_Benutzername = new System.Windows.Forms.Label();
            this.CB_Authentifizierung = new System.Windows.Forms.ComboBox();
            this.L_Authentifizierung = new System.Windows.Forms.Label();
            this.L_Servername = new System.Windows.Forms.Label();
            this.L_MSSQL_Server = new System.Windows.Forms.Label();
            this.L_Warnung_Tastensperre = new System.Windows.Forms.Label();
            this.TB_Servername = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Check_Kennwort
            // 
            this.Check_Kennwort.AutoSize = true;
            this.Check_Kennwort.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Check_Kennwort.Location = new System.Drawing.Point(148, 181);
            this.Check_Kennwort.Name = "Check_Kennwort";
            this.Check_Kennwort.Size = new System.Drawing.Size(117, 17);
            this.Check_Kennwort.TabIndex = 39;
            this.Check_Kennwort.Text = "Kennwort anzeigen";
            this.Check_Kennwort.UseVisualStyleBackColor = true;
            this.Check_Kennwort.CheckedChanged += new System.EventHandler(this.Check_Kennwort_CheckedChanged);
            // 
            // bt_abbrechen
            // 
            this.bt_abbrechen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.bt_abbrechen.Location = new System.Drawing.Point(291, 204);
            this.bt_abbrechen.Name = "bt_abbrechen";
            this.bt_abbrechen.Size = new System.Drawing.Size(142, 23);
            this.bt_abbrechen.TabIndex = 37;
            this.bt_abbrechen.Text = "Abbrechen";
            this.bt_abbrechen.UseVisualStyleBackColor = true;
            this.bt_abbrechen.Click += new System.EventHandler(this.bt_abbrechen_Click);
            // 
            // bt_verbinden
            // 
            this.bt_verbinden.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.bt_verbinden.Location = new System.Drawing.Point(148, 204);
            this.bt_verbinden.Name = "bt_verbinden";
            this.bt_verbinden.Size = new System.Drawing.Size(137, 23);
            this.bt_verbinden.TabIndex = 36;
            this.bt_verbinden.Text = "Verbinden";
            this.bt_verbinden.UseVisualStyleBackColor = true;
            this.bt_verbinden.Click += new System.EventHandler(this.bt_verbinden_Click);
            // 
            // TB_Kennwort
            // 
            this.TB_Kennwort.Location = new System.Drawing.Point(148, 155);
            this.TB_Kennwort.Name = "TB_Kennwort";
            this.TB_Kennwort.Size = new System.Drawing.Size(285, 20);
            this.TB_Kennwort.TabIndex = 35;
            this.TB_Kennwort.TextChanged += new System.EventHandler(this.TB_Kennwort_TextChanged);
            // 
            // L_Kennwort
            // 
            this.L_Kennwort.AutoSize = true;
            this.L_Kennwort.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Kennwort.Location = new System.Drawing.Point(38, 158);
            this.L_Kennwort.Name = "L_Kennwort";
            this.L_Kennwort.Size = new System.Drawing.Size(55, 13);
            this.L_Kennwort.TabIndex = 34;
            this.L_Kennwort.Text = "Kennwort:";
            // 
            // CB_Benutzername
            // 
            this.CB_Benutzername.FormattingEnabled = true;
            this.CB_Benutzername.Items.AddRange(new object[] {
            "W10\\admin"});
            this.CB_Benutzername.Location = new System.Drawing.Point(148, 128);
            this.CB_Benutzername.Name = "CB_Benutzername";
            this.CB_Benutzername.Size = new System.Drawing.Size(285, 21);
            this.CB_Benutzername.TabIndex = 33;
            // 
            // L_Benutzername
            // 
            this.L_Benutzername.AutoSize = true;
            this.L_Benutzername.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Benutzername.Location = new System.Drawing.Point(38, 131);
            this.L_Benutzername.Name = "L_Benutzername";
            this.L_Benutzername.Size = new System.Drawing.Size(78, 13);
            this.L_Benutzername.TabIndex = 32;
            this.L_Benutzername.Text = "Benutzername:";
            // 
            // CB_Authentifizierung
            // 
            this.CB_Authentifizierung.FormattingEnabled = true;
            this.CB_Authentifizierung.Items.AddRange(new object[] {
            "Windows-Authentifizierung",
            "SQL-Server-Authentifizierung"});
            this.CB_Authentifizierung.Location = new System.Drawing.Point(132, 79);
            this.CB_Authentifizierung.Name = "CB_Authentifizierung";
            this.CB_Authentifizierung.Size = new System.Drawing.Size(301, 21);
            this.CB_Authentifizierung.TabIndex = 31;
            this.CB_Authentifizierung.SelectedIndexChanged += new System.EventHandler(this.CB_Authentifizierung_SelectedIndexChanged);
            this.CB_Authentifizierung.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CB_Authentifizierung_KeyPress);
            // 
            // L_Authentifizierung
            // 
            this.L_Authentifizierung.AutoSize = true;
            this.L_Authentifizierung.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Authentifizierung.Location = new System.Drawing.Point(10, 82);
            this.L_Authentifizierung.Name = "L_Authentifizierung";
            this.L_Authentifizierung.Size = new System.Drawing.Size(88, 13);
            this.L_Authentifizierung.TabIndex = 30;
            this.L_Authentifizierung.Text = "Authentifizierung:";
            // 
            // L_Servername
            // 
            this.L_Servername.AutoSize = true;
            this.L_Servername.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Servername.Location = new System.Drawing.Point(10, 56);
            this.L_Servername.Name = "L_Servername";
            this.L_Servername.Size = new System.Drawing.Size(67, 13);
            this.L_Servername.TabIndex = 29;
            this.L_Servername.Text = "Servername:";
            // 
            // L_MSSQL_Server
            // 
            this.L_MSSQL_Server.AutoSize = true;
            this.L_MSSQL_Server.Font = new System.Drawing.Font("Arial", 15.75F);
            this.L_MSSQL_Server.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_MSSQL_Server.Location = new System.Drawing.Point(128, 15);
            this.L_MSSQL_Server.Name = "L_MSSQL_Server";
            this.L_MSSQL_Server.Size = new System.Drawing.Size(120, 24);
            this.L_MSSQL_Server.TabIndex = 28;
            this.L_MSSQL_Server.Text = "SQL Server";
            // 
            // L_Warnung_Tastensperre
            // 
            this.L_Warnung_Tastensperre.AutoSize = true;
            this.L_Warnung_Tastensperre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_Warnung_Tastensperre.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Warnung_Tastensperre.Location = new System.Drawing.Point(129, 103);
            this.L_Warnung_Tastensperre.Name = "L_Warnung_Tastensperre";
            this.L_Warnung_Tastensperre.Size = new System.Drawing.Size(310, 13);
            this.L_Warnung_Tastensperre.TabIndex = 40;
            this.L_Warnung_Tastensperre.Text = "Hier keine Tastatureingabe möglich, nur Auswahl von Einträgen!";
            // 
            // TB_Servername
            // 
            this.TB_Servername.Location = new System.Drawing.Point(132, 53);
            this.TB_Servername.Name = "TB_Servername";
            this.TB_Servername.Size = new System.Drawing.Size(301, 20);
            this.TB_Servername.TabIndex = 38;
            // 
            // Fm_ServerVerbindung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 241);
            this.Controls.Add(this.L_Warnung_Tastensperre);
            this.Controls.Add(this.Check_Kennwort);
            this.Controls.Add(this.TB_Servername);
            this.Controls.Add(this.bt_abbrechen);
            this.Controls.Add(this.bt_verbinden);
            this.Controls.Add(this.TB_Kennwort);
            this.Controls.Add(this.L_Kennwort);
            this.Controls.Add(this.CB_Benutzername);
            this.Controls.Add(this.L_Benutzername);
            this.Controls.Add(this.CB_Authentifizierung);
            this.Controls.Add(this.L_Authentifizierung);
            this.Controls.Add(this.L_Servername);
            this.Controls.Add(this.L_MSSQL_Server);
            this.Name = "Fm_ServerVerbindung";
            this.Text = "Verbindung mit Server herstellen";
            this.Load += new System.EventHandler(this.Fm_ServerVerbindung_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox Check_Kennwort;
        private System.Windows.Forms.Button bt_abbrechen;
        private System.Windows.Forms.Button bt_verbinden;
        private System.Windows.Forms.TextBox TB_Kennwort;
        private System.Windows.Forms.Label L_Kennwort;
        private System.Windows.Forms.ComboBox CB_Benutzername;
        private System.Windows.Forms.Label L_Benutzername;
        private System.Windows.Forms.ComboBox CB_Authentifizierung;
        private System.Windows.Forms.Label L_Authentifizierung;
        private System.Windows.Forms.Label L_Servername;
        private System.Windows.Forms.Label L_MSSQL_Server;
        private System.Windows.Forms.Label L_Warnung_Tastensperre;
        private System.Windows.Forms.TextBox TB_Servername;
    }
}

