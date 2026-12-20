namespace A01aConnectionKlasse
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
            this.btnOK = new System.Windows.Forms.Button();
            this.lblz1 = new System.Windows.Forms.Label();
            this.lblz2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.lstBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(421, 264);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(216, 38);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "Verbindung zur DB herstellen";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblz1
            // 
            this.lblz1.Location = new System.Drawing.Point(45, 27);
            this.lblz1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblz1.Name = "lblz1";
            this.lblz1.Size = new System.Drawing.Size(972, 25);
            this.lblz1.TabIndex = 1;
            // 
            // lblz2
            // 
            this.lblz2.Location = new System.Drawing.Point(45, 66);
            this.lblz2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblz2.Name = "lblz2";
            this.lblz2.Size = new System.Drawing.Size(972, 25);
            this.lblz2.TabIndex = 2;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // lstBox
            // 
            this.lstBox.FormattingEnabled = true;
            this.lstBox.ItemHeight = 16;
            this.lstBox.Location = new System.Drawing.Point(416, 138);
            this.lstBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstBox.Name = "lstBox";
            this.lstBox.Size = new System.Drawing.Size(221, 84);
            this.lstBox.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 315);
            this.Controls.Add(this.lstBox);
            this.Controls.Add(this.lblz2);
            this.Controls.Add(this.lblz1);
            this.Controls.Add(this.btnOK);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "ATN";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblz1;
        private System.Windows.Forms.Label lblz2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ListBox lstBox;
    }
}

