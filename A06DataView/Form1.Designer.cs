namespace A06DataView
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.RaumNr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Größe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Plätze = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Beschreibung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Verantwortlicher = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RaumTyp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSort = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RaumNr,
            this.Größe,
            this.Plätze,
            this.Beschreibung,
            this.Verantwortlicher,
            this.RaumTyp});
            this.dgv.Location = new System.Drawing.Point(49, 145);
            this.dgv.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(856, 310);
            this.dgv.TabIndex = 0;
            // 
            // RaumNr
            // 
            this.RaumNr.DataPropertyName = "RaumNr";
            this.RaumNr.HeaderText = "RaumNr";
            this.RaumNr.Name = "RaumNr";
            this.RaumNr.ReadOnly = true;
            // 
            // Größe
            // 
            this.Größe.DataPropertyName = "Größe";
            this.Größe.HeaderText = "Größe";
            this.Größe.Name = "Größe";
            this.Größe.ReadOnly = true;
            // 
            // Plätze
            // 
            this.Plätze.DataPropertyName = "Plätze";
            this.Plätze.HeaderText = "Plätze";
            this.Plätze.Name = "Plätze";
            this.Plätze.ReadOnly = true;
            // 
            // Beschreibung
            // 
            this.Beschreibung.DataPropertyName = "Beschreibung";
            this.Beschreibung.HeaderText = "Beschreibung";
            this.Beschreibung.Name = "Beschreibung";
            this.Beschreibung.ReadOnly = true;
            // 
            // Verantwortlicher
            // 
            this.Verantwortlicher.DataPropertyName = "Verantwortlicher";
            this.Verantwortlicher.HeaderText = "Verantwortlicher";
            this.Verantwortlicher.Name = "Verantwortlicher";
            this.Verantwortlicher.ReadOnly = true;
            // 
            // RaumTyp
            // 
            this.RaumTyp.DataPropertyName = "RaumTyp";
            this.RaumTyp.HeaderText = "RaumTyp";
            this.RaumTyp.Name = "RaumTyp";
            this.RaumTyp.ReadOnly = true;
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(199, 70);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(132, 22);
            this.txtFilter.TabIndex = 1;
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(57, 66);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "Filterkriterium";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSort
            // 
            this.txtSort.Location = new System.Drawing.Point(551, 70);
            this.txtSort.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSort.Name = "txtSort";
            this.txtSort.Size = new System.Drawing.Size(132, 22);
            this.txtSort.TabIndex = 3;
            this.txtSort.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSort_KeyPress);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(397, 66);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 28);
            this.label2.TabIndex = 4;
            this.label2.Text = "Sortierkriterium";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 486);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSort);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.dgv);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Räume filtern und sortieren";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSort;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn RaumNr;
        private System.Windows.Forms.DataGridViewTextBoxColumn Größe;
        private System.Windows.Forms.DataGridViewTextBoxColumn Plätze;
        private System.Windows.Forms.DataGridViewTextBoxColumn Beschreibung;
        private System.Windows.Forms.DataGridViewTextBoxColumn Verantwortlicher;
        private System.Windows.Forms.DataGridViewTextBoxColumn RaumTyp;
    }
}

