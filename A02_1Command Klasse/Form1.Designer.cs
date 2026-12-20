namespace A02_1Command_Klasse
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
            this.button1 = new System.Windows.Forms.Button();
            this.lblErg = new System.Windows.Forms.Label();
            this.txtEingabe = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(25, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(270, 66);
            this.button1.TabIndex = 0;
            this.button1.Text = "Select count(*) from tRäume";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblErg
            // 
            this.lblErg.Location = new System.Drawing.Point(461, 38);
            this.lblErg.Name = "lblErg";
            this.lblErg.Size = new System.Drawing.Size(102, 32);
            this.lblErg.TabIndex = 1;
            this.lblErg.Text = "Ergebnis";
            this.lblErg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtEingabe
            // 
            this.txtEingabe.Location = new System.Drawing.Point(333, 45);
            this.txtEingabe.Name = "txtEingabe";
            this.txtEingabe.Size = new System.Drawing.Size(109, 20);
            this.txtEingabe.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 114);
            this.Controls.Add(this.txtEingabe);
            this.Controls.Add(this.lblErg);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "ADO.NET Command";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblErg;
        private System.Windows.Forms.TextBox txtEingabe;
    }
}

