using System;
using System.Drawing;
using System.Windows.Forms;

namespace işlem_karşılaştırma
{
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();

            btnKayit.Click -= btnKayit_Click;
            btnKayit.Click += btnKayit_Click;
            btnGiris.Click -= btnGiris_Click;
            btnGiris.Click += btnGiris_Click;

            Gorunum();
        }

        void Gorunum()
        {
            Color pembe = Color.FromArgb(255, 128, 255);
            Color gri = Color.FromArgb(36, 36, 36);

            this.Text = "Giriş";
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;
            this.ClientSize = new Size(600, 420);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            var baslik = new Label();
            baslik.Text = "MATEMATİK İŞLEM YARIŞI";
            baslik.BackColor = pembe;
            baslik.ForeColor = Color.White;
            baslik.Font = new Font("Arial", 22F, FontStyle.Bold);
            baslik.TextAlign = ContentAlignment.MiddleCenter;
            baslik.SetBounds(0, 0, 600, 80);
            this.Controls.Add(baslik);

            var l1 = new Label();
            l1.Text = "KULLANICI ADI";
            l1.AutoSize = true;
            l1.BackColor = pembe;
            l1.ForeColor = Color.White;
            l1.Font = new Font("Cambria", 12F, FontStyle.Bold);
            l1.Location = new Point(100, 125);
            this.Controls.Add(l1);

            var l2 = new Label();
            l2.Text = "ŞİFRE";
            l2.AutoSize = true;
            l2.BackColor = pembe;
            l2.ForeColor = Color.White;
            l2.Font = new Font("Cambria", 12F, FontStyle.Bold);
            l2.Location = new Point(100, 195);
            this.Controls.Add(l2);

            txtKullanici.SetBounds(100, 155, 400, 30);
            txtSifre.SetBounds(100, 225, 400, 30);
            foreach (var t in new[] { txtKullanici, txtSifre })
            {
                t.BackColor = gri;
                t.ForeColor = Color.White;
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = new Font("Arial", 14F);
            }

            btnGiris.SetBounds(100, 295, 190, 60);
            btnKayit.SetBounds(310, 295, 190, 60);
            foreach (var b in new[] { btnGiris, btnKayit })
            {
                b.BackColor = gri;
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = Color.White;
                b.Font = new Font("Arial", 14F, FontStyle.Bold);
                b.UseVisualStyleBackColor = false;
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            if (txtKullanici.Text.Trim() == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.");
                return;
            }
            if (VeriTabani.KayitOl(txtKullanici.Text.Trim(), txtSifre.Text))
                MessageBox.Show("Kayıt başarılı, giriş yapabilirsin.");
            else
                MessageBox.Show("Bu kullanıcı adı zaten var.");
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (VeriTabani.GirisYap(txtKullanici.Text.Trim(), txtSifre.Text))
            {
                var menu = new FormMenu(txtKullanici.Text.Trim());
                menu.FormClosed += (s, a) => this.Close();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
            }
        }
    }
}