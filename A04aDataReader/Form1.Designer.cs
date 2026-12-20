namespace A04aDataReader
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
            this.cmbGTyp = new System.Windows.Forms.ComboBox();
            this.lstboxGeraete = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // cmbGTyp
            // 
            this.cmbGTyp.FormattingEnabled = true;
            this.cmbGTyp.Location = new System.Drawing.Point(36, 32);
            this.cmbGTyp.Name = "cmbGTyp";
            this.cmbGTyp.Size = new System.Drawing.Size(143, 21);
            this.cmbGTyp.TabIndex = 0;
            this.cmbGTyp.SelectedIndexChanged += new System.EventHandler(this.cmbGTyp_SelectedIndexChanged);
            // 
            // lstboxGeraete
            // 
            this.lstboxGeraete.FormattingEnabled = true;
            this.lstboxGeraete.Location = new System.Drawing.Point(36, 86);
            this.lstboxGeraete.Name = "lstboxGeraete";
            this.lstboxGeraete.Size = new System.Drawing.Size(556, 290);
            this.lstboxGeraete.TabIndex = 1;
            this.lstboxGeraete.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstboxGeraete_MouseDoubleClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 414);
            this.Controls.Add(this.lstboxGeraete);
            this.Controls.Add(this.cmbGTyp);
            this.Name = "Form1";
            this.Text = "Geräte";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbGTyp;
        private System.Windows.Forms.ListBox lstboxGeraete;
    }
}

