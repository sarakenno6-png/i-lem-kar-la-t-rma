using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace işlem_karşılaştırma
{
    public partial class FormSkor : Form
    {
        string kullanici;
        DataTable dt;

        public FormSkor(string kullaniciAdi)
        {
            InitializeComponent();
            kullanici = kullaniciAdi;
            this.Load += FormSkor_Load;
            Gorunum();
        }

        void Gorunum()
        {
            Color pembe = Color.FromArgb(255, 128, 255);
            Color gri = Color.FromArgb(36, 36, 36);

            this.Text = "Skorlar";
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;
            this.ClientSize = new Size(950, 580);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            var baslik = new Label();
            baslik.Text = "SKORLARIM";
            baslik.BackColor = pembe;
            baslik.ForeColor = Color.White;
            baslik.Font = new Font("Arial", 22F, FontStyle.Bold);
            baslik.TextAlign = ContentAlignment.MiddleCenter;
            baslik.SetBounds(0, 0, 950, 70);
            this.Controls.Add(baslik);

            dgvSkor.SetBounds(20, 90, 400, 400);
            dgvSkor.BackgroundColor = gri;
            dgvSkor.BorderStyle = BorderStyle.None;
            dgvSkor.EnableHeadersVisualStyles = false;
            dgvSkor.ColumnHeadersDefaultCellStyle.BackColor = pembe;
            dgvSkor.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSkor.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11F, FontStyle.Bold);
            dgvSkor.DefaultCellStyle.BackColor = gri;
            dgvSkor.DefaultCellStyle.ForeColor = Color.White;
            dgvSkor.DefaultCellStyle.SelectionBackColor = pembe;
            dgvSkor.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSkor.RowHeadersVisible = false;
            dgvSkor.AllowUserToAddRows = false;
            dgvSkor.ReadOnly = true;
            dgvSkor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            chart1.SetBounds(440, 90, 490, 400);
            chart1.BackColor = gri;
            chart1.ChartAreas[0].BackColor = gri;
            chart1.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.White;
            chart1.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.White;
            chart1.ChartAreas[0].AxisX.LineColor = Color.White;
            chart1.ChartAreas[0].AxisY.LineColor = Color.White;
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(70, 70, 70);
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(70, 70, 70);
            chart1.Legends.Clear();

            btnDisaAktar.SetBounds(20, 510, 400, 50);
            btnDisaAktar.BackColor = gri;
            btnDisaAktar.ForeColor = Color.White;
            btnDisaAktar.FlatStyle = FlatStyle.Flat;
            btnDisaAktar.FlatAppearance.BorderColor = Color.White;
            btnDisaAktar.Font = new Font("Arial", 13F, FontStyle.Bold);
            btnDisaAktar.UseVisualStyleBackColor = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void FormSkor_Load(object sender, EventArgs e)
        {
            dt = VeriTabani.SkorlariGetir(kullanici);
            dgvSkor.DataSource = dt;

            chart1.Series.Clear();
            var seri = chart1.Series.Add("Puan");
            seri.ChartType = SeriesChartType.Column;
            seri.Color = Color.FromArgb(255, 128, 255);
            foreach (DataRow r in dt.Rows)
                seri.Points.AddXY(r["Tarih"].ToString(), Convert.ToInt32(r["Puan"]));
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog();
            sfd.Filter = "CSV dosyası|*.csv|Metin dosyası|*.txt";
            sfd.FileName = kullanici + "_skorlar";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (var sw = new StreamWriter(sfd.FileName))
                {
                    sw.WriteLine("Tarih;Puan;Seviye");
                    foreach (DataRow r in dt.Rows)
                        sw.WriteLine(r["Tarih"] + ";" + r["Puan"] + ";" + r["Seviye"]);
                }
                MessageBox.Show("Dosya kaydedildi.");
            }
        }
    }
}