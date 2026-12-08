namespace YMH219_Translator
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
            cmbKaynak = new ComboBox();
            cmbHedef = new ComboBox();
            txtGiris = new TextBox();
            txtSonuc = new TextBox();
            btnCevir = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // cmbKaynak
            // 
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(194, 139);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(151, 28);
            cmbKaynak.TabIndex = 0;
            // 
            // cmbHedef
            // 
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(258, 222);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(151, 28);
            cmbHedef.TabIndex = 1;
            // 
            // txtGiris
            // 
            txtGiris.Location = new Point(182, 173);
            txtGiris.Multiline = true;
            txtGiris.Name = "txtGiris";
            txtGiris.Size = new Size(198, 50);
            txtGiris.TabIndex = 2;
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(234, 271);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.Size = new Size(160, 68);
            txtSonuc.TabIndex = 3;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(182, 361);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(94, 29);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(110, 421);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(btnCevir);
            Controls.Add(txtSonuc);
            Controls.Add(txtGiris);
            Controls.Add(cmbHedef);
            Controls.Add(cmbKaynak);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbKaynak;
        private ComboBox cmbHedef;
        private TextBox txtGiris;
        private TextBox txtSonuc;
        private Button btnCevir;
        private Label lblDurum;
    }
}
