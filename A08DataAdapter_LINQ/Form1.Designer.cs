namespace A08DataAdapter_LINQ
{
    partial class Form1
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
            this.txtPersonalNr = new System.Windows.Forms.TextBox();
            this.txtNachname = new System.Windows.Forms.TextBox();
            this.txtVorname = new System.Windows.Forms.TextBox();
            this.txtRaumNr = new System.Windows.Forms.TextBox();
            this.btnNaechsterSatz = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnEinfügen = new System.Windows.Forms.Button();
            this.btnÄndern = new System.Windows.Forms.Button();
            this.btnLöschen = new System.Windows.Forms.Button();
            this.btnVorherigerSatz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtPersonalNr
            // 
            this.txtPersonalNr.Location = new System.Drawing.Point(129, 35);
            this.txtPersonalNr.Name = "txtPersonalNr";
            this.txtPersonalNr.Size = new System.Drawing.Size(100, 20);
            this.txtPersonalNr.TabIndex = 0;
            // 
            // txtNachname
            // 
            this.txtNachname.Location = new System.Drawing.Point(129, 61);
            this.txtNachname.Name = "txtNachname";
            this.txtNachname.Size = new System.Drawing.Size(100, 20);
            this.txtNachname.TabIndex = 1;
            // 
            // txtVorname
            // 
            this.txtVorname.Location = new System.Drawing.Point(129, 87);
            this.txtVorname.Name = "txtVorname";
            this.txtVorname.Size = new System.Drawing.Size(100, 20);
            this.txtVorname.TabIndex = 2;
            // 
            // txtRaumNr
            // 
            this.txtRaumNr.Location = new System.Drawing.Point(129, 113);
            this.txtRaumNr.Name = "txtRaumNr";
            this.txtRaumNr.Size = new System.Drawing.Size(100, 20);
            this.txtRaumNr.TabIndex = 3;
            // 
            // btnNaechsterSatz
            // 
            this.btnNaechsterSatz.Location = new System.Drawing.Point(267, 35);
            this.btnNaechsterSatz.Name = "btnNaechsterSatz";
            this.btnNaechsterSatz.Size = new System.Drawing.Size(101, 23);
            this.btnNaechsterSatz.TabIndex = 4;
            this.btnNaechsterSatz.Text = "Nächster Satz";
            this.btnNaechsterSatz.UseVisualStyleBackColor = true;
            this.btnNaechsterSatz.Click += new System.EventHandler(this.btnNaechsterSatz_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(47, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 23);
            this.label1.TabIndex = 5;
            this.label1.Text = "PersonalNr";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(47, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 23);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nachname";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(47, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 23);
            this.label3.TabIndex = 7;
            this.label3.Text = "Vorname";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(47, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 23);
            this.label4.TabIndex = 8;
            this.label4.Text = "RaumNr";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnEinfügen
            // 
            this.btnEinfügen.Location = new System.Drawing.Point(267, 87);
            this.btnEinfügen.Name = "btnEinfügen";
            this.btnEinfügen.Size = new System.Drawing.Size(101, 23);
            this.btnEinfügen.TabIndex = 9;
            this.btnEinfügen.Text = "Einfügen";
            this.btnEinfügen.UseVisualStyleBackColor = true;
            this.btnEinfügen.Click += new System.EventHandler(this.btnEinfügen_Click);
            // 
            // btnÄndern
            // 
            this.btnÄndern.Location = new System.Drawing.Point(267, 111);
            this.btnÄndern.Name = "btnÄndern";
            this.btnÄndern.Size = new System.Drawing.Size(101, 23);
            this.btnÄndern.TabIndex = 10;
            this.btnÄndern.Text = "Ändern";
            this.btnÄndern.UseVisualStyleBackColor = true;
            this.btnÄndern.Click += new System.EventHandler(this.btnÄndern_Click);
            // 
            // btnLöschen
            // 
            this.btnLöschen.Location = new System.Drawing.Point(267, 136);
            this.btnLöschen.Name = "btnLöschen";
            this.btnLöschen.Size = new System.Drawing.Size(101, 23);
            this.btnLöschen.TabIndex = 11;
            this.btnLöschen.Text = "Löschen";
            this.btnLöschen.UseVisualStyleBackColor = true;
            this.btnLöschen.Click += new System.EventHandler(this.btnLöschen_Click);
            // 
            // btnVorherigerSatz
            // 
            this.btnVorherigerSatz.Location = new System.Drawing.Point(267, 61);
            this.btnVorherigerSatz.Name = "btnVorherigerSatz";
            this.btnVorherigerSatz.Size = new System.Drawing.Size(101, 23);
            this.btnVorherigerSatz.TabIndex = 12;
            this.btnVorherigerSatz.Text = "Voriger Satz";
            this.btnVorherigerSatz.UseVisualStyleBackColor = true;
            this.btnVorherigerSatz.Click += new System.EventHandler(this.btnVorherigerSatz_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 177);
            this.Controls.Add(this.btnVorherigerSatz);
            this.Controls.Add(this.btnLöschen);
            this.Controls.Add(this.btnÄndern);
            this.Controls.Add(this.btnEinfügen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnNaechsterSatz);
            this.Controls.Add(this.txtRaumNr);
            this.Controls.Add(this.txtVorname);
            this.Controls.Add(this.txtNachname);
            this.Controls.Add(this.txtPersonalNr);
            this.Name = "Form1";
            this.Text = "Angestellte";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPersonalNr;
        private System.Windows.Forms.TextBox txtNachname;
        private System.Windows.Forms.TextBox txtVorname;
        private System.Windows.Forms.TextBox txtRaumNr;
        private System.Windows.Forms.Button btnNaechsterSatz;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnEinfügen;
        private System.Windows.Forms.Button btnÄndern;
        private System.Windows.Forms.Button btnLöschen;
        private System.Windows.Forms.Button btnVorherigerSatz;
    }
}

