using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class TebakBuahSayurForm : Form
    {
        private Label lblPetunjuk1, lblPetunjuk2, lblPetunjuk3;
        private TextBox txtJawaban;
        private ComboBox cmbJenis;
        private Label lblStatus;
        private Button btnCek, btnReset, btnNext;
        private int skor = 0;
        private int indeksSoal = 0;
        private List<SoalBuahSayur> daftarSoal;

        public TebakBuahSayurForm()
        {
            this.Text = "Tebak-Tebakan Buah & Sayur";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            InisialisasiSoal();

            Label judul = new Label() { Text = "TEBAK-TEBAKAN BUAH & SAYUR", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(120, 15), AutoSize = true };

            lblPetunjuk1 = new Label() { Location = new Point(30, 60), AutoSize = true };
            lblPetunjuk2 = new Label() { Location = new Point(30, 90), AutoSize = true };
            lblPetunjuk3 = new Label() { Location = new Point(30, 120), AutoSize = true };

            Label lblJawab = new Label() { Text = "Jawaban Anda:", Location = new Point(30, 170), AutoSize = true };
            txtJawaban = new TextBox() { Location = new Point(130, 167), Width = 150 };

            Label lblJenis = new Label() { Text = "Jenis Tanaman:", Location = new Point(30, 210), AutoSize = true };
            cmbJenis = new ComboBox() { Location = new Point(130, 207), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbJenis.Items.AddRange(new string[] { "Buah", "Sayur" });
            cmbJenis.SelectedIndex = 0;

            lblStatus = new Label() { Text = "STATUS: Menunggu Input...", Location = new Point(30, 270), AutoSize = true, ForeColor = Color.Gray };

            btnCek = new Button() { Text = "Cek Jawaban", Location = new Point(30, 320), Size = new Size(100, 35), BackColor = Color.LightYellow };
            btnReset = new Button() { Text = "Reset", Location = new Point(150, 320), Size = new Size(80, 35), BackColor = Color.LightGray };
            btnNext = new Button() { Text = "Soal Berikutnya", Location = new Point(250, 320), Size = new Size(110, 35), BackColor = Color.LightBlue, Enabled = false };

            btnCek.Click += BtnCek_Click;
            btnReset.Click += BtnReset_Click;
            btnNext.Click += BtnNext_Click;

            TampilkanSoal();

            this.Controls.Add(judul);
            this.Controls.Add(lblPetunjuk1);
            this.Controls.Add(lblPetunjuk2);
            this.Controls.Add(lblPetunjuk3);
            this.Controls.Add(lblJawab);
            this.Controls.Add(txtJawaban);
            this.Controls.Add(lblJenis);
            this.Controls.Add(cmbJenis);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnCek);
            this.Controls.Add(btnReset);
            this.Controls.Add(btnNext);
        }

        private void InisialisasiSoal()
        {
            daftarSoal = new List<SoalBuahSayur>
            {
                new SoalBuahSayur("Merah, Bulat", "Bulat", "Manis", "apel", "Buah"),
                new SoalBuahSayur("Kuning, Bulan sabit", "Lengkung", "Manis", "pisang", "Buah"),
                new SoalBuahSayur("Oranye, Panjang", "Runcing", "Manis & segar", "wortel", "Sayur"),
                new SoalBuahSayur("Hijau, Lonjong", "Bersisik", "Asam segar", "nanas", "Buah"),
                new SoalBuahSayur("Ungu, Bulat", "Bulat", "Manis", "terong", "Sayur")
            };
        }

        private void TampilkanSoal()
        {
            var soal = daftarSoal[indeksSoal];
            lblPetunjuk1.Text = $"Petunjuk 1 (Warna/Bentuk): {soal.Petunjuk1}";
            lblPetunjuk2.Text = $"Petunjuk 2 (Bentuk): {soal.Petunjuk2}";
            lblPetunjuk3.Text = $"Petunjuk 3 (Rasa): {soal.Petunjuk3}";
            txtJawaban.Clear();
            cmbJenis.SelectedIndex = 0;
            lblStatus.Text = "STATUS: Menunggu Input...";
            lblStatus.ForeColor = Color.Gray;
            btnCek.Enabled = true;
            btnNext.Enabled = false;
        }

        private void BtnCek_Click(object sender, EventArgs e)
        {
            string jawaban = txtJawaban.Text.Trim().ToLower();
            string jenis = cmbJenis.SelectedItem.ToString();
            var soal = daftarSoal[indeksSoal];

            if (jawaban == soal.Jawaban && jenis == soal.Jenis)
            {
                skor += 10;
                lblStatus.Text = $"✅ BENAR! +10 poin (Skor: {skor})";
                lblStatus.ForeColor = Color.Green;
                btnCek.Enabled = false;
                btnNext.Enabled = true;
            }
            else if (jawaban == soal.Jawaban)
            {
                lblStatus.Text = $"⚠️ Jenis salah. Jawaban benar, tapi jenis keliru. (Skor: {skor})";
                lblStatus.ForeColor = Color.Orange;
                btnCek.Enabled = false;
                btnNext.Enabled = true;
            }
            else
            {
                lblStatus.Text = $"❌ SALAH! Jawaban: {soal.Jawaban} ({soal.Jenis}). Skor tetap {skor}";
                lblStatus.ForeColor = Color.Red;
                btnCek.Enabled = false;
                btnNext.Enabled = true;
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtJawaban.Clear();
            cmbJenis.SelectedIndex = 0;
            lblStatus.Text = "STATUS: Menunggu Input...";
            lblStatus.ForeColor = Color.Gray;
            btnCek.Enabled = true;
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            indeksSoal++;
            if (indeksSoal < daftarSoal.Count)
            {
                TampilkanSoal();
            }
            else
            {
                MessageBox.Show($"Permainan selesai! Skor akhir Anda: {skor}", "Game Over");
                this.Close();
            }
        }
    }

    public class SoalBuahSayur
    {
        public string Petunjuk1 { get; set; }
        public string Petunjuk2 { get; set; }
        public string Petunjuk3 { get; set; }
        public string Jawaban { get; set; }
        public string Jenis { get; set; }

        public SoalBuahSayur(string p1, string p2, string p3, string jawab, string jenis)
        {
            Petunjuk1 = p1;
            Petunjuk2 = p2;
            Petunjuk3 = p3;
            Jawaban = jawab;
            Jenis = jenis;
        }
    }
}