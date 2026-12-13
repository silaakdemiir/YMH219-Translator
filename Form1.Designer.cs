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
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            cmbHedef = new ComboBox();
            lblHedef = new Label();
            txtMetin = new TextBox();
            txtSonuc = new TextBox();
            btnCevir = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lblKaynak
            // 
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(260, 15);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(79, 20);
            lblKaynak.TabIndex = 0;
            lblKaynak.Text = "Kaynak Dil";
            // 
            // cmbKaynak
            // 
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(369, 15);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(151, 28);
            cmbKaynak.TabIndex = 1;
            // 
            // cmbHedef
            // 
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(369, 63);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(151, 28);
            cmbHedef.TabIndex = 2;
            // 
            // lblHedef
            // 
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(260, 71);
            lblHedef.Name = "lblHedef";
            lblHedef.Size = new Size(73, 20);
            lblHedef.TabIndex = 3;
            lblHedef.Text = "Hedef Dil";
            // 
            // txtMetin
            // 
            txtMetin.Location = new Point(64, 136);
            txtMetin.Multiline = true;
            txtMetin.Name = "txtMetin";
            txtMetin.Size = new Size(671, 111);
            txtMetin.TabIndex = 4;
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(54, 344);
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.Size = new Size(671, 27);
            txtSonuc.TabIndex = 5;
            txtSonuc.TextChanged += txtSonuc_TextChanged;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(300, 280);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(141, 29);
            btnCevir.TabIndex = 6;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(336, 406);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(50, 20);
            lblDurum.TabIndex = 7;
            lblDurum.Text = "label3";
            lblDurum.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(btnCevir);
            Controls.Add(txtSonuc);
            Controls.Add(txtMetin);
            Controls.Add(lblHedef);
            Controls.Add(cmbHedef);
            Controls.Add(cmbKaynak);
            Controls.Add(lblKaynak);
            Name = "Form1";
            Text = "Çok Dilli Çeviri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private ComboBox cmbHedef;
        private Label lblHedef;
        private TextBox txtMetin;
        private TextBox txtSonuc;
        private Button btnCevir;
        private Label lblDurum;
    }
}
