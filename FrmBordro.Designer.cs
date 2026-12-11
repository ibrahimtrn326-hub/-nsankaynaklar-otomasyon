namespace İnsankaynaklarıotomasyon
{
    partial class frmBordro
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
            this.grpPersonelBilgileri = new System.Windows.Forms.GroupBox();
            this.chkPrimOdenecek = new System.Windows.Forms.CheckBox();
            this.txtPrim = new System.Windows.Forms.TextBox();
            this.lblPrim = new System.Windows.Forms.Label();
            this.txtKidem = new System.Windows.Forms.TextBox();
            this.lblKidem = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dtpIseGiris = new System.Windows.Forms.DateTimePicker();
            this.lblIseGiris = new System.Windows.Forms.Label();
            this.lblBrutMaas = new System.Windows.Forms.Label();
            this.lblDonem = new System.Windows.Forms.Label();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.cmbDonem = new System.Windows.Forms.ComboBox();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.grpMaasHesaplama = new System.Windows.Forms.GroupBox();
            this.lblIssizlik = new System.Windows.Forms.Label();
            this.txtIssizlik = new System.Windows.Forms.TextBox();
            this.btnBordroKaydet = new System.Windows.Forms.Button();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.txtSgk = new System.Windows.Forms.TextBox();
            this.txtGelirVergisi = new System.Windows.Forms.TextBox();
            this.txtDamgaVergisi = new System.Windows.Forms.TextBox();
            this.txtDigerKesinti = new System.Windows.Forms.TextBox();
            this.txtNetMaas = new System.Windows.Forms.TextBox();
            this.lblNetMaas = new System.Windows.Forms.Label();
            this.lblDigerKesinti = new System.Windows.Forms.Label();
            this.lblDamgaVergisi = new System.Windows.Forms.Label();
            this.lblGelirVergisi = new System.Windows.Forms.Label();
            this.lblSgk = new System.Windows.Forms.Label();
            this.dgvBordrolar = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.grpPersonelBilgileri.SuspendLayout();
            this.grpMaasHesaplama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBordrolar)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPersonelBilgileri
            // 
            this.grpPersonelBilgileri.BackColor = System.Drawing.Color.White;
            this.grpPersonelBilgileri.Controls.Add(this.chkPrimOdenecek);
            this.grpPersonelBilgileri.Controls.Add(this.txtPrim);
            this.grpPersonelBilgileri.Controls.Add(this.lblPrim);
            this.grpPersonelBilgileri.Controls.Add(this.txtKidem);
            this.grpPersonelBilgileri.Controls.Add(this.lblKidem);
            this.grpPersonelBilgileri.Controls.Add(this.textBox1);
            this.grpPersonelBilgileri.Controls.Add(this.dtpIseGiris);
            this.grpPersonelBilgileri.Controls.Add(this.lblIseGiris);
            this.grpPersonelBilgileri.Controls.Add(this.lblBrutMaas);
            this.grpPersonelBilgileri.Controls.Add(this.lblDonem);
            this.grpPersonelBilgileri.Controls.Add(this.lblPersonel);
            this.grpPersonelBilgileri.Controls.Add(this.cmbDonem);
            this.grpPersonelBilgileri.Controls.Add(this.cmbPersonel);
            this.grpPersonelBilgileri.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpPersonelBilgileri.Location = new System.Drawing.Point(4, 12);
            this.grpPersonelBilgileri.Name = "grpPersonelBilgileri";
            this.grpPersonelBilgileri.Size = new System.Drawing.Size(827, 401);
            this.grpPersonelBilgileri.TabIndex = 0;
            this.grpPersonelBilgileri.TabStop = false;
            this.grpPersonelBilgileri.Text = "Personel Bilgileri";
            // 
            // chkPrimOdenecek
            // 
            this.chkPrimOdenecek.AutoSize = true;
            this.chkPrimOdenecek.Location = new System.Drawing.Point(394, 353);
            this.chkPrimOdenecek.Name = "chkPrimOdenecek";
            this.chkPrimOdenecek.Size = new System.Drawing.Size(302, 29);
            this.chkPrimOdenecek.TabIndex = 13;
            this.chkPrimOdenecek.Text = "Bu dönemde prim ödenecek";
            this.chkPrimOdenecek.UseVisualStyleBackColor = true;
            // 
            // txtPrim
            // 
            this.txtPrim.Location = new System.Drawing.Point(184, 351);
            this.txtPrim.Name = "txtPrim";
            this.txtPrim.ReadOnly = true;
            this.txtPrim.Size = new System.Drawing.Size(181, 30);
            this.txtPrim.TabIndex = 12;
            // 
            // lblPrim
            // 
            this.lblPrim.AutoSize = true;
            this.lblPrim.Location = new System.Drawing.Point(11, 351);
            this.lblPrim.Name = "lblPrim";
            this.lblPrim.Size = new System.Drawing.Size(157, 25);
            this.lblPrim.TabIndex = 11;
            this.lblPrim.Text = "Dönemsel Prim";
            // 
            // txtKidem
            // 
            this.txtKidem.Location = new System.Drawing.Point(184, 296);
            this.txtKidem.Name = "txtKidem";
            this.txtKidem.ReadOnly = true;
            this.txtKidem.Size = new System.Drawing.Size(181, 30);
            this.txtKidem.TabIndex = 10;
            // 
            // lblKidem
            // 
            this.lblKidem.AutoSize = true;
            this.lblKidem.Location = new System.Drawing.Point(6, 301);
            this.lblKidem.Name = "lblKidem";
            this.lblKidem.Size = new System.Drawing.Size(141, 25);
            this.lblKidem.TabIndex = 9;
            this.lblKidem.Text = "Kıdem Süresi";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(165, 179);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(181, 30);
            this.textBox1.TabIndex = 8;
            // 
            // dtpIseGiris
            // 
            this.dtpIseGiris.Enabled = false;
            this.dtpIseGiris.Location = new System.Drawing.Point(165, 243);
            this.dtpIseGiris.Name = "dtpIseGiris";
            this.dtpIseGiris.Size = new System.Drawing.Size(200, 30);
            this.dtpIseGiris.TabIndex = 7;
            // 
            // lblIseGiris
            // 
            this.lblIseGiris.AutoSize = true;
            this.lblIseGiris.Location = new System.Drawing.Point(8, 248);
            this.lblIseGiris.Name = "lblIseGiris";
            this.lblIseGiris.Size = new System.Drawing.Size(140, 25);
            this.lblIseGiris.TabIndex = 5;
            this.lblIseGiris.Text = "İşe giriş tarihi";
            // 
            // lblBrutMaas
            // 
            this.lblBrutMaas.AutoSize = true;
            this.lblBrutMaas.Location = new System.Drawing.Point(27, 184);
            this.lblBrutMaas.Name = "lblBrutMaas";
            this.lblBrutMaas.Size = new System.Drawing.Size(110, 25);
            this.lblBrutMaas.TabIndex = 4;
            this.lblBrutMaas.Text = "Brüt Maaş";
            // 
            // lblDonem
            // 
            this.lblDonem.AutoSize = true;
            this.lblDonem.Location = new System.Drawing.Point(8, 119);
            this.lblDonem.Name = "lblDonem";
            this.lblDonem.Size = new System.Drawing.Size(117, 25);
            this.lblDonem.TabIndex = 3;
            this.lblDonem.Text = "dönem seç";
            // 
            // lblPersonel
            // 
            this.lblPersonel.AutoSize = true;
            this.lblPersonel.Location = new System.Drawing.Point(8, 44);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.Size = new System.Drawing.Size(97, 25);
            this.lblPersonel.TabIndex = 2;
            this.lblPersonel.Text = "Personel";
            // 
            // cmbDonem
            // 
            this.cmbDonem.FormattingEnabled = true;
            this.cmbDonem.Location = new System.Drawing.Point(147, 116);
            this.cmbDonem.Name = "cmbDonem";
            this.cmbDonem.Size = new System.Drawing.Size(199, 33);
            this.cmbDonem.TabIndex = 1;
            // 
            // cmbPersonel
            // 
            this.cmbPersonel.FormattingEnabled = true;
            this.cmbPersonel.Location = new System.Drawing.Point(147, 41);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(218, 33);
            this.cmbPersonel.TabIndex = 0;
            this.cmbPersonel.SelectedIndexChanged += new System.EventHandler(this.cmbPersonel_SelectedIndexChanged);
            // 
            // grpMaasHesaplama
            // 
            this.grpMaasHesaplama.BackColor = System.Drawing.Color.White;
            this.grpMaasHesaplama.Controls.Add(this.lblIssizlik);
            this.grpMaasHesaplama.Controls.Add(this.txtIssizlik);
            this.grpMaasHesaplama.Controls.Add(this.btnBordroKaydet);
            this.grpMaasHesaplama.Controls.Add(this.btnHesapla);
            this.grpMaasHesaplama.Controls.Add(this.txtSgk);
            this.grpMaasHesaplama.Controls.Add(this.txtGelirVergisi);
            this.grpMaasHesaplama.Controls.Add(this.txtDamgaVergisi);
            this.grpMaasHesaplama.Controls.Add(this.txtDigerKesinti);
            this.grpMaasHesaplama.Controls.Add(this.txtNetMaas);
            this.grpMaasHesaplama.Controls.Add(this.lblNetMaas);
            this.grpMaasHesaplama.Controls.Add(this.lblDigerKesinti);
            this.grpMaasHesaplama.Controls.Add(this.lblDamgaVergisi);
            this.grpMaasHesaplama.Controls.Add(this.lblGelirVergisi);
            this.grpMaasHesaplama.Controls.Add(this.lblSgk);
            this.grpMaasHesaplama.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpMaasHesaplama.Location = new System.Drawing.Point(12, 419);
            this.grpMaasHesaplama.Name = "grpMaasHesaplama";
            this.grpMaasHesaplama.Size = new System.Drawing.Size(819, 360);
            this.grpMaasHesaplama.TabIndex = 1;
            this.grpMaasHesaplama.TabStop = false;
            this.grpMaasHesaplama.Text = "Maaş Hesaplama";
            // 
            // lblIssizlik
            // 
            this.lblIssizlik.AutoSize = true;
            this.lblIssizlik.Location = new System.Drawing.Point(397, 63);
            this.lblIssizlik.Name = "lblIssizlik";
            this.lblIssizlik.Size = new System.Drawing.Size(150, 25);
            this.lblIssizlik.TabIndex = 17;
            this.lblIssizlik.Text = "İşsizlik Sigortası";
            // 
            // txtIssizlik
            // 
            this.txtIssizlik.Location = new System.Drawing.Point(553, 63);
            this.txtIssizlik.Name = "txtIssizlik";
            this.txtIssizlik.ReadOnly = true;
            this.txtIssizlik.Size = new System.Drawing.Size(181, 30);
            this.txtIssizlik.TabIndex = 16;
            // 
            // btnBordroKaydet
            // 
            this.btnBordroKaydet.Location = new System.Drawing.Point(522, 166);
            this.btnBordroKaydet.Name = "btnBordroKaydet";
            this.btnBordroKaydet.Size = new System.Drawing.Size(188, 56);
            this.btnBordroKaydet.TabIndex = 15;
            this.btnBordroKaydet.Text = "Bordroyu Kaydet";
            this.btnBordroKaydet.UseVisualStyleBackColor = true;
            this.btnBordroKaydet.Click += new System.EventHandler(this.btnBordroKaydet_Click);
            // 
            // btnHesapla
            // 
            this.btnHesapla.Location = new System.Drawing.Point(522, 99);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(188, 56);
            this.btnHesapla.TabIndex = 14;
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = true;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // txtSgk
            // 
            this.txtSgk.Location = new System.Drawing.Point(157, 37);
            this.txtSgk.Name = "txtSgk";
            this.txtSgk.ReadOnly = true;
            this.txtSgk.Size = new System.Drawing.Size(181, 30);
            this.txtSgk.TabIndex = 13;
            // 
            // txtGelirVergisi
            // 
            this.txtGelirVergisi.Location = new System.Drawing.Point(157, 82);
            this.txtGelirVergisi.Name = "txtGelirVergisi";
            this.txtGelirVergisi.ReadOnly = true;
            this.txtGelirVergisi.Size = new System.Drawing.Size(181, 30);
            this.txtGelirVergisi.TabIndex = 9;
            // 
            // txtDamgaVergisi
            // 
            this.txtDamgaVergisi.Location = new System.Drawing.Point(157, 132);
            this.txtDamgaVergisi.Name = "txtDamgaVergisi";
            this.txtDamgaVergisi.ReadOnly = true;
            this.txtDamgaVergisi.Size = new System.Drawing.Size(181, 30);
            this.txtDamgaVergisi.TabIndex = 10;
            // 
            // txtDigerKesinti
            // 
            this.txtDigerKesinti.Location = new System.Drawing.Point(157, 179);
            this.txtDigerKesinti.Name = "txtDigerKesinti";
            this.txtDigerKesinti.ReadOnly = true;
            this.txtDigerKesinti.Size = new System.Drawing.Size(181, 30);
            this.txtDigerKesinti.TabIndex = 11;
            // 
            // txtNetMaas
            // 
            this.txtNetMaas.Location = new System.Drawing.Point(157, 236);
            this.txtNetMaas.Name = "txtNetMaas";
            this.txtNetMaas.ReadOnly = true;
            this.txtNetMaas.Size = new System.Drawing.Size(181, 30);
            this.txtNetMaas.TabIndex = 12;
            // 
            // lblNetMaas
            // 
            this.lblNetMaas.AutoSize = true;
            this.lblNetMaas.Location = new System.Drawing.Point(19, 241);
            this.lblNetMaas.Name = "lblNetMaas";
            this.lblNetMaas.Size = new System.Drawing.Size(96, 25);
            this.lblNetMaas.TabIndex = 4;
            this.lblNetMaas.Text = "Net Maas";
            // 
            // lblDigerKesinti
            // 
            this.lblDigerKesinti.AutoSize = true;
            this.lblDigerKesinti.Location = new System.Drawing.Point(3, 184);
            this.lblDigerKesinti.Name = "lblDigerKesinti";
            this.lblDigerKesinti.Size = new System.Drawing.Size(143, 25);
            this.lblDigerKesinti.TabIndex = 3;
            this.lblDigerKesinti.Text = "Diğer Kesintiler";
            // 
            // lblDamgaVergisi
            // 
            this.lblDamgaVergisi.AutoSize = true;
            this.lblDamgaVergisi.Location = new System.Drawing.Point(6, 137);
            this.lblDamgaVergisi.Name = "lblDamgaVergisi";
            this.lblDamgaVergisi.Size = new System.Drawing.Size(140, 25);
            this.lblDamgaVergisi.TabIndex = 2;
            this.lblDamgaVergisi.Text = "Damga Vergisi";
            // 
            // lblGelirVergisi
            // 
            this.lblGelirVergisi.AutoSize = true;
            this.lblGelirVergisi.Location = new System.Drawing.Point(19, 87);
            this.lblGelirVergisi.Name = "lblGelirVergisi";
            this.lblGelirVergisi.Size = new System.Drawing.Size(117, 25);
            this.lblGelirVergisi.TabIndex = 1;
            this.lblGelirVergisi.Text = "Gelir Vergisi";
            // 
            // lblSgk
            // 
            this.lblSgk.AutoSize = true;
            this.lblSgk.Location = new System.Drawing.Point(19, 37);
            this.lblSgk.Name = "lblSgk";
            this.lblSgk.Size = new System.Drawing.Size(117, 25);
            this.lblSgk.TabIndex = 0;
            this.lblSgk.Text = "sgk kesintisi";
            // 
            // dgvBordrolar
            // 
            this.dgvBordrolar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBordrolar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBordrolar.Location = new System.Drawing.Point(854, 39);
            this.dgvBordrolar.MultiSelect = false;
            this.dgvBordrolar.Name = "dgvBordrolar";
            this.dgvBordrolar.ReadOnly = true;
            this.dgvBordrolar.RowHeadersWidth = 51;
            this.dgvBordrolar.RowTemplate.Height = 24;
            this.dgvBordrolar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBordrolar.Size = new System.Drawing.Size(699, 387);
            this.dgvBordrolar.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(837, 677);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(70, 45);
            this.button1.TabIndex = 3;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmBordro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.BackgroundImage = global::İnsankaynaklarıotomasyon.Properties.Resources._9f83a4f9_61bf_4b48_bfc4_d348ffbf9ae4;
            this.ClientSize = new System.Drawing.Size(1785, 953);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvBordrolar);
            this.Controls.Add(this.grpMaasHesaplama);
            this.Controls.Add(this.grpPersonelBilgileri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBordro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmBordro";
            this.grpPersonelBilgileri.ResumeLayout(false);
            this.grpPersonelBilgileri.PerformLayout();
            this.grpMaasHesaplama.ResumeLayout(false);
            this.grpMaasHesaplama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBordrolar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPersonelBilgileri;
        private System.Windows.Forms.Label lblDonem;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.ComboBox cmbDonem;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Label lblIseGiris;
        private System.Windows.Forms.Label lblBrutMaas;
        private System.Windows.Forms.DateTimePicker dtpIseGiris;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox grpMaasHesaplama;
        private System.Windows.Forms.TextBox txtSgk;
        private System.Windows.Forms.TextBox txtGelirVergisi;
        private System.Windows.Forms.TextBox txtDamgaVergisi;
        private System.Windows.Forms.TextBox txtDigerKesinti;
        private System.Windows.Forms.TextBox txtNetMaas;
        private System.Windows.Forms.Label lblNetMaas;
        private System.Windows.Forms.Label lblDigerKesinti;
        private System.Windows.Forms.Label lblDamgaVergisi;
        private System.Windows.Forms.Label lblGelirVergisi;
        private System.Windows.Forms.Label lblSgk;
        private System.Windows.Forms.Button btnBordroKaydet;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.TextBox txtKidem;
        private System.Windows.Forms.Label lblKidem;
        private System.Windows.Forms.TextBox txtPrim;
        private System.Windows.Forms.Label lblPrim;
        private System.Windows.Forms.Label lblIssizlik;
        private System.Windows.Forms.TextBox txtIssizlik;
        private System.Windows.Forms.CheckBox chkPrimOdenecek;
        private System.Windows.Forms.DataGridView dgvBordrolar;
        private System.Windows.Forms.Button button1;
    }
}