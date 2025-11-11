using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5dod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double f(double x, ref int k1)
        {
            switch (k1)
            {
                case 0: return x * x - 4;                     // x² - 4 = 0
                case 1: return 3 * x - 4 * Math.Log(x) - 5;   // 3x - 4ln(x) - 5 = 0
                case 2: return Math.Cos(x) - x;               // cos(x) - x = 0
            }
            return 0;
        }

        double fp(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        double f2p(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

        // ---------- МЕТОД ДІЛЕННЯ НАВПІЛ ----------
        void MDP(double a, double b, double Eps, ref int k1, ref int L)
        {
            double c = 0, Fc;
            while (b - a > Eps)
            {
                c = 0.5 * (b - a) + a;
                L++;
                Fc = f(c, ref k1);

                if (Math.Abs(Fc) < Eps) break;

                if (f(a, ref k1) * Fc > 0) a = c;
                else b = c;
            }
            textBox5.Text = c.ToString();
            textBox6.Text = L.ToString();
            label10.Text = "К-ть поділів =";
        }

        // ---------- МЕТОД НЬЮТОНА ----------
        void MN(double a, double b, double Eps, ref int k1, int Kmax, ref int L)
        {
            double x, Dx, D = Eps / 100.0;
            x = b;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                x = a;

            for (int i = 1; i <= Kmax; i++)
            {
                double denom = fp(x, D, ref k1);
                if (Math.Abs(denom) < 1e-12)
                {
                    MessageBox.Show("Похідна близька до нуля. Збіжність не гарантується.");
                    return;
                }

                Dx = f(x, ref k1) / denom;
                x -= Dx;

                if (Math.Abs(Dx) < Eps)
                {
                    L = i;
                    textBox5.Text = x.ToString();
                    textBox6.Text = L.ToString();
                    label10.Text = "К-ть ітерац.=";
                    return;
                }
            }

            MessageBox.Show("За задану кількість ітерацій корінь не знайдено.");
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBisection.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
        }

        private void rbNewton_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNewton.Checked)
            {
                label7.Visible = true;
                textBox4.Visible = true;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int m = -1; // метод
            int k = -1; // рівняння

            // Вибір методу
            if (rbBisection.Checked) m = 0;
            else if (rbNewton.Checked) m = 1;
            else
            {
                MessageBox.Show("Оберіть метод!");
                return;
            }

            // Вибір рівняння
            if (rbEq1.Checked) k = 0;
            else if (rbEq2.Checked) k = 1;
            else if (rbEq3.Checked) k = 2;
            else
            {
                MessageBox.Show("Оберіть рівняння!");
                return;
            }

            // Зчитування a, b, Eps
            if (!double.TryParse(textBox1.Text, out double a))
            {
                MessageBox.Show("Введіть значення a!");
                return;
            }

            if (!double.TryParse(textBox2.Text, out double b))
            {
                MessageBox.Show("Введіть значення b!");
                return;
            }

            if (!double.TryParse(textBox3.Text, out double Eps))
            {
                MessageBox.Show("Введіть значення Eps!");
                return;
            }

            if (a > b)
            {
                double tmp = a;
                a = b;
                b = tmp;
                textBox1.Text = a.ToString();
                textBox2.Text = b.ToString();
            }

            if (Eps <= 0 || Eps > 0.1)
            {
                Eps = 1e-4;
                textBox3.Text = Eps.ToString();
            }

            int L = 0;

            // Виконання обраного методу
            if (m == 0)
            {
                double fa = f(a, ref k), fb = f(b, ref k);
                if (fa * fb > 0)
                {
                    MessageBox.Show("На цьому інтервалі немає зміни знаку.");
                    return;
                }
                MDP(a, b, Eps, ref k, ref L);
            }
            else if (m == 1)
            {
                if (!int.TryParse(textBox4.Text, out int Kmax))
                {
                    MessageBox.Show("Введіть Kmax для методу Ньютона!");
                    return;
                }
                MN(a, b, Eps, ref k, Kmax, ref L);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
