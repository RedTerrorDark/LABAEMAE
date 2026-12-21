using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabaLaba
{
    public partial class Form1 : Form
    {
        private int N = 3;

        public Form1()
        {
            InitializeComponent();
            InitializeGrids();
        }

        private void InitializeGrids()
        {
            UpdateGridSize(N);
        }

        private void UpdateGridSize(int n)
        {
            N = n;
            numericUpDownN.Value = N;
            dataGridViewA.Columns.Clear();
            dataGridViewA.Rows.Clear();
            for (int i = 0; i < N; i++)
            {
                dataGridViewA.Columns.Add($"col{i}", $"x{i + 1}");
                dataGridViewA.Rows.Add();
            }
            dataGridViewB.Columns.Clear();
            dataGridViewB.Rows.Clear();
            dataGridViewB.Columns.Add("colB", "B (своб. член)");
            for (int i = 0; i < N; i++)
            {
                dataGridViewB.Rows.Add();
            }
            dataGridViewX.Columns.Clear();
            dataGridViewX.Rows.Clear();
            dataGridViewX.Columns.Add("colX", "X (решение)");
            for (int i = 0; i < N; i++)
            {
                dataGridViewX.Rows.Add();
            }
        }

        private void numericUpDownN_ValueChanged(object sender, EventArgs e)
        {
            UpdateGridSize((int)numericUpDownN.Value);
        }

        private (double[,], double[]) ReadData()
        {
            double[,] A = new double[N, N];
            double[] B = new double[N];

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    string val = dataGridViewA.Rows[i].Cells[j].Value?.ToString().Replace('.', ',');
                    if (!double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out A[i, j]))
                        throw new Exception($"Некорректное значение в матрице A (строка {i + 1}, столбец {j + 1})");
                }

                string valB = dataGridViewB.Rows[i].Cells[0].Value?.ToString().Replace('.', ',');
                if (!double.TryParse(valB, NumberStyles.Any, CultureInfo.InvariantCulture, out B[i]))
                    throw new Exception($"Некорректное значение в векторе B (строка {i + 1})");
                B[i] = -B[i];
            }

            return (A, B);
        }

        private void DisplayResult(double[] X)
        {
            for (int i = 0; i < N; i++)
            {
                dataGridViewX.Rows[i].Cells[0].Value = X[i].ToString("F6", CultureInfo.InvariantCulture);
            }
        }
        private async Task SolveAsync(string methodName, Func<double[,], double[], (double[], TimeSpan)> solver)
        {
            try
            {
                var (A, B) = ReadData();
                Cursor = Cursors.WaitCursor;
                labelTime.Text = "Вычисление...";
                dataGridViewX.ClearSelection();
                var (X, time) = await Task.Run(() => solver(A, B));

                DisplayResult(X);
                labelTime.Text = $"{methodName} выполнен за: {time.TotalMilliseconds:F2} мс";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка ввода или вычисления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelTime.Text = "Ошибка";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
        private async void гауссаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await SolveAsync("Метод Гаусса", SolveGauss);
        }

        private (double[], TimeSpan) SolveGauss(double[,] A, double[] B)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = N;
            double[,] aug = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) aug[i, j] = A[i, j];
                aug[i, n] = B[i];
            }

            for (int i = 0; i < n; i++)
            {
                int max = i;
                for (int k = i + 1; k < n; k++) if (Math.Abs(aug[k, i]) > Math.Abs(aug[max, i])) max = k;
                if (Math.Abs(aug[max, i]) < 1e-12) throw new Exception("Матрица вырождена (определитель близок к 0)");

                for (int k = i; k < n + 1; k++) { double tmp = aug[i, k]; aug[i, k] = aug[max, k]; aug[max, k] = tmp; }
                for (int k = i + 1; k < n; k++)
                {
                    double c = -aug[k, i] / aug[i, i];
                    for (int j = i; j < n + 1; j++) aug[k, j] += (i == j) ? 0 : c * aug[i, j];
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                x[i] = aug[i, n] / aug[i, i];
                for (int k = i - 1; k >= 0; k--) aug[k, n] -= aug[k, i] * x[i];
            }
            sw.Stop();
            return (x, sw.Elapsed);
        }
        private async void жорданаГауссаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await SolveAsync("Метод Жордана-Гаусса", SolveGaussJordan);
        }

        private (double[], TimeSpan) SolveGaussJordan(double[,] A, double[] B)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = N;
            double[,] aug = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) aug[i, j] = A[i, j];
                aug[i, n] = B[i];
            }

            for (int i = 0; i < n; i++)
            {
                int max = i;
                for (int k = i + 1; k < n; k++) if (Math.Abs(aug[k, i]) > Math.Abs(aug[max, i])) max = k;
                if (Math.Abs(aug[max, i]) < 1e-12) throw new Exception("Матрица вырождена");

                for (int k = i; k < n + 1; k++) { double tmp = aug[i, k]; aug[i, k] = aug[max, k]; aug[max, k] = tmp; }
                double div = aug[i, i];
                for (int j = i; j < n + 1; j++) aug[i, j] /= div;

                for (int k = 0; k < n; k++)
                {
                    if (k != i)
                    {
                        double factor = aug[k, i];
                        for (int j = i; j < n + 1; j++) aug[k, j] -= factor * aug[i, j];
                    }
                }
            }

            double[] x = new double[n];
            for (int i = 0; i < n; i++) x[i] = aug[i, n];
            sw.Stop();
            return (x, sw.Elapsed);
        }
        private async void крамераToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await SolveAsync("Метод Крамера", SolveCramer);
        }

        private double GetDeterminant(double[,] matrix, int n)
        {
            double[,] temp = (double[,])matrix.Clone();
            double det = 1.0;
            for (int i = 0; i < n; i++)
            {
                int max = i;
                for (int k = i + 1; k < n; k++) if (Math.Abs(temp[k, i]) > Math.Abs(temp[max, i])) max = k;
                if (Math.Abs(temp[max, i]) < 1e-12) return 0.0;
                if (max != i)
                {
                    for (int j = i; j < n; j++) { double tmp = temp[i, j]; temp[i, j] = temp[max, j]; temp[max, j] = tmp; }
                    det = -det;
                }
                det *= temp[i, i];
                for (int k = i + 1; k < n; k++)
                {
                    double factor = temp[k, i] / temp[i, i];
                    for (int j = i; j < n; j++) temp[k, j] -= factor * temp[i, j];
                }
            }
            return det;
        }

        private (double[], TimeSpan) SolveCramer(double[,] A, double[] B)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int n = N;
            double detA = GetDeterminant(A, n);
            if (Math.Abs(detA) < 1e-12) throw new Exception("Определитель матрицы A равен 0. Метод Крамера неприменим.");

            double[] x = new double[n];
            for (int i = 0; i < n; i++)
            {
                double[,] Ai = (double[,])A.Clone();
                for (int row = 0; row < n; row++) Ai[row, i] = B[row];
                x[i] = GetDeterminant(Ai, n) / detA;
            }
            sw.Stop();
            return (x, sw.Elapsed);
        }
        private void сгенерироватьДанныеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            for (int i = 0; i < N; i++)
            {
                double rowSum = 0;
                for (int j = 0; j < N; j++)
                {
                    if (i == j) continue;
                    double val = rnd.NextDouble() * 10 - 5;
                    dataGridViewA.Rows[i].Cells[j].Value = val.ToString("F2", CultureInfo.InvariantCulture);
                    rowSum += Math.Abs(val);
                }
                dataGridViewA.Rows[i].Cells[i].Value = (rowSum + rnd.NextDouble() * 5 + 1).ToString("F2", CultureInfo.InvariantCulture);
                dataGridViewB.Rows[i].Cells[0].Value = (rnd.NextDouble() * 20 - 10).ToString("F2", CultureInfo.InvariantCulture);
            }
            dataGridViewX.Rows.Clear();
            for (int i = 0; i < N; i++) dataGridViewX.Rows.Add();
            labelTime.Text = "Данные сгенерированы";
        }

        private void загрузитьИзExcelCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] lines = File.ReadAllLines(ofd.FileName);
                        int row = 0;
                        foreach (string line in lines)
                        {
                            if (row >= N) break;
                            string[] parts = line.Split(new[] { ';', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int j = 0; j < N && j < parts.Length; j++)
                            {
                                dataGridViewA.Rows[row].Cells[j].Value = parts[j].Trim();
                            }
                            if (parts.Length > N)
                            {
                                dataGridViewB.Rows[row].Cells[0].Value = parts[N].Trim();
                            }
                            row++;
                        }
                        labelTime.Text = "Данные загружены";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки: " + ex.Message);
                    }
                }
            }
        }

        private void экспортироватьВExcelCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("Матрица A");
                            for (int i = 0; i < N; i++)
                            {
                                string[] rowA = new string[N];
                                for (int j = 0; j < N; j++) rowA[j] = dataGridViewA.Rows[i].Cells[j].Value?.ToString() ?? "";
                                sw.WriteLine(string.Join(";", rowA));
                            }
                            sw.WriteLine("\nВектор B (исходный, до инверсии знака)");
                            for (int i = 0; i < N; i++)
                            {
                                string val = dataGridViewB.Rows[i].Cells[0].Value?.ToString() ?? "";
                                if (double.TryParse(val.Replace('.', ','), out double bVal))
                                {
                                    sw.WriteLine((-bVal).ToString("F6", CultureInfo.InvariantCulture));
                                }
                                else
                                {
                                    sw.WriteLine(val);
                                }
                            }
                            sw.WriteLine("\nВектор X (решение)");
                            for (int i = 0; i < N; i++)
                            {
                                sw.WriteLine(dataGridViewX.Rows[i].Cells[0].Value?.ToString() ?? "");
                            }
                        }
                        MessageBox.Show("Экспорт успешно завершен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка экспорта: " + ex.Message);
                    }
                }
            }
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++) dataGridViewA.Rows[i].Cells[j].Value = "";
                dataGridViewB.Rows[i].Cells[0].Value = "";
                dataGridViewX.Rows[i].Cells[0].Value = "";
            }
            labelTime.Text = "";
        }
    }
}