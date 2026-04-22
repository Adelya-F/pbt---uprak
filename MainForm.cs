using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class MainForm : Form
    {
        public MainForm()
        {
            this.Text = "Aplikasi Persiapan Ulangan Praktik";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            Label judul = new Label()
            {
                Text = "Pilih Aplikasi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(150, 20),
                AutoSize = true
            };

            Button btnKalkulator = new Button() { Text = "1. Aplikasi Kalkulator", Location = new Point(100, 70), Size = new Size(220, 40), BackColor = Color.LightBlue };
            Button btnDataSiswa = new Button() { Text = "2. Input Data Siswa", Location = new Point(100, 120), Size = new Size(220, 40), BackColor = Color.LightGreen };
            Button btnBuahSayur = new Button() { Text = "3. Tebak Buah & Sayur", Location = new Point(100, 170), Size = new Size(220, 40), BackColor = Color.LightYellow };
            Button btnHewan = new Button() { Text = "4. Tebak Nama Hewan", Location = new Point(100, 220), Size = new Size(220, 40), BackColor = Color.LightPink };

            btnKalkulator.Click += (s, e) => new KalkulatorForm().ShowDialog();
            btnDataSiswa.Click += (s, e) => new DataSiswaForm().ShowDialog();
            btnBuahSayur.Click += (s, e) => new TebakBuahSayurForm().ShowDialog();
            btnHewan.Click += (s, e) => new TebakHewanForm().ShowDialog();

            this.Controls.Add(judul);
            this.Controls.Add(btnKalkulator);
            this.Controls.Add(btnDataSiswa);
            this.Controls.Add(btnBuahSayur);
            this.Controls.Add(btnHewan);
        }
    }
}