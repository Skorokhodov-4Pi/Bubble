
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Text = "Сортировка чисел";
            Width = 600;
            Height = 450;

            Label label1 = new Label();
            label1.Text = "Исходные числа:";
            label1.SetBounds(10, 10, 200, 25);
            Controls.Add(label1);

            TextBox textBox1 = new TextBox();
            textBox1.Name = "textBox1";
            textBox1.Multiline = true;
            textBox1.SetBounds(10, 35, 550, 80);
            Controls.Add(textBox1);

            Button button1 = new Button();
            button1.Text = "Открыть файл";
            button1.SetBounds(10, 125, 150, 30);
            Controls.Add(button1);

            Label label2 = new Label();
            label2.Text = "Результаты:";
            label2.SetBounds(10, 170, 200, 25);
            Controls.Add(label2);

            TextBox textBox2 = new TextBox();
            textBox2.Name = "textBox2";
            textBox2.Multiline = true;
            textBox2.ReadOnly = true;
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.SetBounds(10, 195, 550, 180);
            Controls.Add(textBox2);
            Button button2 = new Button();
            button2.Text = "Выполнить сортировку";
            button2.SetBounds(180, 125, 200, 30);
            Controls.Add(button2);
            button1.Click += (s, e) =>
            {
                OpenFileDialog open = new OpenFileDialog();
                open.Filter = "Текстовые файлы|*.txt";

                if (open.ShowDialog() == DialogResult.OK)
                    textBox1.Text = File.ReadAllText(open.FileName);
            };

            button2.Click += (s, e) =>
            {
                try
                {
                    int[] numbers = textBox1.Text
                        .Split(new char[] { ' ', '\n', '\r', '\t', ',', ';' },
                            StringSplitOptions.RemoveEmptyEntries)
                        .Select(int.Parse)
                        .ToArray();

                    if (numbers.Length == 0)
                    {
                        MessageBox.Show("Файл пуст!");
                        return;
                    }

                    foreach (int n in numbers)
                    {
                        if (n < -2000 || n > 2000)
                        {
                            MessageBox.Show("Числа должны быть от -2000 до 2000!");
                            return;
                        }
                    }

                    int[] a = numbers
                        .Where(n => n < 0 &&
                            (Math.Abs(n).ToString().Contains("1") ||
                             Math.Abs(n).ToString().Contains("3")))
                        .ToArray();

                    if (a.Length == 0)
                    {
                        MessageBox.Show("Подходящих чисел нет!");
                        return;
                    }

                    // Сортировка Шелла по возрастанию
                    int[] b = (int[])a.Clone();

                    for (int gap = b.Length / 2; gap > 0; gap /= 2)
                    {
                        for (int i = gap; i < b.Length; i++)
                        {
                            int temp = b[i];
                            int j = i;

                            while (j >= gap && b[j - gap] > temp)
                            {
                                b[j] = b[j - gap];
                                j -= gap;
                            }

                            b[j] = temp;
                        }
                    }

                    // Сортировка выбором по убыванию
                    int[] c = (int[])a.Clone();

                    for (int i = 0; i < c.Length - 1; i++)
                    {
                        int max = i;

                        for (int j = i + 1; j < c.Length; j++)
                            if (c[j] > c[max])
                                max = j;

                        int temp = c[i];
                        c[i] = c[max];
                        c[max] = temp;
                    }

                    textBox2.Text =
                        "После отбора:\r\n" + string.Join(" ", a) +
                        "\r\n\r\nПо возрастанию (Шелла):\r\n" +
                        string.Join(" ", b) +
                        "\r\n\r\nПо убыванию (выбором):\r\n" +
                        string.Join(" ", c);
                }
                catch
                {
                    MessageBox.Show("Проверьте правильность введённых чисел!");
                }
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
