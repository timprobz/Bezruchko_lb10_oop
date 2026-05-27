using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Lab10_Variant2
{
    // Оскільки ми видалили файл дизайнера, цей клас є повним
    public partial class Form1 : Form
    {
        private Thread? thread1, thread2, thread3;
        private CancellationTokenSource cts = new CancellationTokenSource();
        private RichTextBox rtb1, rtb2, rtb3;

        public Form1()
        {
            // Налаштування вікна
            this.Text = "Лабораторна 10 - Криптографія";
            this.Size = new Size(820, 350);

            // Створення вікон виводу
            rtb1 = new RichTextBox { Location = new Point(10, 10), Size = new Size(250, 200), ReadOnly = true };
            rtb2 = new RichTextBox { Location = new Point(270, 10), Size = new Size(250, 200), ReadOnly = true };
            rtb3 = new RichTextBox { Location = new Point(530, 10), Size = new Size(250, 200), ReadOnly = true };

            // Кнопки
            Button btnStart = new Button { Text = "Запустити все", Location = new Point(10, 250), Size = new Size(150, 40) };
            Button btnStop = new Button { Text = "Зупинити все", Location = new Point(170, 250), Size = new Size(150, 40) };

            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;

            this.Controls.AddRange(new Control[] { rtb1, rtb2, rtb3, btnStart, btnStop });
        }

        private void RunMethod(RichTextBox rtb, string name, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    string msg = $"{name}: {Guid.NewGuid().ToString().Substring(0, 6)}\n";
                    // Безпечний виклик оновлення інтерфейсу
                    rtb.Invoke((MethodInvoker)(() => rtb.AppendText(msg)));
                    Thread.Sleep(500);
                }
            }
            catch { }
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            cts = new CancellationTokenSource(); // Скидаємо токен для повторного запуску
            thread1 = new Thread(() => RunMethod(rtb1, "LUCIFER", cts.Token));
            thread2 = new Thread(() => RunMethod(rtb2, "N-HASH", cts.Token));
            thread3 = new Thread(() => RunMethod(rtb3, "RSA", cts.Token));

            thread1.Start(); thread2.Start(); thread3.Start();
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            cts.Cancel(); // Зупиняє всі потоки через токен
        }
    }
}