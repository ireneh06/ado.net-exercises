namespace A06DataViewVS
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.raumverwaltungDataSet1 = new A06DataViewVS.RaumverwaltungDataSet1();
            this.tRäumeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tRäumeTableAdapter = new A06DataViewVS.RaumverwaltungDataSet1TableAdapters.tRäumeTableAdapter();
            this.raumNrDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.größeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.plätzeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.beschreibungDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.verantwortlicherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.raumTypDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSort = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.raumverwaltungDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRäumeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.raumNrDataGridViewTextBoxColumn,
            this.größeDataGridViewTextBoxColumn,
            this.plätzeDataGridViewTextBoxColumn,
            this.beschreibungDataGridViewTextBoxColumn,
            this.verantwortlicherDataGridViewTextBoxColumn,
            this.raumTypDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tRäumeBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(65, 127);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(829, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // raumverwaltungDataSet1
            // 
            this.raumverwaltungDataSet1.DataSetName = "RaumverwaltungDataSet1";
            this.raumverwaltungDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tRäumeBindingSource
            // 
            this.tRäumeBindingSource.DataMember = "tRäume";
            this.tRäumeBindingSource.DataSource = this.raumverwaltungDataSet1;
            // 
            // tRäumeTableAdapter
            // 
            this.tRäumeTableAdapter.ClearBeforeFill = true;
            // 
            // raumNrDataGridViewTextBoxColumn
            // 
            this.raumNrDataGridViewTextBoxColumn.DataPropertyName = "RaumNr";
            this.raumNrDataGridViewTextBoxColumn.HeaderText = "RaumNr";
            this.raumNrDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.raumNrDataGridViewTextBoxColumn.Name = "raumNrDataGridViewTextBoxColumn";
            this.raumNrDataGridViewTextBoxColumn.Width = 125;
            // 
            // größeDataGridViewTextBoxColumn
            // 
            this.größeDataGridViewTextBoxColumn.DataPropertyName = "Größe";
            this.größeDataGridViewTextBoxColumn.HeaderText = "Größe";
            this.größeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.größeDataGridViewTextBoxColumn.Name = "größeDataGridViewTextBoxColumn";
            this.größeDataGridViewTextBoxColumn.Width = 125;
            // 
            // plätzeDataGridViewTextBoxColumn
            // 
            this.plätzeDataGridViewTextBoxColumn.DataPropertyName = "Plätze";
            this.plätzeDataGridViewTextBoxColumn.HeaderText = "Plätze";
            this.plätzeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.plätzeDataGridViewTextBoxColumn.Name = "plätzeDataGridViewTextBoxColumn";
            this.plätzeDataGridViewTextBoxColumn.Width = 125;
            // 
            // beschreibungDataGridViewTextBoxColumn
            // 
            this.beschreibungDataGridViewTextBoxColumn.DataPropertyName = "Beschreibung";
            this.beschreibungDataGridViewTextBoxColumn.HeaderText = "Beschreibung";
            this.beschreibungDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.beschreibungDataGridViewTextBoxColumn.Name = "beschreibungDataGridViewTextBoxColumn";
            this.beschreibungDataGridViewTextBoxColumn.Width = 125;
            // 
            // verantwortlicherDataGridViewTextBoxColumn
            // 
            this.verantwortlicherDataGridViewTextBoxColumn.DataPropertyName = "Verantwortlicher";
            this.verantwortlicherDataGridViewTextBoxColumn.HeaderText = "Verantwortlicher";
            this.verantwortlicherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.verantwortlicherDataGridViewTextBoxColumn.Name = "verantwortlicherDataGridViewTextBoxColumn";
            this.verantwortlicherDataGridViewTextBoxColumn.Width = 125;
            // 
            // raumTypDataGridViewTextBoxColumn
            // 
            this.raumTypDataGridViewTextBoxColumn.DataPropertyName = "RaumTyp";
            this.raumTypDataGridViewTextBoxColumn.HeaderText = "RaumTyp";
            this.raumTypDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.raumTypDataGridViewTextBoxColumn.Name = "raumTypDataGridViewTextBoxColumn";
            this.raumTypDataGridViewTextBoxColumn.Width = 125;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(502, 39);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 28);
            this.label2.TabIndex = 8;
            this.label2.Text = "Sortierkriterium";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSort
            // 
            this.txtSort.Location = new System.Drawing.Point(656, 43);
            this.txtSort.Margin = new System.Windows.Forms.Padding(4);
            this.txtSort.Name = "txtSort";
            this.txtSort.Size = new System.Drawing.Size(132, 22);
            this.txtSort.TabIndex = 7;
            this.txtSort.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSort_KeyPress);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(162, 39);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 28);
            this.label1.TabIndex = 6;
            this.label1.Text = "Filterkriterium";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(304, 43);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(132, 22);
            this.txtFilter.TabIndex = 5;
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSort);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.raumverwaltungDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tRäumeBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private RaumverwaltungDataSet1 raumverwaltungDataSet1;
        private System.Windows.Forms.BindingSource tRäumeBindingSource;
        private RaumverwaltungDataSet1TableAdapters.tRäumeTableAdapter tRäumeTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn raumNrDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn größeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn plätzeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn beschreibungDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn verantwortlicherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn raumTypDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFilter;
    }
}