using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class DataSiswaForm : Form
    {
        private TextBox txtNISN, txtNama, txtTempatLahir, txtAlamat, txtTelepon, txtEmail;
        private DateTimePicker dtpTanggalLahir;
        private RadioButton rbLaki, rbPerempuan;
        private Label lblStatus;
        private Button btnSimpan, btnHapus, btnBatal;

        public DataSiswaForm()
        {
            this.Text = "Aplikasi Penginputan Data Siswa";
            this.Size = new Size(550, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label judul = new Label() { Text = "INPUT DATA SISWA", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(180, 15), AutoSize = true };

            Label lblNISN = new Label() { Text = "NISN:", Location = new Point(30, 60), AutoSize = true };
            txtNISN = new TextBox() { Location = new Point(150, 57), Width = 250 };

            Label lblNama = new Label() { Text = "Nama Lengkap:", Location = new Point(30, 100), AutoSize = true };
            txtNama = new TextBox() { Location = new Point(150, 97), Width = 300 };

            Label lblTempat = new Label() { Text = "Tempat Lahir:", Location = new Point(30, 140), AutoSize = true };
            txtTempatLahir = new TextBox() { Location = new Point(150, 137), Width = 200 };

            Label lblTanggal = new Label() { Text = "Tanggal Lahir:", Location = new Point(30, 180), AutoSize = true };
            dtpTanggalLahir = new DateTimePicker() { Location = new Point(150, 177), Width = 150, Format = DateTimePickerFormat.Short };

            Label lblJK = new Label() { Text = "Jenis Kelamin:", Location = new Point(30, 220), AutoSize = true };
            rbLaki = new RadioButton() { Text = "Laki-laki", Location = new Point(150, 218), AutoSize = true, Checked = true };
            rbPerempuan = new RadioButton() { Text = "Perempuan", Location = new Point(250, 218), AutoSize = true };

            Label lblAlamat = new Label() { Text = "Alamat:", Location = new Point(30, 260), AutoSize = true };
            txtAlamat = new TextBox() { Location = new Point(150, 257), Width = 350, Height = 60, Multiline = true };

            Label lblTelp = new Label() { Text = "No. Telepon:", Location = new Point(30, 340), AutoSize = true };
            txtTelepon = new TextBox() { Location = new Point(150, 337), Width = 150 };

            Label lblEmail = new Label() { Text = "Email:", Location = new Point(30, 380), AutoSize = true };
            txtEmail = new TextBox() { Location = new Point(150, 377), Width = 250 };

            Label lblStatusText = new Label() { Text = "STATUS:", Location = new Point(30, 430), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            lblStatus = new Label() { Text = "Menunggu Input...", Location = new Point(100, 430), AutoSize = true, ForeColor = Color.Gray };

            btnSimpan = new Button() { Text = "Simpan", Location = new Point(80, 480), Size = new Size(90, 35), BackColor = Color.LightGreen };
            btnHapus = new Button() { Text = "Hapus", Location = new Point(190, 480), Size = new Size(90, 35), BackColor = Color.LightCoral };
            btnBatal = new Button() { Text = "Batal", Location = new Point(300, 480), Size = new Size(90, 35), BackColor = Color.LightGray };

            btnSimpan.Click += BtnSimpan_Click;
            btnHapus.Click += BtnHapus_Click;
            btnBatal.Click += BtnBatal_Click;

            this.Controls.Add(judul);
            this.Controls.Add(lblNISN); this.Controls.Add(txtNISN);
            this.Controls.Add(lblNama); this.Controls.Add(txtNama);
            this.Controls.Add(lblTempat); this.Controls.Add(txtTempatLahir);
            this.Controls.Add(lblTanggal); this.Controls.Add(dtpTanggalLahir);
            this.Controls.Add(lblJK); this.Controls.Add(rbLaki); this.Controls.Add(rbPerempuan);
            this.Controls.Add(lblAlamat); this.Controls.Add(txtAlamat);
            this.Controls.Add(lblTelp); this.Controls.Add(txtTelepon);
            this.Controls.Add(lblEmail); this.Controls.Add(txtEmail);
            this.Controls.Add(lblStatusText); this.Controls.Add(lblStatus);
            this.Controls.Add(btnSimpan);
            this.Controls.Add(btnHapus);
            this.Controls.Add(btnBatal);
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNISN.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("NISN dan Nama Lengkap wajib diisi!", "Validasi");
                return;
            }
            string jk = rbLaki.Checked ? "Laki-laki" : "Perempuan";
            lblStatus.Text = $"Data tersimpan: {txtNama.Text} ({jk}) - {dtpTanggalLahir.Value:dd/MM/yyyy}";
            lblStatus.ForeColor = Color.Green;
            MessageBox.Show("Data siswa berhasil disimpan!", "Sukses");
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            txtNISN.Clear();
            txtNama.Clear();
            txtTempatLahir.Clear();
            txtAlamat.Clear();
            txtTelepon.Clear();
            txtEmail.Clear();
            dtpTanggalLahir.Value = DateTime.Now;
            rbLaki.Checked = true;
            lblStatus.Text = "Menunggu Input...";
            lblStatus.ForeColor = Color.Gray;
        }

        private void BtnBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}