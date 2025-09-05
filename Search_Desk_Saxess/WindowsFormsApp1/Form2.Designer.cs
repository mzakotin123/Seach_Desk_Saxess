namespace WindowsFormsApp1
{
    partial class Fm_Volltextsuche
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.bt_Volltextsuche = new System.Windows.Forms.Button();
            this.DG_Suchtext = new System.Windows.Forms.DataGridView();
            this.bt_schliessen = new System.Windows.Forms.Button();
            this.L_Volltextsuche = new System.Windows.Forms.Label();
            this.L_Ergebnis_Volltextsuche = new System.Windows.Forms.Label();
            this.TB_Spaltenname = new System.Windows.Forms.TextBox();
            this.DG_Ergebnis = new System.Windows.Forms.DataGridView();
            this.L_Ergebnis_SQL = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DG_Suchtext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DG_Ergebnis)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_Volltextsuche
            // 
            this.bt_Volltextsuche.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.bt_Volltextsuche.Location = new System.Drawing.Point(432, 71);
            this.bt_Volltextsuche.Name = "bt_Volltextsuche";
            this.bt_Volltextsuche.Size = new System.Drawing.Size(263, 36);
            this.bt_Volltextsuche.TabIndex = 29;
            this.bt_Volltextsuche.Text = "Volltextsuche nach betroffenen Tabellen ausführen";
            this.bt_Volltextsuche.UseVisualStyleBackColor = true;
            this.bt_Volltextsuche.Click += new System.EventHandler(this.bt_Volltextsuche_Click);
            // 
            // DG_Suchtext
            // 
            this.DG_Suchtext.AllowUserToAddRows = false;
            this.DG_Suchtext.AllowUserToDeleteRows = false;
            this.DG_Suchtext.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG_Suchtext.Location = new System.Drawing.Point(25, 113);
            this.DG_Suchtext.Name = "DG_Suchtext";
            this.DG_Suchtext.ReadOnly = true;
            this.DG_Suchtext.Size = new System.Drawing.Size(670, 213);
            this.DG_Suchtext.TabIndex = 42;
            // 
            // bt_schliessen
            // 
            this.bt_schliessen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.bt_schliessen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.bt_schliessen.Location = new System.Drawing.Point(25, 607);
            this.bt_schliessen.Name = "bt_schliessen";
            this.bt_schliessen.Size = new System.Drawing.Size(670, 52);
            this.bt_schliessen.TabIndex = 43;
            this.bt_schliessen.Text = "Programmfenster schließen";
            this.bt_schliessen.UseVisualStyleBackColor = true;
            this.bt_schliessen.Click += new System.EventHandler(this.bt_schliessen_Click);
            // 
            // L_Volltextsuche
            // 
            this.L_Volltextsuche.AutoSize = true;
            this.L_Volltextsuche.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.L_Volltextsuche.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Volltextsuche.Location = new System.Drawing.Point(22, 33);
            this.L_Volltextsuche.Name = "L_Volltextsuche";
            this.L_Volltextsuche.Size = new System.Drawing.Size(115, 13);
            this.L_Volltextsuche.TabIndex = 47;
            this.L_Volltextsuche.Text = "SQL-Volltextsuche:";
            // 
            // L_Ergebnis_Volltextsuche
            // 
            this.L_Ergebnis_Volltextsuche.AutoSize = true;
            this.L_Ergebnis_Volltextsuche.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.L_Ergebnis_Volltextsuche.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Ergebnis_Volltextsuche.Location = new System.Drawing.Point(22, 97);
            this.L_Ergebnis_Volltextsuche.Name = "L_Ergebnis_Volltextsuche";
            this.L_Ergebnis_Volltextsuche.Size = new System.Drawing.Size(162, 13);
            this.L_Ergebnis_Volltextsuche.TabIndex = 48;
            this.L_Ergebnis_Volltextsuche.Text = "Ergebnis der Volltextsuche:";
            // 
            // TB_Spaltenname
            // 
            this.TB_Spaltenname.Location = new System.Drawing.Point(25, 49);
            this.TB_Spaltenname.Name = "TB_Spaltenname";
            this.TB_Spaltenname.Size = new System.Drawing.Size(205, 20);
            this.TB_Spaltenname.TabIndex = 49;
            // 
            // DG_Ergebnis
            // 
            this.DG_Ergebnis.AllowUserToAddRows = false;
            this.DG_Ergebnis.AllowUserToDeleteRows = false;
            this.DG_Ergebnis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG_Ergebnis.Location = new System.Drawing.Point(25, 388);
            this.DG_Ergebnis.Name = "DG_Ergebnis";
            this.DG_Ergebnis.ReadOnly = true;
            this.DG_Ergebnis.Size = new System.Drawing.Size(670, 213);
            this.DG_Ergebnis.TabIndex = 50;
            // 
            // L_Ergebnis_SQL
            // 
            this.L_Ergebnis_SQL.AutoSize = true;
            this.L_Ergebnis_SQL.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.L_Ergebnis_SQL.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.L_Ergebnis_SQL.Location = new System.Drawing.Point(22, 372);
            this.L_Ergebnis_SQL.Name = "L_Ergebnis_SQL";
            this.L_Ergebnis_SQL.Size = new System.Drawing.Size(91, 13);
            this.L_Ergebnis_SQL.TabIndex = 51;
            this.L_Ergebnis_SQL.Text = "SQL_Ergebnis:";
            // 
            // Fm_Volltextsuche
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(719, 671);
            this.Controls.Add(this.L_Ergebnis_SQL);
            this.Controls.Add(this.DG_Ergebnis);
            this.Controls.Add(this.TB_Spaltenname);
            this.Controls.Add(this.L_Ergebnis_Volltextsuche);
            this.Controls.Add(this.L_Volltextsuche);
            this.Controls.Add(this.DG_Suchtext);
            this.Controls.Add(this.bt_schliessen);
            this.Controls.Add(this.bt_Volltextsuche);
            this.Name = "Fm_Volltextsuche";
            this.Text = "SQL-Volltextsuche nach den MSSQL-Tabellen mit den gesuchten Daten";
            this.Load += new System.EventHandler(this.Fm_Volltextsuche_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DG_Suchtext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DG_Ergebnis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button bt_Volltextsuche;
        private System.Windows.Forms.DataGridView DG_Suchtext;
        private System.Windows.Forms.Button bt_schliessen;
        private System.Windows.Forms.Label L_Volltextsuche;
        private System.Windows.Forms.Label L_Ergebnis_Volltextsuche;
        private System.Windows.Forms.TextBox TB_Spaltenname;
        private System.Windows.Forms.DataGridView DG_Ergebnis;
        private System.Windows.Forms.Label L_Ergebnis_SQL;
    }
}