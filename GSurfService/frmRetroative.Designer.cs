namespace GSurfService
{
    partial class frmRetroative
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
            this.dtIni = new System.Windows.Forms.DateTimePicker();
            this.dtFim = new System.Windows.Forms.DateTimePicker();
            this.btnReprocessar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // dtIni
            // 
            this.dtIni.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtIni.Location = new System.Drawing.Point(60, 12);
            this.dtIni.Name = "dtIni";
            this.dtIni.Size = new System.Drawing.Size(107, 20);
            this.dtIni.TabIndex = 0;
            this.dtIni.Value = new System.DateTime(2020, 6, 22, 0, 0, 0, 0);
            this.dtIni.ValueChanged += new System.EventHandler(this.dtIni_ValueChanged);
            // 
            // dtFim
            // 
            this.dtFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFim.Location = new System.Drawing.Point(60, 52);
            this.dtFim.Name = "dtFim";
            this.dtFim.Size = new System.Drawing.Size(107, 20);
            this.dtFim.TabIndex = 1;
            this.dtFim.ValueChanged += new System.EventHandler(this.dtFim_ValueChanged);
            // 
            // btnReprocessar
            // 
            this.btnReprocessar.Location = new System.Drawing.Point(188, 156);
            this.btnReprocessar.Name = "btnReprocessar";
            this.btnReprocessar.Size = new System.Drawing.Size(107, 36);
            this.btnReprocessar.TabIndex = 2;
            this.btnReprocessar.Text = "Reprocessar";
            this.btnReprocessar.UseVisualStyleBackColor = true;
            this.btnReprocessar.Click += new System.EventHandler(this.btnReprocessar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Inicio";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Final";
            // 
            // frmRetroative
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(307, 204);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReprocessar);
            this.Controls.Add(this.dtFim);
            this.Controls.Add(this.dtIni);
            this.Name = "frmRetroative";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REPROCESSAR VENDAS";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtIni;
        private System.Windows.Forms.DateTimePicker dtFim;
        private System.Windows.Forms.Button btnReprocessar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}