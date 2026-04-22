using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppUprak
{
    public class KalkulatorForm : Form
    {
        private TextBox txtAngka1, txtAngka2;
        private Label lblHasil;
        private Button btnTambah, btnKurang, btnKali, btnBagi;

        public KalkulatorForm()
        {
            this.Text = "Aplikasi Kalkulator - Aritmatika Dasar";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblJudul = new Label() { Text = "ARITMATIKA DASAR", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(120, 15), AutoSize = true };

            Label lblAngka1 = new Label() { Text = "Angka 1:", Location = new Point(30, 60), AutoSize = true };
            txtAngka1 = new TextBox() { Location = new Point(120, 57), Width = 150, Text = "15.0" };

            Label lblAngka2 = new Label() { Text = "Angka 2:", Location = new Point(30, 100), AutoSize = true };
            txtAngka2 = new TextBox() { Location = new Point(120, 97), Width = 150, Text = "5.0" };

            btnTambah = new Button() { Text = "+", Location = new Point(30, 150), Size = new Size(60, 40), BackColor = Color.LightGray };
            btnKurang = new Button() { Text = "-", Location = new Point(100, 150), Size = new Size(60, 40), BackColor = Color.LightGray };
            btnKali = new Button() { Text = "×", Location = new Point(170, 150), Size = new Size(60, 40), BackColor = Color.LightGray };
            btnBagi = new Button() { Text = "÷", Location = new Point(240, 150), Size = new Size(60, 40), BackColor = Color.LightGray };

            Label lblHasilText = new Label() { Text = "HASIL:", Location = new Point(30, 210), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true };
            lblHasil = new Label() { Text = "20.00", Location = new Point(100, 210), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, ForeColor = Color.Blue };

            btnTambah.Click += (s, e) => Hitung('+');
            btnKurang.Click += (s, e) => Hitung('-');
            btnKali.Click += (s, e) => Hitung('*');
            btnBagi.Click += (s, e) => Hitung('/');

            this.Controls.Add(lblJudul);
            this.Controls.Add(lblAngka1);
            this.Controls.Add(txtAngka1);
            this.Controls.Add(lblAngka2);
            this.Controls.Add(txtAngka2);
            this.Controls.Add(btnTambah);
            this.Controls.Add(btnKurang);
            this.Controls.Add(btnKali);
            this.Controls.Add(btnBagi);
            this.Controls.Add(lblHasilText);
            this.Controls.Add(lblHasil);
        }

        private void Hitung(char op)
        {
            if (!double.TryParse(txtAngka1.Text, out double a) || !double.TryParse(txtAngka2.Text, out double b))
            {
                MessageBox.Show("Masukkan angka yang valid!", "Error");
                return;
            }
            double hasil = 0;
            switch (op)
            {
                case '+': hasil = a + b; break;
                case '-': hasil = a - b; break;
                case '*': hasil = a * b; break;
                case '/':
                    if (b == 0) { MessageBox.Show("Tidak bisa membagi dengan nol!", "Error"); return; }
                    hasil = a / b; break;
            }
            lblHasil.Text = hasil.ToString("F2");
        }
    }
}