using System;
using System.Drawing;
using System.Windows.Forms;

namespace işlem_karşılaştırma
{
    public partial class FormMenu : Form
    {
        string kullanici;

        public FormMenu(string kullaniciAdi)
        {
            InitializeComponent();
            kullanici = kullaniciAdi;
            lblHosgeldin.Text = "Hoş geldin, " + kullanici;
            Gorunum();
        }

        void Gorunum()
        {
            Color pembe = Color.FromArgb(255, 128, 255);

            this.Text = "Ana Menü";
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;
            this.ClientSize = new Size(700, 420);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            menuStrip1.BackColor = pembe;
            menuStrip1.ForeColor = Color.White;
            menuStrip1.Font = new Font("Arial", 12F, FontStyle.Bold);

            var baslik = new Label();
            baslik.Text = "MATEMATİK İŞLEM YARIŞI";
            baslik.BackColor = pembe;
            baslik.ForeColor = Color.White;
            baslik.Font = new Font("Arial", 22F, FontStyle.Bold);
            baslik.TextAlign = ContentAlignment.MiddleCenter;
            baslik.SetBounds(0, 40, 700, 80);
            this.Controls.Add(baslik);

            lblHosgeldin.AutoSize = false;
            lblHosgeldin.SetBounds(100, 190, 500, 70);
            lblHosgeldin.BackColor = Color.FromArgb(36, 36, 36);
            lblHosgeldin.ForeColor = Color.White;
            lblHosgeldin.Font = new Font("Calibri", 20F, FontStyle.Bold);
            lblHosgeldin.TextAlign = ContentAlignment.MiddleCenter;

            var ipucu = new Label();
            ipucu.Text = "Oynamak için üstteki menüden OYNA'yı seç.";
            ipucu.ForeColor = Color.White;
            ipucu.Font = new Font("Arial", 12F);
            ipucu.TextAlign = ContentAlignment.MiddleCenter;
            ipucu.SetBounds(100, 290, 500, 40);
            this.Controls.Add(ipucu);
        }

        private void oynaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new işlem_yarişma(kullanici).ShowDialog();
        }

        private void skorlarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new FormSkor(kullanici).ShowDialog();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}