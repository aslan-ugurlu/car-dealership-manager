namespace oto_galeri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.satisdata = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.aracgroup = new System.Windows.Forms.GroupBox();
            this.sekle = new System.Windows.Forms.Label();
            this.ssor = new System.Windows.Forms.Label();
            this.sgor = new System.Windows.Forms.Label();
            this.finansgroup = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.satisgroup = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.kullanicigroup = new System.Windows.Forms.GroupBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.istatistikgroup = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.satisdata)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.aracgroup.SuspendLayout();
            this.finansgroup.SuspendLayout();
            this.satisgroup.SuspendLayout();
            this.panel1.SuspendLayout();
            this.kullanicigroup.SuspendLayout();
            this.istatistikgroup.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // satisdata
            // 
            this.satisdata.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.satisdata.Location = new System.Drawing.Point(663, 355);
            this.satisdata.Name = "satisdata";
            this.satisdata.Size = new System.Drawing.Size(589, 320);
            this.satisdata.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(660, 337);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Son Satışlar";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 337);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 15);
            this.label8.TabIndex = 10;
            this.label8.Text = "Son Girişler";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(11, 355);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(643, 320);
            this.dataGridView1.TabIndex = 9;
            // 
            // aracgroup
            // 
            this.aracgroup.BackColor = System.Drawing.Color.Red;
            this.aracgroup.Controls.Add(this.sekle);
            this.aracgroup.Controls.Add(this.ssor);
            this.aracgroup.Controls.Add(this.sgor);
            this.aracgroup.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.aracgroup.Location = new System.Drawing.Point(1042, 210);
            this.aracgroup.Name = "aracgroup";
            this.aracgroup.Size = new System.Drawing.Size(210, 142);
            this.aracgroup.TabIndex = 12;
            this.aracgroup.TabStop = false;
            this.aracgroup.Text = "Araç Yönetimi";
            this.aracgroup.Visible = false;
            // 
            // sekle
            // 
            this.sekle.AutoSize = true;
            this.sekle.Location = new System.Drawing.Point(7, 70);
            this.sekle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sekle.Name = "sekle";
            this.sekle.Size = new System.Drawing.Size(157, 15);
            this.sekle.TabIndex = 15;
            this.sekle.Text = "Stok Ekleme / Kaldırma";
            this.sekle.Click += new System.EventHandler(this.sekle_Click);
            // 
            // ssor
            // 
            this.ssor.AutoSize = true;
            this.ssor.Location = new System.Drawing.Point(7, 50);
            this.ssor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ssor.Name = "ssor";
            this.ssor.Size = new System.Drawing.Size(162, 15);
            this.ssor.TabIndex = 14;
            this.ssor.Text = "Stok Sorgulama / Arama";
            this.ssor.Click += new System.EventHandler(this.ssor_Click);
            // 
            // sgor
            // 
            this.sgor.AutoSize = true;
            this.sgor.Location = new System.Drawing.Point(7, 30);
            this.sgor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sgor.Name = "sgor";
            this.sgor.Size = new System.Drawing.Size(102, 15);
            this.sgor.TabIndex = 13;
            this.sgor.Text = "Stok Görüntüle";
            this.sgor.Click += new System.EventHandler(this.sgor_Click);
            // 
            // finansgroup
            // 
            this.finansgroup.BackColor = System.Drawing.Color.Cyan;
            this.finansgroup.Controls.Add(this.label11);
            this.finansgroup.Controls.Add(this.label12);
            this.finansgroup.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.finansgroup.Location = new System.Drawing.Point(1042, 361);
            this.finansgroup.Name = "finansgroup";
            this.finansgroup.Size = new System.Drawing.Size(210, 142);
            this.finansgroup.TabIndex = 17;
            this.finansgroup.TabStop = false;
            this.finansgroup.Text = "Finansal Yönetim";
            this.finansgroup.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.Location = new System.Drawing.Point(7, 50);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(183, 15);
            this.label11.TabIndex = 15;
            this.label11.Text = "Gelir ve Giderleri Görüntüle";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.Location = new System.Drawing.Point(7, 30);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(151, 15);
            this.label12.TabIndex = 14;
            this.label12.Text = "Gelir / Gider Gösterme";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label10.Location = new System.Drawing.Point(7, 50);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(103, 15);
            this.label10.TabIndex = 16;
            this.label10.Text = "Satış Raporları";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // satisgroup
            // 
            this.satisgroup.BackColor = System.Drawing.Color.Purple;
            this.satisgroup.Controls.Add(this.label10);
            this.satisgroup.Controls.Add(this.label17);
            this.satisgroup.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.satisgroup.Location = new System.Drawing.Point(828, 210);
            this.satisgroup.Name = "satisgroup";
            this.satisgroup.Size = new System.Drawing.Size(210, 142);
            this.satisgroup.TabIndex = 18;
            this.satisgroup.TabStop = false;
            this.satisgroup.Text = "Satış ve Teklif Yönetimi";
            this.satisgroup.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(7, 30);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(190, 15);
            this.label17.TabIndex = 13;
            this.label17.Text = "Fatura ve Makbuz Oluşturma";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(261, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(0, 0);
            this.button1.TabIndex = 20;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.button3);
            this.panel1.Location = new System.Drawing.Point(-9, -23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1283, 56);
            this.panel1.TabIndex = 21;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Location = new System.Drawing.Point(1209, 29);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(52, 23);
            this.button3.TabIndex = 22;
            this.button3.Text = "X";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button2.BackgroundImage")));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(493, 214);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(161, 78);
            this.button2.TabIndex = 22;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button4
            // 
            this.button4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button4.BackgroundImage")));
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Location = new System.Drawing.Point(12, 177);
            this.button4.Name = "button4";
            this.button4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button4.Size = new System.Drawing.Size(161, 78);
            this.button4.TabIndex = 23;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button5.BackgroundImage")));
            this.button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Location = new System.Drawing.Point(172, 177);
            this.button5.Name = "button5";
            this.button5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button5.Size = new System.Drawing.Size(161, 78);
            this.button5.TabIndex = 24;
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button6.BackgroundImage")));
            this.button6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Location = new System.Drawing.Point(12, 254);
            this.button6.Name = "button6";
            this.button6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button6.Size = new System.Drawing.Size(161, 78);
            this.button6.TabIndex = 25;
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button7.BackgroundImage")));
            this.button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Location = new System.Drawing.Point(172, 254);
            this.button7.Name = "button7";
            this.button7.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button7.Size = new System.Drawing.Size(161, 78);
            this.button7.TabIndex = 26;
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button8
            // 
            this.button8.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button8.BackgroundImage")));
            this.button8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Location = new System.Drawing.Point(332, 177);
            this.button8.Name = "button8";
            this.button8.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button8.Size = new System.Drawing.Size(161, 78);
            this.button8.TabIndex = 27;
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button9
            // 
            this.button9.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button9.BackgroundImage")));
            this.button9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Location = new System.Drawing.Point(332, 254);
            this.button9.Name = "button9";
            this.button9.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button9.Size = new System.Drawing.Size(161, 78);
            this.button9.TabIndex = 28;
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // kullanicigroup
            // 
            this.kullanicigroup.BackColor = System.Drawing.Color.DarkBlue;
            this.kullanicigroup.Controls.Add(this.label19);
            this.kullanicigroup.Controls.Add(this.label21);
            this.kullanicigroup.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.kullanicigroup.Location = new System.Drawing.Point(618, 177);
            this.kullanicigroup.Name = "kullanicigroup";
            this.kullanicigroup.Size = new System.Drawing.Size(210, 142);
            this.kullanicigroup.TabIndex = 19;
            this.kullanicigroup.TabStop = false;
            this.kullanicigroup.Text = "Kullanıcı Yönetimi";
            this.kullanicigroup.Visible = false;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(7, 50);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(199, 15);
            this.label19.TabIndex = 15;
            this.label19.Text = "Kullanıcılar ve Yetki Seviyeleri";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(7, 30);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(145, 15);
            this.label21.TabIndex = 13;
            this.label21.Text = "Yeni Kullanıcı Oluştur";
            this.label21.Click += new System.EventHandler(this.label21_Click);
            // 
            // istatistikgroup
            // 
            this.istatistikgroup.BackColor = System.Drawing.Color.Yellow;
            this.istatistikgroup.Controls.Add(this.label2);
            this.istatistikgroup.Controls.Add(this.label1);
            this.istatistikgroup.Controls.Add(this.label5);
            this.istatistikgroup.Cursor = System.Windows.Forms.Cursors.Default;
            this.istatistikgroup.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.istatistikgroup.Location = new System.Drawing.Point(1042, 509);
            this.istatistikgroup.Name = "istatistikgroup";
            this.istatistikgroup.Size = new System.Drawing.Size(210, 142);
            this.istatistikgroup.TabIndex = 20;
            this.istatistikgroup.TabStop = false;
            this.istatistikgroup.Text = "Analiz ve Bilgilendirme";
            this.istatistikgroup.Visible = false;
            this.istatistikgroup.Enter += new System.EventHandler(this.istatistikgroup_Enter);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 30);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 15);
            this.label5.TabIndex = 13;
            this.label5.Text = "Müşteriler";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Peru;
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Location = new System.Drawing.Point(12, 40);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1240, 131);
            this.panel2.TabIndex = 29;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(155, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(152, 25);
            this.label6.TabIndex = 22;
            this.label6.Text = "                    ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(30, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(85, 85);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 15);
            this.label1.TabIndex = 14;
            this.label1.Text = "Tüm İşlemler";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 70);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 15);
            this.label2.TabIndex = 15;
            this.label2.Text = "Toplam Ciro";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.istatistikgroup);
            this.Controls.Add(this.kullanicigroup);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.satisgroup);
            this.Controls.Add(this.finansgroup);
            this.Controls.Add(this.aracgroup);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.satisdata);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form1";
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.satisdata)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.aracgroup.ResumeLayout(false);
            this.aracgroup.PerformLayout();
            this.finansgroup.ResumeLayout(false);
            this.finansgroup.PerformLayout();
            this.satisgroup.ResumeLayout(false);
            this.satisgroup.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.kullanicigroup.ResumeLayout(false);
            this.kullanicigroup.PerformLayout();
            this.istatistikgroup.ResumeLayout(false);
            this.istatistikgroup.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView satisdata;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox aracgroup;
        private System.Windows.Forms.Label sekle;
        private System.Windows.Forms.Label ssor;
        private System.Windows.Forms.Label sgor;
        private System.Windows.Forms.GroupBox finansgroup;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox satisgroup;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.GroupBox kullanicigroup;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.GroupBox istatistikgroup;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

