using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;

namespace LabaLaba
{
    public partial class Form1 : Form
    {
        private double graphMinX, graphMaxX, graphMinY, graphMaxY;
        private double[] a1, a2;

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Add("X", "X");
            dataGridView1.Columns.Add("Y", "Y");
            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.RowHeadersVisible = false;
        }

        private void рассчитатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для расчета", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var (xValues, yValues) = ReadDataFromGrid();

                if (xValues.Length < 2)
                {
                    MessageBox.Show("Необходимо минимум 2 точки для расчета", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                a1 = LeastSquaresLinear(xValues, yValues);
                a2 = LeastSquaresQuadratic(xValues, yValues);

                ComputeGraphRange(xValues, yValues);
                pictureBox1.Invalidate();
                pictureBox1.Update();

                ShowResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (double[] x, double[] y) ReadDataFromGrid()
        {
            int count = 0;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow) continue;
                if (dataGridView1.Rows[i].Cells[0].Value != null && dataGridView1.Rows[i].Cells[1].Value != null)
                    count++;
            }

            double[] xValues = new double[count];
            double[] yValues = new double[count];
            int idx = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow) continue;
                if (dataGridView1.Rows[i].Cells[0].Value == null || dataGridView1.Rows[i].Cells[1].Value == null) continue;

                string xStr = dataGridView1.Rows[i].Cells[0].Value.ToString().Replace('.', ',');
                string yStr = dataGridView1.Rows[i].Cells[1].Value.ToString().Replace('.', ',');

                if (!double.TryParse(xStr, out double x) || !double.TryParse(yStr, out double y))
                {
                    throw new Exception($"Некорректные данные в строке {i + 1}");
                }

