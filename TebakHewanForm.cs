using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AppUprak
{
    public class TebakHewanForm : Form
    {
        private Label lblPetunjuk1, lblPetunjuk2;
        private TextBox txtJawaban;
        private ComboBox cmbKategori;
        private Label lblStatus;
        private PictureBox pictureBoxHewan;
        private Button btnCek, btnReset, btnNext;
        private int skor = 0;
        private int indeksSoal = 0;
        private List<SoalHewan> daftarSoal;

        public TebakHewanForm()
        {
            this.Text = "Tebak-Tebakan Nama Hewan";
            this.Size = new Size(580, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            InisialisasiSoal();

            Label judul = new Label() { Text = "TEBAK-TEBAKAN NAMA HEWAN", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(170, 15), AutoSize = true };

            pictureBoxHewan = new PictureBox()
            {
                Location = new Point(30, 50),
                Size = new Size(180, 150),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray,
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            lblPetunjuk1 = new Label() { Location = new Point(230, 60), AutoSize = true };
            lblPetunjuk2 = new Label() { Location = new Point(230, 100), AutoSize = true };

            Label lblJawab = new Label() { Text = "Jawaban Anda:", Location = new Point(230, 150), AutoSize = true };
            txtJawaban = new TextBox() { Location = new Point(330, 147), Width = 160 };

            Label lblKategori = new Label() { Text = "Kategori:", Location = new Point(230, 190), AutoSize = true };
            cmbKategori = new ComboBox() { Location = new Point(330, 187), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbKategori.Items.AddRange(new string[] { "Mamalia", "Reptil", "Burung", "Ikan", "Amfibi" });
            cmbKategori.SelectedIndex = 0;

            lblStatus = new Label() { Text = "STATUS: Menunggu Input...", Location = new Point(230, 240), AutoSize = true, ForeColor = Color.Gray };

            btnCek = new Button() { Text = "Cek Jawaban", Location = new Point(230, 290), Size = new Size(100, 35), BackColor = Color.LightPink };
            btnReset = new Button() { Text = "Reset", Location = new Point(350, 290), Size = new Size(80, 35), BackColor = Color.LightGray };
            btnNext = new Button() { Text = "Soal Berikutnya", Location = new Point(290, 340), Size = new Size(130, 35), BackColor = Color.LightBlue, Enabled = false };

            btnCek.Click += BtnCek_Click;
            btnReset.Click += BtnReset_Click;
            btnNext.Click += BtnNext_Click;

            TampilkanSoal();

            this.Controls.Add(judul);
            this.Controls.Add(pictureBoxHewan);
            this.Controls.Add(lblPetunjuk1);
            this.Controls.Add(lblPetunjuk2);
            this.Controls.Add(lblJawab);
            this.Controls.Add(txtJawaban);
            this.Controls.Add(lblKategori);
            this.Controls.Add(cmbKategori);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnCek);
            this.Controls.Add(btnReset);
            this.Controls.Add(btnNext);
        }

        private void InisialisasiSoal()
        {
            daftarSoal = new List<SoalHewan>
            {
                new SoalHewan("Raja hutan yang gagah.", "Memiliki rambut surai lebat.", "singa", "Mamalia", @"D:\Downloads\singa.jpg"),
                new SoalHewan("Hewan berkantung, suka melompat.", "Hidup di Australia.", "kanguru", "Mamalia", @"D:\Downloads\kanguru.jpeg"),
                new SoalHewan("Leher sangat panjang.", "Bercorak totol-totol.", "jerapah", "Mamalia", @"D:\Downloads\jerapah.jpg"),
                new SoalHewan("Hewan air bertubuh besar.", "Menyemburkan air.", "paus", "Mamalia", @"D:\Downloads\paus.jpg")
            };
        }

        private void TampilkanSoal()
        {
            var soal = daftarSoal[indeksSoal];
            lblPetunjuk1.Text = $"Petunjuk 1: {soal.Petunjuk1}";
            lblPetunjuk2.Text = $"Petunjuk 2: {soal.Petunjuk2}";
            txtJawaban.Clear();
            cmbKategori.SelectedIndex = 0;
            lblStatus.Text = "STATUS: Menunggu Input...";
            lblStatus.ForeColor = Color.Gray;
            btnCek.Enabled = true;
            btnNext.Enabled = false;

            if (File.Exists(soal.ImagePath))
            {
                try
                {
                    pictureBoxHewan.Image = Image.FromFile(soal.ImagePath);
                }
                catch
                {
                    pictureBoxHewan.Image = null;
                    pictureBoxHewan.BackColor = Color.LightGray;
                }
            }
            else
            {
                pictureBoxHewan.Image = null;
                pictureBoxHewan.BackColor = Color.LightGray;
            }
        }

        private void BtnCek_Click(object sender, EventArgs e)
        {
            string jawaban = txtJawaban.Text.Trim().ToLower();
            string kategori = cmbKategori.SelectedItem.ToString();
            var soal = daftarSoal[indeksSoal];

            if (jawaban == soal.Jawaban && kategori == soal.Kategori)
            {
                skor += 10;
                lblStatus.Text = $"✅ BENAR! +10 poin (Skor: {skor})";
                lblStatus.ForeColor = Color.Green;
                btnCek.Enabled = false;
                btnNext.Enabled = true;
            }
            else if (jawaban == soal.Jawaban)
            {
                lblStatus.Text = $"⚠️ Kategori salah. Jawaban benar, tapi kategori keliru. (Skor: {skor})";
                lblStatus.ForeColor = Color.Orange;
                btnCek.Enabled = false;
                btnNext.Enabled = true;
            }
            else
            {
                lblStatus.Text = $"❌ SALAH! Jawaban: {soal.Jawaban} ({soal.Kategori}). Skor tetap {skor}";
                lblStatus.ForeColor = Color.Red;
                btnCek.Enabled = false;
                btnNext.Enabled = true;
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtJawaban.Clear();
            cmbKategori.SelectedIndex = 0;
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

    public class SoalHewan
    {
        public string Petunjuk1 { get; set; }
        public string Petunjuk2 { get; set; }
        public string Jawaban { get; set; }
        public string Kategori { get; set; }
        public string ImagePath { get; set; }

        public SoalHewan(string p1, string p2, string jawab, string kat, string imgPath)
        {
            Petunjuk1 = p1;
            Petunjuk2 = p2;
            Jawaban = jawab;
            Kategori = kat;
            ImagePath = imgPath;
        }
    }
}