namespace A10DataGridView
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
            this.dgvAngestellte = new System.Windows.Forms.DataGridView();
            this.btnSpeichern = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAngestellte)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAngestellte
            // 
            this.dgvAngestellte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAngestellte.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvAngestellte.Location = new System.Drawing.Point(0, 0);
            this.dgvAngestellte.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dgvAngestellte.Name = "dgvAngestellte";
            this.dgvAngestellte.RowHeadersWidth = 102;
            this.dgvAngestellte.Size = new System.Drawing.Size(1336, 823);
            this.dgvAngestellte.TabIndex = 0;
            // 
            // btnSpeichern
            // 
            this.btnSpeichern.Location = new System.Drawing.Point(0, 868);
            this.btnSpeichern.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnSpeichern.Name = "btnSpeichern";
            this.btnSpeichern.Size = new System.Drawing.Size(227, 55);
            this.btnSpeichern.TabIndex = 1;
            this.btnSpeichern.Text = "Speichern";
            this.btnSpeichern.UseVisualStyleBackColor = true;
            this.btnSpeichern.Click += new System.EventHandler(this.btnSpeichern_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1336, 1059);
            this.Controls.Add(this.btnSpeichern);
            this.Controls.Add(this.dgvAngestellte);
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "Form1";
            this.Text = "Angestellte verwalten";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAngestellte)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAngestellte;
        private System.Windows.Forms.Button btnSpeichern;
    }
}

