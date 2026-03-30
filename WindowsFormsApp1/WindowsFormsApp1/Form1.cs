using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text;

            int pos, len;

            // 🔹 перевірка чи введені числа
            if (!int.TryParse(textBox3.Text, out pos) ||
                !int.TryParse(textBox4.Text, out len))
            {
                MessageBox.Show("Введіть числа для позиції і довжини!");
                return;
            }

            // 🔹 перевірка меж
            if (pos < 0 || pos >= s.Length)
            {
                MessageBox.Show("Невірна позиція!");
                return;
            }

            if (len < 0)
            {
                MessageBox.Show("Довжина не може бути від'ємною!");
                return;
            }

            string result = "";

            for (int i = 0; i < s.Length; i++)
            {
                // пропускаємо частину, яку треба видалити
                if (i < pos || i >= pos + len)
                {
                    result += s[i];
                }
            }

            textBoxResult.Text = result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text;
            string sub = textBox2.Text;

            int first = -1;
            int last = -1;

            // пошук першого
            for (int i = 0; i <= s.Length - sub.Length; i++)
            {
                bool found = true;

                for (int j = 0; j < sub.Length; j++)
                {
                    if (s[i + j] != sub[j])
                    {
                        found = false;
                        break;
                    }
                }

                if (found)
                {
                    first = i;
                    break;
                }
            }

            // пошук останнього
            for (int i = 0; i <= s.Length - sub.Length; i++)
            {
                bool found = true;

                for (int j = 0; j < sub.Length; j++)
                {
                    if (s[i + j] != sub[j])
                    {
                        found = false;
                        break;
                    }
                }

                if (found)
                {
                    last = i;
                }
            }

            textBoxResult.Text = "First: " + first + "  Last: " + last;
        }
    }
}
