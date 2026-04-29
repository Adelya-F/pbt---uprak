using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class KalkulatorForm : Form
    {
        private Label lblJudul;
        private Label lblAngka1;
        private TextBox txtAngka1;
        private Label lblAngka2;
        private TextBox txtAngka2;
        private Button btnTambah;
        private Button btnKurang;
        private Button btnKali;
        private Button btnBagi;
        private Label lblHasil;

        public KalkulatorForm()
        {
            RakitTampilan();
        }

        private void RakitTampilan()
        {
            this.Text = "Kalkulator Simpel v1.0";
            this.Size = new Size(380, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            lblJudul = new Label();
            lblJudul.Text = "ARITMATIKA DASAR";
            lblJudul.Font = new Font("Arial", 14, FontStyle.Bold);
            lblJudul.ForeColor = Color.DarkGreen;
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(80, 20);
            this.Controls.Add(lblJudul);

            lblAngka1 = new Label();
            lblAngka1.Text = "Angka 1:";
            lblAngka1.Location = new Point(50, 70);
            lblAngka1.AutoSize = true;
            this.Controls.Add(lblAngka1);

            txtAngka1 = new TextBox();
            txtAngka1.Location = new Point(130, 67);
            txtAngka1.Size = new Size(150, 20);
            this.Controls.Add(txtAngka1);

            lblAngka2 = new Label();
            lblAngka2.Text = "Angka 2:";
            lblAngka2.Location = new Point(50, 105);
            lblAngka2.AutoSize = true;
            this.Controls.Add(lblAngka2);

            txtAngka2 = new TextBox();
            txtAngka2.Location = new Point(130, 102);
            txtAngka2.Size = new Size(150, 20);
            this.Controls.Add(txtAngka2);

            btnTambah = new Button { Text = "+", Location = new Point(60, 150), Size = new Size(45, 45), Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.LightGray };
            btnKurang = new Button { Text = "-", Location = new Point(120, 150), Size = new Size(45, 45), Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.LightGray };
            btnKali = new Button { Text = "x", Location = new Point(180, 150), Size = new Size(45, 45), Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.LightGray };
            btnBagi = new Button { Text = "/", Location = new Point(240, 150), Size = new Size(45, 45), Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.LightGray };

            btnTambah.Click += new EventHandler(BtnTambah_Click);
            btnKurang.Click += new EventHandler(BtnKurang_Click);
            btnKali.Click += new EventHandler(BtnKali_Click);
            btnBagi.Click += new EventHandler(BtnBagi_Click);

            this.Controls.Add(btnTambah);
            this.Controls.Add(btnKurang);
            this.Controls.Add(btnKali);
            this.Controls.Add(btnBagi);

            lblHasil = new Label();
            lblHasil.Text = "HASIL: 0.00";
            lblHasil.Font = new Font("Arial", 16, FontStyle.Bold);
            lblHasil.ForeColor = Color.DarkBlue;
            lblHasil.AutoSize = true;
            lblHasil.Location = new Point(100, 220);
            this.Controls.Add(lblHasil);
        }

        private bool AmbilAngka(out double angka1, out double angka2)
        {
            angka1 = 0;
            angka2 = 0;

            bool isAngka1Valid = double.TryParse(txtAngka1.Text, out angka1);
            bool isAngka2Valid = double.TryParse(txtAngka2.Text, out angka2);

            if (isAngka1Valid && isAngka2Valid)
            {
                return true;
            }
            else
            {
                MessageBox.Show("Aduh, masukin angka yang bener dong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            if (AmbilAngka(out double a, out double b)) lblHasil.Text = "HASIL: " + (a + b).ToString("0.00");
        }

        private void BtnKurang_Click(object sender, EventArgs e)
        {
            if (AmbilAngka(out double a, out double b)) lblHasil.Text = "HASIL: " + (a - b).ToString("0.00");
        }

        private void BtnKali_Click(object sender, EventArgs e)
        {
            if (AmbilAngka(out double a, out double b)) lblHasil.Text = "HASIL: " + (a * b).ToString("0.00");
        }

        private void BtnBagi_Click(object sender, EventArgs e)
        {
            if (AmbilAngka(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show("Angka kedua nggak boleh 0 kalau mau dibagi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                lblHasil.Text = "HASIL: " + (a / b).ToString("0.00");
            }
        }
    }
}