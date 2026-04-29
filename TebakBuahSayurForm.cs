using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class TebakBuahSayurForm : Form
    {
        private Label lblJudul;

        private Label lblPetunjuk1;
        private TextBox txtWarna;

        private Label lblPetunjuk2;
        private TextBox txtBentuk;

        private Label lblJawaban;
        private TextBox txtJawaban;

        private Label lblJenis;
        private RadioButton rbBuah;
        private RadioButton rbSayur;

        private Button btnPetunjuk;
        private Button btnHapus;
        private Button btnCek;

        private Label lblStatus;

        private string[] dataNama = { "Apel", "Pisang", "Wortel", "Terong" };
        private string[] dataWarna = { "Merah", "Kuning", "Oranye", "Ungu" };
        private string[] dataBentuk = { "Bulat", "Panjang", "Panjang", "Lonjong" };
        private string[] dataJenis = { "Buah", "Buah", "Sayur", "Sayur" };

        private int indexSoalSaatIni = -1;
        private Random acak = new Random();

        public TebakBuahSayurForm()
        {
            RakitTampilan();
        }

        private void RakitTampilan()
        {
            this.Text = "Tebak Buah dan Sayur v1.0";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            lblJudul = new Label();
            lblJudul.Text = "TEBAK-TEBAKAN BUAH & SAYUR";
            lblJudul.Font = new Font("Arial", 14, FontStyle.Bold);
            lblJudul.ForeColor = Color.DarkGreen;
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(50, 20);
            this.Controls.Add(lblJudul);

            lblPetunjuk1 = new Label { Text = "Petunjuk 1 (Warna):", Location = new Point(30, 70), AutoSize = true };
            txtWarna = new TextBox { Location = new Point(160, 67), Size = new Size(200, 20), ReadOnly = true, BackColor = Color.LightYellow };
            this.Controls.Add(lblPetunjuk1);
            this.Controls.Add(txtWarna);

            lblPetunjuk2 = new Label { Text = "Petunjuk 2 (Bentuk):", Location = new Point(30, 100), AutoSize = true };
            txtBentuk = new TextBox { Location = new Point(160, 97), Size = new Size(200, 20), ReadOnly = true, BackColor = Color.LightYellow };
            this.Controls.Add(lblPetunjuk2);
            this.Controls.Add(txtBentuk);

            lblJawaban = new Label { Text = "Jawaban Anda:", Location = new Point(30, 130), AutoSize = true };
            txtJawaban = new TextBox { Location = new Point(160, 127), Size = new Size(200, 20) };
            this.Controls.Add(lblJawaban);
            this.Controls.Add(txtJawaban);

            lblJenis = new Label { Text = "Jenis Tanaman:", Location = new Point(30, 160), AutoSize = true };
            rbBuah = new RadioButton { Text = "Buah", Location = new Point(160, 158), AutoSize = true, Checked = true };
            rbSayur = new RadioButton { Text = "Sayur", Location = new Point(230, 158), AutoSize = true };
            this.Controls.Add(lblJenis);
            this.Controls.Add(rbBuah);
            this.Controls.Add(rbSayur);

            btnPetunjuk = new Button { Text = "🔍 Petunjuk", Location = new Point(40, 210), Size = new Size(100, 35), BackColor = Color.LightGray };
            btnHapus = new Button { Text = "🗑️ Hapus", Location = new Point(160, 210), Size = new Size(100, 35), BackColor = Color.LightGray };
            btnCek = new Button { Text = "✔️ Cek", Location = new Point(280, 210), Size = new Size(100, 35), BackColor = Color.LightGray };

            btnPetunjuk.Click += new EventHandler(BtnPetunjuk_Click);
            btnHapus.Click += new EventHandler(BtnHapus_Click);
            btnCek.Click += new EventHandler(BtnCek_Click);

            this.Controls.Add(btnPetunjuk);
            this.Controls.Add(btnHapus);
            this.Controls.Add(btnCek);

            lblStatus = new Label();
            lblStatus.Text = "STATUS: Klik 'Petunjuk' untuk mulai!";
            lblStatus.Font = new Font("Arial", 10, FontStyle.Regular);
            lblStatus.Location = new Point(30, 270);
            lblStatus.AutoSize = true;
            this.Controls.Add(lblStatus);
        }

        private void BtnPetunjuk_Click(object sender, EventArgs e)
        {
            indexSoalSaatIni = acak.Next(0, dataNama.Length);

            txtWarna.Text = dataWarna[indexSoalSaatIni];
            txtBentuk.Text = dataBentuk[indexSoalSaatIni];

            txtJawaban.Clear();
            rbBuah.Checked = true;

            lblStatus.Text = "STATUS: Silakan ketik tebakanmu!";
            lblStatus.ForeColor = Color.Blue;
        }

        private void BtnCek_Click(object sender, EventArgs e)
        {
            if (indexSoalSaatIni == -1)
            {
                MessageBox.Show("Klik tombol 'Petunjuk' dulu untuk mendapatkan soal!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtJawaban.Text))
            {
                MessageBox.Show("Isi jawabanmu dulu dong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string jawabanUser = txtJawaban.Text.Trim().ToLower();
            string jawabanAsli = dataNama[indexSoalSaatIni].ToLower();

            string jenisUser = rbBuah.Checked ? "Buah" : "Sayur";
            string jenisAsli = dataJenis[indexSoalSaatIni];

            if (jawabanUser == jawabanAsli && jenisUser == jenisAsli)
            {
                lblStatus.Text = "STATUS: BENAR! Itu adalah " + dataNama[indexSoalSaatIni].ToUpper();
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show("Tebakanmu tepat sekali!", "Hebat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.Text = "STATUS: TEEEET! Jawaban salah, coba lagi!";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            indexSoalSaatIni = -1;
            txtWarna.Clear();
            txtBentuk.Clear();
            txtJawaban.Clear();
            rbBuah.Checked = true;

            lblStatus.Text = "STATUS: Klik 'Petunjuk' untuk mulai!";
            lblStatus.ForeColor = Color.Black;
        }
    }
}