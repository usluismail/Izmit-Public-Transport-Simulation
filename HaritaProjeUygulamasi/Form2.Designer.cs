namespace HaritaProjeUygulamasi
{
    partial class IzmitYolculukSistemi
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
            components = new System.ComponentModel.Container();
            webView2 = new Microsoft.Web.WebView2.WinForms.WebView2();
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtEnYakinDurak = new TextBox();
            label3 = new Label();
            txtKonum = new TextBox();
            label4 = new Label();
            groupBox3 = new GroupBox();
            label5 = new Label();
            radioKullaniciYetiskin = new RadioButton();
            radioKullaniciYasli = new RadioButton();
            radioKullaniciOgrenci = new RadioButton();
            groupBox4 = new GroupBox();
            radioOdemeKenkart = new RadioButton();
            radioOdemeNakit = new RadioButton();
            radioOdemeKredi = new RadioButton();
            UygunRotayiBul = new Button();
            groupBox2 = new GroupBox();
            label2 = new Label();
            txtHedefKonum = new TextBox();
            ComboBoxHedefRota = new ComboBox();
            button2 = new Button();
            listBoxRotaGoster = new ListBox();
            listBoxGuzergahlariGoster = new ListBox();
            ContextMenuStrip1 = new ContextMenuStrip(components);
            menuBaslangicSec = new ToolStripMenuItem();
            menuHedefSec = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)webView2).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            ContextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // webView2
            // 
            webView2.AllowExternalDrop = true;
            webView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            webView2.CreationProperties = null;
            webView2.DefaultBackgroundColor = Color.White;
            webView2.Location = new Point(329, 0);
            webView2.Name = "webView2";
            webView2.Size = new Size(608, 490);
            webView2.TabIndex = 1;
            webView2.ZoomFactor = 1D;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtEnYakinDurak);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtKonum);
            groupBox1.Location = new Point(2, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(327, 146);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(13, 76);
            label1.Name = "label1";
            label1.Size = new Size(184, 28);
            label1.TabIndex = 6;
            label1.Text = "EN YAKIN DURAK:";
            // 
            // txtEnYakinDurak
            // 
            txtEnYakinDurak.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEnYakinDurak.BackColor = Color.White;
            txtEnYakinDurak.Location = new Point(0, 108);
            txtEnYakinDurak.Name = "txtEnYakinDurak";
            txtEnYakinDurak.Size = new Size(321, 23);
            txtEnYakinDurak.TabIndex = 5;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(14, 19);
            label3.Name = "label3";
            label3.Size = new Size(188, 28);
            label3.TabIndex = 2;
            label3.Text = "SEÇİLEN KONUM : ";
            // 
            // txtKonum
            // 
            txtKonum.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtKonum.BackColor = Color.White;
            txtKonum.BorderStyle = BorderStyle.FixedSingle;
            txtKonum.Location = new Point(0, 50);
            txtKonum.Name = "txtKonum";
            txtKonum.Size = new Size(321, 23);
            txtKonum.TabIndex = 4;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(0, 67);
            label4.Name = "label4";
            label4.Size = new Size(269, 28);
            label4.TabIndex = 3;
            label4.Text = "HEDEFE EN YAKIN DURAK :";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.AliceBlue;
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(radioKullaniciYetiskin);
            groupBox3.Controls.Add(radioKullaniciYasli);
            groupBox3.Controls.Add(radioKullaniciOgrenci);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox3.Location = new Point(2, 276);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(161, 119);
            groupBox3.TabIndex = 13;
            groupBox3.TabStop = false;
            groupBox3.Text = "KULLANICI TİPİ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(255, 255, 192);
            label5.Location = new Point(18, 28);
            label5.Name = "label5";
            label5.Size = new Size(0, 21);
            label5.TabIndex = 10;
            // 
            // radioKullaniciYetiskin
            // 
            radioKullaniciYetiskin.AutoSize = true;
            radioKullaniciYetiskin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            radioKullaniciYetiskin.Location = new Point(13, 53);
            radioKullaniciYetiskin.Name = "radioKullaniciYetiskin";
            radioKullaniciYetiskin.Size = new Size(81, 25);
            radioKullaniciYetiskin.TabIndex = 7;
            radioKullaniciYetiskin.TabStop = true;
            radioKullaniciYetiskin.Text = "Yetişkin";
            radioKullaniciYetiskin.UseVisualStyleBackColor = true;
            // 
            // radioKullaniciYasli
            // 
            radioKullaniciYasli.AutoSize = true;
            radioKullaniciYasli.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            radioKullaniciYasli.Location = new Point(13, 78);
            radioKullaniciYasli.Name = "radioKullaniciYasli";
            radioKullaniciYasli.Size = new Size(109, 25);
            radioKullaniciYasli.TabIndex = 8;
            radioKullaniciYasli.TabStop = true;
            radioKullaniciYasli.Text = "65 Yaş Üstü";
            radioKullaniciYasli.UseVisualStyleBackColor = true;
            // 
            // radioKullaniciOgrenci
            // 
            radioKullaniciOgrenci.AutoSize = true;
            radioKullaniciOgrenci.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            radioKullaniciOgrenci.Location = new Point(13, 28);
            radioKullaniciOgrenci.Name = "radioKullaniciOgrenci";
            radioKullaniciOgrenci.Size = new Size(83, 25);
            radioKullaniciOgrenci.TabIndex = 6;
            radioKullaniciOgrenci.TabStop = true;
            radioKullaniciOgrenci.Text = "Öğrenci";
            radioKullaniciOgrenci.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.AliceBlue;
            groupBox4.Controls.Add(radioOdemeKenkart);
            groupBox4.Controls.Add(radioOdemeNakit);
            groupBox4.Controls.Add(radioOdemeKredi);
            groupBox4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.Location = new Point(166, 277);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(163, 119);
            groupBox4.TabIndex = 14;
            groupBox4.TabStop = false;
            groupBox4.Text = "ÖDEME YÖNTEMİ";
            // 
            // radioOdemeKenkart
            // 
            radioOdemeKenkart.AutoSize = true;
            radioOdemeKenkart.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            radioOdemeKenkart.Location = new Point(15, 84);
            radioOdemeKenkart.Name = "radioOdemeKenkart";
            radioOdemeKenkart.Size = new Size(81, 25);
            radioOdemeKenkart.TabIndex = 2;
            radioOdemeKenkart.TabStop = true;
            radioOdemeKenkart.Text = "Kenkart";
            radioOdemeKenkart.UseVisualStyleBackColor = true;
            // 
            // radioOdemeNakit
            // 
            radioOdemeNakit.AutoSize = true;
            radioOdemeNakit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            radioOdemeNakit.Location = new Point(15, 55);
            radioOdemeNakit.Name = "radioOdemeNakit";
            radioOdemeNakit.Size = new Size(65, 25);
            radioOdemeNakit.TabIndex = 1;
            radioOdemeNakit.TabStop = true;
            radioOdemeNakit.Text = "Nakit";
            radioOdemeNakit.UseVisualStyleBackColor = true;
            // 
            // radioOdemeKredi
            // 
            radioOdemeKredi.AutoSize = true;
            radioOdemeKredi.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            radioOdemeKredi.Location = new Point(15, 28);
            radioOdemeKredi.Name = "radioOdemeKredi";
            radioOdemeKredi.Size = new Size(97, 24);
            radioOdemeKredi.TabIndex = 0;
            radioOdemeKredi.TabStop = true;
            radioOdemeKredi.Text = "Kredi Kartı";
            radioOdemeKredi.UseVisualStyleBackColor = true;
            // 
            // UygunRotayiBul
            // 
            UygunRotayiBul.BackColor = Color.SteelBlue;
            UygunRotayiBul.FlatAppearance.BorderSize = 0;
            UygunRotayiBul.FlatStyle = FlatStyle.Flat;
            UygunRotayiBul.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            UygunRotayiBul.ForeColor = Color.White;
            UygunRotayiBul.Location = new Point(2, 392);
            UygunRotayiBul.Name = "UygunRotayiBul";
            UygunRotayiBul.Size = new Size(327, 52);
            UygunRotayiBul.TabIndex = 15;
            UygunRotayiBul.Text = "UYGUN ROTAYI BUL";
            UygunRotayiBul.UseVisualStyleBackColor = false;
            UygunRotayiBul.Click += UygunRotayiBul_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DarkGray;
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(txtHedefKonum);
            groupBox2.Controls.Add(ComboBoxHedefRota);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(2, 137);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(327, 137);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(0, 10);
            label2.Name = "label2";
            label2.Size = new Size(250, 28);
            label2.TabIndex = 6;
            label2.Text = "SEÇİLEN HEDEF KONUM :";
            // 
            // txtHedefKonum
            // 
            txtHedefKonum.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtHedefKonum.BackColor = Color.White;
            txtHedefKonum.Location = new Point(0, 98);
            txtHedefKonum.Name = "txtHedefKonum";
            txtHedefKonum.Size = new Size(327, 23);
            txtHedefKonum.TabIndex = 5;
            // 
            // ComboBoxHedefRota
            // 
            ComboBoxHedefRota.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ComboBoxHedefRota.BackColor = Color.White;
            ComboBoxHedefRota.FormattingEnabled = true;
            ComboBoxHedefRota.Location = new Point(0, 41);
            ComboBoxHedefRota.Name = "ComboBoxHedefRota";
            ComboBoxHedefRota.Size = new Size(327, 23);
            ComboBoxHedefRota.TabIndex = 4;
            ComboBoxHedefRota.SelectedIndexChanged += ComboBoxHedefRota_SelectedIndexChanged_1;
            // 
            // button2
            // 
            button2.BackColor = Color.SteelBlue;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = Color.White;
            button2.Location = new Point(2, 448);
            button2.Name = "button2";
            button2.Size = new Size(327, 46);
            button2.TabIndex = 17;
            button2.Text = "TEMİZLE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // listBoxRotaGoster
            // 
            listBoxRotaGoster.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxRotaGoster.BackColor = SystemColors.InactiveCaption;
            listBoxRotaGoster.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            listBoxRotaGoster.FormattingEnabled = true;
            listBoxRotaGoster.ItemHeight = 20;
            listBoxRotaGoster.Location = new Point(2, 494);
            listBoxRotaGoster.Name = "listBoxRotaGoster";
            listBoxRotaGoster.Size = new Size(327, 184);
            listBoxRotaGoster.TabIndex = 18;
            listBoxRotaGoster.SelectedIndexChanged += listBoxRotaGoster_SelectedIndexChanged;
            // 
            // listBoxGuzergahlariGoster
            // 
            listBoxGuzergahlariGoster.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxGuzergahlariGoster.BackColor = Color.Gainsboro;
            listBoxGuzergahlariGoster.FormattingEnabled = true;
            listBoxGuzergahlariGoster.ItemHeight = 15;
            listBoxGuzergahlariGoster.Location = new Point(329, 494);
            listBoxGuzergahlariGoster.Name = "listBoxGuzergahlariGoster";
            listBoxGuzergahlariGoster.Size = new Size(608, 184);
            listBoxGuzergahlariGoster.TabIndex = 19;
            // 
            // ContextMenuStrip1
            // 
            ContextMenuStrip1.Items.AddRange(new ToolStripItem[] { menuBaslangicSec, menuHedefSec });
            ContextMenuStrip1.Name = "contextMenuStrip1";
            ContextMenuStrip1.Size = new Size(213, 48);
            // 
            // menuBaslangicSec
            // 
            menuBaslangicSec.Name = "menuBaslangicSec";
            menuBaslangicSec.Size = new Size(212, 22);
            menuBaslangicSec.Text = "🚩 Başlangıç Olarak Ayarla";
            menuBaslangicSec.Click += menuBaslangicSec_Click;
            // 
            // menuHedefSec
            // 
            menuHedefSec.Name = "menuHedefSec";
            menuHedefSec.Size = new Size(212, 22);
            menuHedefSec.Text = "🎯 Hedef Olarak Ayarla";
            menuHedefSec.Click += menuHedefSec_Click;
            // 
            // IzmitYolculukSistemi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(938, 673);
            Controls.Add(listBoxGuzergahlariGoster);
            Controls.Add(listBoxRotaGoster);
            Controls.Add(button2);
            Controls.Add(groupBox2);
            Controls.Add(UygunRotayiBul);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(webView2);
            Name = "IzmitYolculukSistemi";
            Text = "IzmitYolculukSistemi";
            ((System.ComponentModel.ISupportInitialize)webView2).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ContextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView2;
        private GroupBox groupBox1;
        private Label label3;
        private Label label4;
        private TextBox txtKonum;
        private GroupBox groupBox3;
        private Label label5;
        private RadioButton radioKullaniciYetiskin;
        private RadioButton radioKullaniciYasli;
        private RadioButton radioKullaniciOgrenci;
        private GroupBox groupBox4;
        private RadioButton radioOdemeKenkart;
        private RadioButton radioOdemeNakit;
        private RadioButton radioOdemeKredi;
        private Button UygunRotayiBul;
        private GroupBox groupBox2;
        private ComboBox ComboBoxHedefRota;
        private Label label1;
        private TextBox txtEnYakinDurak;
        private Button button2;
        private ListBox listBoxRotaGoster;
        private ListBox listBoxGuzergahlariGoster;
        private TextBox txtHedefKonum;
        private ContextMenuStrip ContextMenuStrip1;
        private ToolStripMenuItem menuBaslangicSec;
        private ToolStripMenuItem menuHedefSec;
        private Label label2;
    }
}