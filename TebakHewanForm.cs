using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace AppUprak
{
    public class TebakHewanForm : Form
    {
        private Label lblJudul;

        private PictureBox pbHewan;

        private Label lblCiri1;
        private TextBox txtCiri1;

        private Label lblCiri2;
        private TextBox txtCiri2;

        private Label lblJawaban;
        private TextBox txtJawaban;

        private Label lblKategori;
        private ComboBox cmbKategori;

        private Button btnBantuan;
        private Button btnHapus;
        private Button btnCek;

        private Label lblStatus;

        private string[] dataNama = { "Singa", "Elang", "Hiu", "Katak" };
        private string[] dataCiri1 = { "Raja hutan yang gagah.", "Burung pemangsa penglihatan tajam.", "Predator ganas di lautan.", "Hewan amfibi pelompat handal." };
        private string[] dataCiri2 = { "Memiliki rambut surai lebat.", "Mempunyai sayap lebar & cakar kuat.", "Memiliki sirip tajam di punggung.", "Mengeluarkan suara nyaring saat hujan." };
        private string[] dataKategori = { "Mamalia", "Burung", "Ikan", "Amfibi" };

        private string[] dataGambar = {
            @"D:\Downloads\singa.jpg",
            @"D:\Downloads\elang.png",
            @"D:\Downloads\hiu.png",
            @"D:\Downloads\katak.png"
        };

        private int indexSoalSaatIni = -1;
        private Random acak = new Random();

        public TebakHewanForm()
        {
            RakitTampilan();
        }

        private void RakitTampilan()
        {
            this.Text = "Tebak Hewan v1.0";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            lblJudul = new Label();
            lblJudul.Text = "TEBAK-TEBAKAN NAMA HEWAN";
            lblJudul.Font = new Font("Arial", 14, FontStyle.Bold);
            lblJudul.ForeColor = Color.DarkGreen;
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(80, 20);
            this.Controls.Add(lblJudul);

            pbHewan = new PictureBox();
            pbHewan.Location = new Point(175, 60);
            pbHewan.Size = new Size(130, 90);
            pbHewan.SizeMode = PictureBoxSizeMode.StretchImage;
            pbHewan.BorderStyle = BorderStyle.FixedSingle;
            pbHewan.BackColor = Color.DarkGray;
            this.Controls.Add(pbHewan);

            lblCiri1 = new Label { Text = "Petunjuk 1 (Ciri):", Location = new Point(30, 170), AutoSize = true };
            txtCiri1 = new TextBox { Location = new Point(160, 167), Size = new Size(250, 20), ReadOnly = true, BackColor = Color.LightYellow };
            this.Controls.Add(lblCiri1);
            this.Controls.Add(txtCiri1);

            lblCiri2 = new Label { Text = "Petunjuk 2 (Ciri):", Location = new Point(30, 200), AutoSize = true };
            txtCiri2 = new TextBox { Location = new Point(160, 197), Size = new Size(250, 20), ReadOnly = true, BackColor = Color.LightYellow };
            this.Controls.Add(lblCiri2);
            this.Controls.Add(txtCiri2);

            lblJawaban = new Label { Text = "Jawaban Anda:", Location = new Point(30, 230), AutoSize = true };
            txtJawaban = new TextBox { Location = new Point(160, 227), Size = new Size(250, 20) };
            this.Controls.Add(lblJawaban);
            this.Controls.Add(txtJawaban);

            lblKategori = new Label { Text = "Kategori:", Location = new Point(30, 260), AutoSize = true };
            cmbKategori = new ComboBox();
            cmbKategori.Location = new Point(160, 257);
            cmbKategori.Size = new Size(250, 20);
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Items.AddRange(new string[] { "-- Pilih Kategori --", "Mamalia", "Burung", "Ikan", "Amfibi", "Reptil" });
            cmbKategori.SelectedIndex = 0;
            this.Controls.Add(lblKategori);
            this.Controls.Add(cmbKategori);

            btnBantuan = new Button { Text = "🛟 Bantuan", Location = new Point(70, 310), Size = new Size(100, 35), BackColor = Color.LightGray };
            btnHapus = new Button { Text = "🗑️ Hapus", Location = new Point(190, 310), Size = new Size(100, 35), BackColor = Color.LightGray };
            btnCek = new Button { Text = "✔️ Cek", Location = new Point(310, 310), Size = new Size(100, 35), BackColor = Color.LightGray };

            btnBantuan.Click += new EventHandler(BtnBantuan_Click);
            btnHapus.Click += new EventHandler(BtnHapus_Click);
            btnCek.Click += new EventHandler(BtnCek_Click);

            this.Controls.Add(btnBantuan);
            this.Controls.Add(btnHapus);
            this.Controls.Add(btnCek);

            lblStatus = new Label();
            lblStatus.Text = "STATUS: Klik 'Bantuan' untuk memunculkan gambar!";
            lblStatus.Font = new Font("Arial", 10, FontStyle.Regular);
            lblStatus.Location = new Point(30, 370);
            lblStatus.AutoSize = true;
            this.Controls.Add(lblStatus);
        }

        private void BtnBantuan_Click(object sender, EventArgs e)
        {
            indexSoalSaatIni = acak.Next(0, dataNama.Length);

            txtCiri1.Text = dataCiri1[indexSoalSaatIni];
            txtCiri2.Text = dataCiri2[indexSoalSaatIni];

            txtJawaban.Clear();
            cmbKategori.SelectedIndex = 0;

            if (File.Exists(dataGambar[indexSoalSaatIni]))
            {
                try
                {
                    pbHewan.Image = Image.FromFile(dataGambar[indexSoalSaatIni]);
                }
                catch
                {
                    pbHewan.Image = null;
                    pbHewan.BackColor = Color.DarkGray;
                }
            }
            else
            {
                pbHewan.Image = null;
                pbHewan.BackColor = Color.DarkGray;
            }

            lblStatus.Text = "STATUS: Silakan tebak nama hewan di atas!";
            lblStatus.ForeColor = Color.Blue;
        }

        private void BtnCek_Click(object sender, EventArgs e)
        {
            if (indexSoalSaatIni == -1)
            {
                MessageBox.Show("Klik tombol 'Bantuan' dulu buat memunculkan ciri-cirinya!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtJawaban.Text) || cmbKategori.SelectedIndex == 0)
            {
                MessageBox.Show("Isi jawaban dan pilih kategorinya dulu ya!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string jawabanUser = txtJawaban.Text.Trim().ToLower();
            string jawabanAsli = dataNama[indexSoalSaatIni].ToLower();

            string kategoriUser = cmbKategori.SelectedItem.ToString();
            string kategoriAsli = dataKategori[indexSoalSaatIni];

            if (jawabanUser == jawabanAsli && kategoriUser == kategoriAsli)
            {
                lblStatus.Text = "STATUS: BENAR SEKALI! Itu adalah " + dataNama[indexSoalSaatIni].ToUpper();
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show("Wow, tebakanmu jenius!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.Text = "STATUS: Yaaah salah, periksa lagi tebakan & kategorinya!";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            indexSoalSaatIni = -1;
            pbHewan.Image = null;
            pbHewan.BackColor = Color.DarkGray;
            txtCiri1.Clear();
            txtCiri2.Clear();
            txtJawaban.Clear();
            cmbKategori.SelectedIndex = 0;

            lblStatus.Text = "STATUS: Klik 'Bantuan' untuk memunculkan gambar!";
            lblStatus.ForeColor = Color.Black;
        }
    }
}