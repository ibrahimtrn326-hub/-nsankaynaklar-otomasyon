namespace İnsankaynaklarıotomasyon
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPersonel = new System.Windows.Forms.Button();
            this.btnBordro = new System.Windows.Forms.Button();
            this.btnPerformans = new System.Windows.Forms.Button();
            this.btnİzin = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(340, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(437, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "\tPERSONEL YÖNETİM SİSTEMİ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(6, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1133, 140);
            this.panel1.TabIndex = 1;
            // 
            // btnPersonel
            // 
            this.btnPersonel.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnPersonel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonel.Location = new System.Drawing.Point(139, 192);
            this.btnPersonel.Name = "btnPersonel";
            this.btnPersonel.Size = new System.Drawing.Size(220, 100);
            this.btnPersonel.TabIndex = 2;
            this.btnPersonel.Text = "Personel İşlemleri";
            this.btnPersonel.UseVisualStyleBackColor = false;
            this.btnPersonel.Click += new System.EventHandler(this.btnPersonel_Click);
            // 
            // btnBordro
            // 
            this.btnBordro.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnBordro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBordro.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBordro.Location = new System.Drawing.Point(671, 192);
            this.btnBordro.Name = "btnBordro";
            this.btnBordro.Size = new System.Drawing.Size(220, 100);
            this.btnBordro.TabIndex = 3;
            this.btnBordro.Text = "Bordro İşlemleri";
            this.btnBordro.UseVisualStyleBackColor = false;
            this.btnBordro.Click += new System.EventHandler(this.btnBordro_Click);
            // 
            // btnPerformans
            // 
            this.btnPerformans.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnPerformans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPerformans.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPerformans.Location = new System.Drawing.Point(680, 389);
            this.btnPerformans.Name = "btnPerformans";
            this.btnPerformans.Size = new System.Drawing.Size(220, 100);
            this.btnPerformans.TabIndex = 4;
            this.btnPerformans.Text = "Performans İşlemleri";
            this.btnPerformans.UseVisualStyleBackColor = false;
            this.btnPerformans.Click += new System.EventHandler(this.btnPerformans_Click);
            // 
            // btnİzin
            // 
            this.btnİzin.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnİzin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnİzin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnİzin.Location = new System.Drawing.Point(139, 389);
            this.btnİzin.Name = "btnİzin";
            this.btnİzin.Size = new System.Drawing.Size(220, 100);
            this.btnİzin.TabIndex = 5;
            this.btnİzin.Text = "İzin İşlemleri";
            this.btnİzin.UseVisualStyleBackColor = false;
            this.btnİzin.Click += new System.EventHandler(this.btnİzin_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(1043, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 45);
            this.button1.TabIndex = 6;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::İnsankaynaklarıotomasyon.Properties.Resources.e6ed19c9_552d_43d4_a07c_238257f13082;
            this.ClientSize = new System.Drawing.Size(1143, 637);
            this.Controls.Add(this.btnİzin);
            this.Controls.Add(this.btnPerformans);
            this.Controls.Add(this.btnBordro);
            this.Controls.Add(this.btnPersonel);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPersonel;
        private System.Windows.Forms.Button btnBordro;
        private System.Windows.Forms.Button btnPerformans;
        private System.Windows.Forms.Button btnİzin;
        private System.Windows.Forms.Button button1;
    }
}

