using System;
using System.Windows.Forms;

namespace işlem_karşılaştırma
{
    public partial class işlem_yarişma : Form
    {
        string kullanici;
        int puan = 0, seviye = 1, can = 3, kalanSure;
        int solDeger, sagDeger;
        Random rnd = new Random();

        public işlem_yarişma(string kullaniciAdi)
        {
            InitializeComponent();
            kullanici = kullaniciAdi;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblSol_Paint(object sender, PaintEventArgs e)
        {
        }

        private void işlem_yarişma_Load(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            YeniSoru();
        }

        int SeviyeSuresi()
        {
            if (seviye == 1) return 15;
            if (seviye == 2) return 12;
            return 10;
        }

        int IslemUret(out string metin)
        {
            int a, b, c;

            if (seviye == 1)
            {
                a = rnd.Next(1, 21);
                b = rnd.Next(1, 21);
                if (rnd.Next(2) == 0) { metin = a + " + " + b; return a + b; }
                else { metin = a + " - " + b; return a - b; }
            }

            if (seviye == 2)
            {
                a = rnd.Next(2, 13);
                b = rnd.Next(2, 13);
                metin = a + " x " + b;
                return a * b;
            }

            a = rnd.Next(2, 13);
            b = rnd.Next(2, 13);
            c = rnd.Next(1, 31);
            if (rnd.Next(2) == 0) { metin = a + " x " + b + " + " + c; return a * b + c; }
            else { metin = a + " x " + b + " - " + c; return a * b - c; }
        }

        void YeniSoru()
        {
            string solMetin, sagMetin;
            solDeger = IslemUret(out solMetin);

            if (rnd.Next(4) == 0)
            {
                int k = rnd.Next(1, 10);
                sagMetin = (solDeger + k) + " - " + k;
                sagDeger = solDeger;
            }
            else
            {
                sagDeger = IslemUret(out sagMetin);
            }

            lblSol.Text = solMetin;
            lblSag.Text = sagMetin;

            kalanSure = SeviyeSuresi();
            Guncelle();
            timer1.Start();
        }

        void Guncelle()
        {
            lblSure.Text = "SÜRE : " + kalanSure;
            lblPuan.Text = "PUAN : " + puan;
            lblSeviye.Text = "SEVİYE : " + seviye;
            lblCan.Text = "CAN : " + can;
        }

        void CevapKontrol(string secim)
        {
            timer1.Stop();

            string dogru;
            if (solDeger < sagDeger) dogru = "<";
            else if (solDeger > sagDeger) dogru = ">";
            else dogru = "=";

            if (secim == dogru)
            {
                puan += 10;
                seviye = Math.Min(3, puan / 50 + 1);
                YeniSoru();
            }
            else
            {
                Yanlis();
            }
        }

        void Yanlis()
        {
            can--;
            if (can <= 0)
            {
                OyunBitir();
            }
            else
            {
                YeniSoru();
            }
        }

        void OyunBitir()
        {
            timer1.Stop();
            VeriTabani.SkorKaydet(kullanici, puan, seviye);
            Guncelle();
            MessageBox.Show("Oyun bitti!\nPuanın: " + puan + "\nSeviye: " + seviye);
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            lblSure.Text = "SÜRE : " + kalanSure;
            if (kalanSure <= 0)
            {
                timer1.Stop();
                Yanlis();
            }
        }

        private void btnkucuk_Click(object sender, EventArgs e)
        {
            CevapKontrol("<");
        }

        private void btnesit_Click(object sender, EventArgs e)
        {
            CevapKontrol("=");
        }

        private void btnbuyuk_Click(object sender, EventArgs e)
        {
            CevapKontrol(">");
        }
    }
}