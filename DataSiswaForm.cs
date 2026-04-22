using System;
using System.Collections.Generic;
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
        private DataGridView dgvSiswa;
        private List<Siswa> daftarSiswa = new List<Siswa>();

        public DataSiswaForm()
        {
            this.Text = "Aplikasi Penginputan Data Siswa";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(700, 500);

            Label judul = new Label()
            {
                Text = "INPUT DATA SISWA",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(12, 9),
                AutoSize = true
            };

            // Baris 1: NISN
            Label lblNISN = new Label() { Text = "NISN:", Location = new Point(12, 50), AutoSize = true };
            txtNISN = new TextBox() { Location = new Point(120, 47), Width = 150 };

            // Baris 2: Nama
            Label lblNama = new Label() { Text = "Nama Lengkap:", Location = new Point(12, 90), AutoSize = true };
            txtNama = new TextBox() { Location = new Point(120, 87), Width = 250 };

            // Baris 3: Tempat Lahir
            Label lblTempat = new Label() { Text = "Tempat Lahir:", Location = new Point(12, 130), AutoSize = true };
            txtTempatLahir = new TextBox() { Location = new Point(120, 127), Width = 150 };

            // Baris 4: Tanggal Lahir
            Label lblTanggal = new Label() { Text = "Tanggal Lahir:", Location = new Point(12, 170), AutoSize = true };
            dtpTanggalLahir = new DateTimePicker() { Location = new Point(120, 167), Width = 130, Format = DateTimePickerFormat.Short };

            // Baris 5: Jenis Kelamin
            Label lblJK = new Label() { Text = "Jenis Kelamin:", Location = new Point(12, 210), AutoSize = true };
            rbLaki = new RadioButton() { Text = "Laki-laki", Location = new Point(120, 208), AutoSize = true, Checked = true };
            rbPerempuan = new RadioButton() { Text = "Perempuan", Location = new Point(210, 208), AutoSize = true };

            // Baris 6: Alamat (multiline, lebih lebar)
            Label lblAlamat = new Label() { Text = "Alamat:", Location = new Point(12, 250), AutoSize = true };
            txtAlamat = new TextBox() { Location = new Point(120, 247), Width = 400, Height = 60, Multiline = true };

            // Baris 7: No. Telepon
            Label lblTelp = new Label() { Text = "No. Telepon:", Location = new Point(12, 330), AutoSize = true };
            txtTelepon = new TextBox() { Location = new Point(120, 327), Width = 130 };

            // Baris 8: Email
            Label lblEmail = new Label() { Text = "Email:", Location = new Point(12, 370), AutoSize = true };
            txtEmail = new TextBox() { Location = new Point(120, 367), Width = 200 };

            // Status
            lblStatus = new Label()
            {
                Text = "STATUS: Menunggu Input...",
                Location = new Point(12, 420),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            // Tombol
            btnSimpan = new Button() { Text = "Simpan", Location = new Point(12, 460), Size = new Size(80, 35), BackColor = Color.LightGreen };
            btnHapus = new Button() { Text = "Hapus", Location = new Point(100, 460), Size = new Size(80, 35), BackColor = Color.LightCoral };
            btnBatal = new Button() { Text = "Batal", Location = new Point(188, 460), Size = new Size(80, 35), BackColor = Color.LightGray };

            // DataGridView di bawah tombol, lebar mengikuti form
            dgvSiswa = new DataGridView()
            {
                Location = new Point(12, 510),
                Size = new Size(this.ClientSize.Width - 24, 150),
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // Event handler
            btnSimpan.Click += BtnSimpan_Click;
            btnHapus.Click += BtnHapus_Click;
            btnBatal.Click += BtnBatal_Click;
            this.Resize += (s, e) => { dgvSiswa.Width = this.ClientSize.Width - 24; dgvSiswa.Height = this.ClientSize.Height - 540; };

            // Tambahkan kontrol
            this.Controls.Add(judul);
            this.Controls.Add(lblNISN); this.Controls.Add(txtNISN);
            this.Controls.Add(lblNama); this.Controls.Add(txtNama);
            this.Controls.Add(lblTempat); this.Controls.Add(txtTempatLahir);
            this.Controls.Add(lblTanggal); this.Controls.Add(dtpTanggalLahir);
            this.Controls.Add(lblJK); this.Controls.Add(rbLaki); this.Controls.Add(rbPerempuan);
            this.Controls.Add(lblAlamat); this.Controls.Add(txtAlamat);
            this.Controls.Add(lblTelp); this.Controls.Add(txtTelepon);
            this.Controls.Add(lblEmail); this.Controls.Add(txtEmail);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnSimpan);
            this.Controls.Add(btnHapus);
            this.Controls.Add(btnBatal);
            this.Controls.Add(dgvSiswa);

            RefreshDataGridView();
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNISN.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("NISN dan Nama Lengkap wajib diisi!", "Validasi");
                return;
            }
            string jk = rbLaki.Checked ? "Laki-laki" : "Perempuan";
            Siswa baru = new Siswa()
            {
                NISN = txtNISN.Text,
                Nama = txtNama.Text,
                TempatLahir = txtTempatLahir.Text,
                TanggalLahir = dtpTanggalLahir.Value,
                JenisKelamin = jk,
                Alamat = txtAlamat.Text,
                Telepon = txtTelepon.Text,
                Email = txtEmail.Text
            };
            daftarSiswa.Add(baru);
            RefreshDataGridView();
            lblStatus.Text = $"Data siswa {txtNama.Text} berhasil disimpan.";
            lblStatus.ForeColor = Color.Green;
            BtnBatal_Click(null, null);
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvSiswa.SelectedRows.Count > 0)
            {
                int index = dgvSiswa.SelectedRows[0].Index;
                daftarSiswa.RemoveAt(index);
                RefreshDataGridView();
                lblStatus.Text = "Data terpilih telah dihapus.";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                MessageBox.Show("Pilih baris data yang akan dihapus!", "Informasi");
            }
        }

        private void BtnBatal_Click(object sender, EventArgs e)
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

        private void RefreshDataGridView()
        {
            dgvSiswa.DataSource = null;
            dgvSiswa.DataSource = daftarSiswa;
        }
    }

    public class Siswa
    {
        public string NISN { get; set; }
        public string Nama { get; set; }
        public string TempatLahir { get; set; }
        public DateTime TanggalLahir { get; set; }
        public string JenisKelamin { get; set; }
        public string Alamat { get; set; }
        public string Telepon { get; set; }
        public string Email { get; set; }
    }
}