                xValues[idx] = x;
                yValues[idx] = y;
                idx++;
            }

            return (xValues, yValues);
        }

        private double[] LeastSquaresLinear(double[] x, double[] y)
        {
            int n = x.Length;
            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;

            for (int i = 0; i < n; i++)
            {
                sumX += x[i];
                sumY += y[i];
                sumXY += x[i] * y[i];
                sumX2 += x[i] * x[i];
            }

            double det = n * sumX2 - sumX * sumX;
            if (Math.Abs(det) < 1e-12) throw new Exception("Определитель матрицы близок к нулю");

            double a0 = (sumY * sumX2 - sumX * sumXY) / det;
            double a1 = (n * sumXY - sumX * sumY) / det;

            return new double[] { a0, a1 };
        }

        private double[] LeastSquaresQuadratic(double[] x, double[] y)
        {
            int n = x.Length;
            double sumX = 0, sumX2 = 0, sumX3 = 0, sumX4 = 0;
            double sumY = 0, sumXY = 0, sumX2Y = 0;

            for (int i = 0; i < n; i++)
            {
                sumX += x[i];
                sumX2 += x[i] * x[i];
                sumX3 += x[i] * x[i] * x[i];
                sumX4 += x[i] * x[i] * x[i] * x[i];
                sumY += y[i];
                sumXY += x[i] * y[i];
                sumX2Y += x[i] * x[i] * y[i];
            }

            double[,] A = {
                { n, sumX, sumX2 },
                { sumX, sumX2, sumX3 },
                { sumX2, sumX3, sumX4 }
            };

            double[] B = { sumY, sumXY, sumX2Y };

            return SolveLinearSystem(A, B);
        }

        private double[] SolveLinearSystem(double[,] A, double[] B)
        {
            int n = B.Length;
            double[,] augmented = new double[n, n + 1];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    augmented[i, j] = A[i, j];
                augmented[i, n] = B[i];
            }
            for (int i = 0; i < n; i++)
            {
                double maxEl = Math.Abs(augmented[i, i]);
                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(augmented[k, i]) > maxEl)
                    {
                        maxEl = Math.Abs(augmented[k, i]);
                        maxRow = k;
                    }
                }

                if (maxEl < 1e-12) throw new Exception("Система вырождена");

                for (int k = i; k < n + 1; k++)
                {
                    double tmp = augmented[maxRow, k];
                    augmented[maxRow, k] = augmented[i, k];
                    augmented[i, k] = tmp;
                }

                for (int k = i + 1; k < n; k++)
                {
                    double c = -augmented[k, i] / augmented[i, i];
                    for (int j = i; j < n + 1; j++)
                    {
                        if (i == j)
                            augmented[k, j] = 0;
                        else
                            augmented[k, j] += c * augmented[i, j];
                    }
                }
            }
            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                x[i] = augmented[i, n] / augmented[i, i];
                for (int k = i - 1; k >= 0; k--)
                    augmented[k, n] -= augmented[k, i] * x[i];
            }

            return x;
        }

        private void ShowResults()
        {
            string result = "Полином 1-й степени: y = " + a1[0].ToString("F4") + " + " + a1[1].ToString("F4") + "*x\n";
            result += "Полином 2-й степени: y = " + a2[0].ToString("F4") + " + " + a2[1].ToString("F4") + "*x + " + a2[2].ToString("F4") + "*x²";
            MessageBox.Show(result, "Результаты расчета", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            a1 = null;
            a2 = null;
            pictureBox1.Invalidate();
            pictureBox1.Update();
        }

        private void загрузитьИзExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dataGridView1.Rows.Clear();
                    string[] lines = File.ReadAllLines(ofd.FileName);

                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(new char[] { ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            dataGridView1.Rows.Add(parts[0].Trim(), parts[1].Trim());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void загрузитьИзGoogleTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Для загрузки из Google Table:\n1. Откройте таблицу\n2. Файл -> Скачать как -> CSV\n3. Используйте пункт 'Загрузить из Excel'",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void сгенерироватьДанныеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form inputForm = new Form())
            {
                inputForm.Width = 320;
                inputForm.Height = 160;
                inputForm.Text = "Генерация данных";
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.MaximizeBox = false;
                inputForm.MinimizeBox = false;

                Label label = new Label()
                {
                    Left = 20,
                    Top = 20,
                    Text = "Введите количество точек для генерации:",
                    Width = 260
                };

                TextBox textBox = new TextBox()
                {
                    Left = 20,
                    Top = 50,
                    Width = 260,
                    Text = "150"
                };

                Button confirmation = new Button()
                {
                    Text = "Сгенерировать",
                    Left = 110,
                    Width = 100,
                    Top = 90,
                    DialogResult = DialogResult.OK
                };

                inputForm.Controls.Add(label);
                inputForm.Controls.Add(textBox);
                inputForm.Controls.Add(confirmation);
                inputForm.AcceptButton = confirmation;

                if (inputForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (int.TryParse(textBox.Text, out int count) && count > 1 && count <= 10000)
                    {
                        dataGridView1.SuspendLayout();
                        dataGridView1.Rows.Clear();
                        Random rnd = new Random();
                        for (int i = 0; i < count; i++)
                        {
                            double x = -10.0 + (20.0 * i / (count - 1));

                            double noise = (rnd.NextDouble() - 0.5) * 5.0;
                            double y = 0.5 * x * x + 2.0 * x + 1.0 + noise;
                            string xStr = x.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
                            string yStr = y.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

                            dataGridView1.Rows.Add(xStr, yStr);
                        }

                        dataGridView1.ResumeLayout();
                        рассчитатьToolStripMenuItem_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Введите корректное целое число больше 1 и не более 10000.",
                            "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void ComputeGraphRange(double[] x, double[] y)
        {
            graphMinX = double.MaxValue;
            graphMaxX = double.MinValue;
            graphMinY = double.MaxValue;
            graphMaxY = double.MinValue;

            for (int i = 0; i < x.Length; i++)
            {
                if (x[i] < graphMinX) graphMinX = x[i];
                if (x[i] > graphMaxX) graphMaxX = x[i];
                if (y[i] < graphMinY) graphMinY = y[i];
                if (y[i] > graphMaxY) graphMaxY = y[i];
            }
            double padX = (graphMaxX - graphMinX) * 0.1;
            double padY = (graphMaxY - graphMinY) * 0.1;

            if (padX < 0.1) padX = 1;
            if (padY < 0.1) padY = 1;

            graphMinX -= padX;
            graphMaxX += padX;
            graphMinY -= padY;
            graphMaxY += padY;
        }

        private void Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int W = pictureBox1.ClientSize.Width;
            int H = pictureBox1.ClientSize.Height;
            int margin = 50;

            double MapX(double x)
            {
                double range = graphMaxX - graphMinX;
                if (Math.Abs(range) < 1e-9) return margin + (W - 2 * margin) / 2.0;
                return margin + (x - graphMinX) / range * (W - 2 * margin);
            }

            double MapY(double y)
            {
                double range = graphMaxY - graphMinY;
                if (Math.Abs(range) < 1e-9) return (H - margin) - (H - 2 * margin) / 2.0;
                return (H - margin) - (y - graphMinY) / range * (H - 2 * margin);
            }
            using (var gridPen = new Pen(Color.FromArgb(230, 230, 230), 1))
            {
                int gridCount = 10;
                for (int i = 0; i <= gridCount; i++)
                {
                    double x = graphMinX + i * (graphMaxX - graphMinX) / gridCount;
                    double y = graphMinY + i * (graphMaxY - graphMinY) / gridCount;

                    float sx = (float)MapX(x);
                    float sy = (float)MapY(y);

                    if (!float.IsInfinity(sx) && !float.IsNaN(sx))
                        g.DrawLine(gridPen, sx, margin, sx, H - margin);

                    if (!float.IsInfinity(sy) && !float.IsNaN(sy))
                        g.DrawLine(gridPen, margin, sy, W - margin, sy);
                }
            }
            using (var axisPen = new Pen(Color.Black, 1.5f))
            {
                if (graphMinY <= 0 && graphMaxY >= 0)
                    g.DrawLine(axisPen, margin, (float)MapY(0), W - margin, (float)MapY(0));
                if (graphMinX <= 0 && graphMaxX >= 0)
                    g.DrawLine(axisPen, (float)MapX(0), margin, (float)MapX(0), H - margin);
            }
            using (var borderPen = new Pen(Color.Black, 1))
                g.DrawRectangle(borderPen, margin, margin, W - 2 * margin, H - 2 * margin);
            using (var font = new Font(FontFamily.GenericSansSerif, 8))
            {
                g.DrawString(graphMinX.ToString("F2"), font, Brushes.Black, margin - 10, H - margin + 5);
                g.DrawString(graphMaxX.ToString("F2"), font, Brushes.Black, W - margin - 30, H - margin + 5);
                g.DrawString(graphMaxY.ToString("F2"), font, Brushes.Black, 5, margin - 5);
                g.DrawString(graphMinY.ToString("F2"), font, Brushes.Black, 5, H - margin - 15);
            }

            if (dataGridView1.Rows.Count > 0)
            {
                try
                {
                    var (xValues, yValues) = ReadDataFromGrid();

                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        for (int i = 0; i < xValues.Length; i++)
                        {
                            float px = (float)MapX(xValues[i]);
                            float py = (float)MapY(yValues[i]);
                            g.FillEllipse(brush, px - 4, py - 4, 8, 8);
                        }
                    }
                }
                catch { }
            }

            if (a1 != null)
            {
                using (var pen = new Pen(Color.Red, 2))
                {
                    int steps = W - 2 * margin;
                    double prevX = 0, prevY = 0;
                    bool first = true;

                    for (int i = 0; i <= steps; i++)
                    {
                        double x = graphMinX + i * (graphMaxX - graphMinX) / steps;
                        double y = a1[0] + a1[1] * x;

                        float sx = (float)MapX(x);
                        float sy = (float)MapY(y);

                        if (!first)
                        {
                            g.DrawLine(pen, (float)prevX, (float)prevY, sx, sy);
                        }

                        prevX = sx;
                        prevY = sy;
                        first = false;
                    }
                }
            }

            if (a2 != null)
            {
                using (var pen = new Pen(Color.Green, 2))
                {
                    int steps = W - 2 * margin;
                    double prevX = 0, prevY = 0;
                    bool first = true;

                    for (int i = 0; i <= steps; i++)
                    {
                        double x = graphMinX + i * (graphMaxX - graphMinX) / steps;
                        double y = a2[0] + a2[1] * x + a2[2] * x * x;

                        float sx = (float)MapX(x);
                        float sy = (float)MapY(y);

                        if (!first)
                        {
                            g.DrawLine(pen, (float)prevX, (float)prevY, sx, sy);
                        }

                        prevX = sx;
                        prevY = sy;
                        first = false;
                    }
                }
            }
        }
    }
}