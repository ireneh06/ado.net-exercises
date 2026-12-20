namespace A09aDataGridView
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAngestellte)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAngestellte
            // 
            this.dgvAngestellte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAngestellte.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvAngestellte.Location = new System.Drawing.Point(0, 0);
            this.dgvAngestellte.Name = "dgvAngestellte";
            this.dgvAngestellte.ReadOnly = true;
            this.dgvAngestellte.Size = new System.Drawing.Size(499, 345);
            this.dgvAngestellte.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 388);
            this.Controls.Add(this.dgvAngestellte);
            this.Name = "Form1";
            this.Text = "Angestellte verwalten";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAngestellte)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAngestellte;
    }
}

