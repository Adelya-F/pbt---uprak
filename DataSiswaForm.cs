using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class DataSiswaForm : Form
    {
        private Label lblJudul;

        private Label lblNisn;
        private TextBox txtNisn;

        private Label lblNama;
        private TextBox txtNama;

        private Label lblTempatLahir;
        private TextBox txtTempatLahir;

        private Label lblTanggalLahir;
        private DateTimePicker dtpTanggalLahir;

        private Label lblJenisKelamin;
        private RadioButton rbLaki;
        private RadioButton rbPerempuan;

        private Label lblAlamat;
        private TextBox txtAlamat;

        private Label lblNoTelp;
        private TextBox txtNoTelp;

        private Label lblEmail;
        private TextBox txtEmail;

        private Button btnSimpan;
        private Button btnHapus;
        private Button btnBatal;

        private Label lblStatus;

        public DataSiswaForm()
        {
            RakitTampilan();
        }

        private void RakitTampilan()
        {
            this.Text = "Aplikasi Input Data Siswa";
            this.Size = new Size(480, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            lblJudul = new Label();
            lblJudul.Text = "INPUT DATA SISWA";
            lblJudul.Font = new Font("Arial", 14, FontStyle.Bold);
            lblJudul.ForeColor = Color.DarkGreen;
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(140, 20);
            this.Controls.Add(lblJudul);

            lblNisn = new Label { Text = "NISN:", Location = new Point(30, 70), AutoSize = true };
            txtNisn = new TextBox { Location = new Point(160, 67), Size = new Size(250, 20) };
            this.Controls.Add(lblNisn);
            this.Controls.Add(txtNisn);

            lblNama = new Label { Text = "Nama Lengkap:", Location = new Point(30, 100), AutoSize = true };
            txtNama = new TextBox { Location = new Point(160, 97), Size = new Size(250, 20) };
            this.Controls.Add(lblNama);
            this.Controls.Add(txtNama);

            lblTempatLahir = new Label { Text = "Tempat Lahir:", Location = new Point(30, 130), AutoSize = true };
            txtTempatLahir = new TextBox { Location = new Point(160, 127), Size = new Size(250, 20) };
            this.Controls.Add(lblTempatLahir);
            this.Controls.Add(txtTempatLahir);

            lblTanggalLahir = new Label { Text = "Tanggal Lahir:", Location = new Point(30, 160), AutoSize = true };
            dtpTanggalLahir = new DateTimePicker { Location = new Point(160, 157), Size = new Size(250, 20), Format = DateTimePickerFormat.Short };
            this.Controls.Add(lblTanggalLahir);
            this.Controls.Add(dtpTanggalLahir);

            lblJenisKelamin = new Label { Text = "Jenis Kelamin:", Location = new Point(30, 190), AutoSize = true };
            rbLaki = new RadioButton { Text = "Laki-laki", Location = new Point(160, 188), AutoSize = true, Checked = true };
            rbPerempuan = new RadioButton { Text = "Perempuan", Location = new Point(250, 188), AutoSize = true };
            this.Controls.Add(lblJenisKelamin);
            this.Controls.Add(rbLaki);
            this.Controls.Add(rbPerempuan);

            lblAlamat = new Label { Text = "Alamat:", Location = new Point(30, 220), AutoSize = true };
            txtAlamat = new TextBox { Location = new Point(160, 217), Size = new Size(250, 20) };
            this.Controls.Add(lblAlamat);
            this.Controls.Add(txtAlamat);

            lblNoTelp = new Label { Text = "No. Telepon:", Location = new Point(30, 250), AutoSize = true };
            txtNoTelp = new TextBox { Location = new Point(110, 247), Size = new Size(120, 20) };

            lblEmail = new Label { Text = "Email:", Location = new Point(240, 250), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(290, 247), Size = new Size(120, 20) };

            this.Controls.Add(lblNoTelp);
            this.Controls.Add(txtNoTelp);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);

            btnSimpan = new Button { Text = "💾 Simpan", Location = new Point(60, 290), Size = new Size(90, 35), BackColor = Color.LightGray };
            btnHapus = new Button { Text = "🗑️ Hapus", Location = new Point(180, 290), Size = new Size(90, 35), BackColor = Color.LightGray };
            btnBatal = new Button { Text = "❌ Batal", Location = new Point(300, 290), Size = new Size(90, 35), BackColor = Color.LightGray };

            btnSimpan.Click += new EventHandler(BtnSimpan_Click);
            btnHapus.Click += new EventHandler(BtnHapus_Click);
            btnBatal.Click += new EventHandler(BtnBatal_Click);

            this.Controls.Add(btnSimpan);
            this.Controls.Add(btnHapus);
            this.Controls.Add(btnBatal);

            lblStatus = new Label();
            lblStatus.Text = "STATUS: Menunggu Input...";
            lblStatus.Font = new Font("Arial", 10, FontStyle.Regular);
            lblStatus.Location = new Point(30, 340);
            lblStatus.AutoSize = true;
            this.Controls.Add(lblStatus);
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNisn.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("NISN dan Nama Lengkap harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string jenisKelamin = rbLaki.Checked ? "Laki-laki" : "Perempuan";

            string rincianData = "DATA BERHASIL DISIMPAN!\n\n" +
                                 "--- Rincian Data Siswa ---\n" +
                                 "NISN\t\t: " + txtNisn.Text + "\n" +
                                 "Nama\t\t: " + txtNama.Text + "\n" +
                                 "TTL\t\t: " + txtTempatLahir.Text + ", " + dtpTanggalLahir.Value.ToString("dd/MM/yyyy") + "\n" +
                                 "Jenis Kelamin\t: " + jenisKelamin + "\n" +
                                 "Alamat\t\t: " + txtAlamat.Text + "\n" +
                                 "No. Telepon\t: " + txtNoTelp.Text + "\n" +
                                 "Email\t\t: " + txtEmail.Text;

            MessageBox.Show(rincianData, "Rekap Data Siswa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblStatus.Text = "STATUS: Data berhasil disimpan!";
            lblStatus.ForeColor = Color.Green;
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            txtNisn.Clear();
            txtNama.Clear();
            txtTempatLahir.Clear();
            dtpTanggalLahir.Value = DateTime.Now;
            rbLaki.Checked = true;
            txtAlamat.Clear();
            txtNoTelp.Clear();
            txtEmail.Clear();

            lblStatus.Text = "STATUS: Menunggu Input...";
            lblStatus.ForeColor = Color.Black;
        }

        private void BtnBatal_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Yakin ingin membatalkan dan keluar?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}