namespace PrevisionVentesARIMA
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.btnPredict = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // btnLoadCsv
            // 
            this.btnLoadCsv.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnLoadCsv.Location = new System.Drawing.Point(26, 112);
            this.btnLoadCsv.Name = "btnLoadCsv";
            this.btnLoadCsv.Size = new System.Drawing.Size(326, 93);
            this.btnLoadCsv.TabIndex = 0;
            this.btnLoadCsv.Text = "Charger CSV";
            this.btnLoadCsv.UseVisualStyleBackColor = false;
            this.btnLoadCsv.Click += new System.EventHandler(this.btnLoadCsv_Click);
            // 
            // btnPredict
            // 
            this.btnPredict.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPredict.Location = new System.Drawing.Point(26, 288);
            this.btnPredict.Name = "btnPredict";
            this.btnPredict.Size = new System.Drawing.Size(326, 81);
            this.btnPredict.TabIndex = 1;
            this.btnPredict.Text = "Lancer la prévision";
            this.btnPredict.UseVisualStyleBackColor = false;
            this.btnPredict.Click += new System.EventHandler(this.btnPredict_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.BackColor = System.Drawing.Color.PaleTurquoise;
            this.lblResult.Location = new System.Drawing.Point(391, 112);
            this.lblResult.MaximumSize = new System.Drawing.Size(740, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(205, 25);
            this.lblResult.TabIndex = 2;
            this.lblResult.Text = "Résultats s\'afficheront ici";
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnPredict);
            this.Controls.Add(this.btnLoadCsv);
            this.Name = "Form1";
            this.Text = "Prévision des Ventes - ARIMA";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnLoadCsv;
        private Button btnPredict;
        private Label lblResult;
        private OpenFileDialog openFileDialog1;
    }
}