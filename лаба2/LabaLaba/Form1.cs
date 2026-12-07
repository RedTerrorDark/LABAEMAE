using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LabaLaba
{
    public partial class Form1 : Form
    {
        private double graphMinX, graphMaxX, graphMinY, graphMaxY;
        private string currentFunction = "";

        private double foundMinX = 0, foundMinY = 0;
        private bool hasMinimum = false;

        public Form1()
        {
            InitializeComponent();
        }

        private class MathExpressionEvaluator
        {
            private string expression;
            private int pos = -1;
            private char currentChar;
            private double x;

            public MathExpressionEvaluator(string expression, double x)
            {
                this.expression = expression.ToLower().Replace(",", ".").Replace(" ", "");
                this.x = x;
                NextChar();
            }

            public double Evaluate()
            {
                double result = ParseExpression();
                if (pos < expression.Length)
                    throw new Exception("Неожиданный символ: '" + currentChar + "'");
                return result;
            }

            private void NextChar()
            {
                pos++;
                currentChar = pos < expression.Length ? expression[pos] : '\0';
            }

            private bool Eat(char charToEat)
            {
                while (currentChar == ' ') NextChar();
                if (currentChar == charToEat)
                {
                    NextChar();
                    return true;
                }
                return false;
            }

            private double ParseExpression()
            {
                double result = ParseTerm();
                while (true)
                {
                    if (Eat('+')) result += ParseTerm();
                    else if (Eat('-')) result -= ParseTerm();
                    else return result;
                }
            }

            private double ParseTerm()
            {
                double result = ParsePower();
                while (true)
                {
                    if (Eat('*')) result *= ParsePower();
                    else if (Eat('/'))
                    {
                        double divisor = ParsePower();
                        if (divisor == 0) throw new Exception("Деление на ноль");
                        result /= divisor;
                    }
                    else return result;
                }
            }

            private double ParsePower()
            {
                double result = ParseFactor();
                if (Eat('^'))
                {
                    result = Math.Pow(result, ParsePower());
                }
                return result;
            }

            private double ParseFactor()
            {
                if (Eat('+')) return ParseFactor();
                if (Eat('-')) return -ParseFactor();

                double result = 0;
                if (Eat('('))
                {
                    result = ParseExpression();
                    if (!Eat(')'))
                        throw new Exception("Ожидалась закрывающая скобка ')'");
                    return result;
                }

                if (currentChar >= '0' && currentChar <= '9')
                {
                    while (currentChar >= '0' && currentChar <= '9')
                    {
                        result = result * 10.0 + (currentChar - '0');
                        NextChar();
                    }
                    if (currentChar == '.')
                    {
                        NextChar();
                        double fraction = 1.0;
                        while (currentChar >= '0' && currentChar <= '9')
                        {
                            fraction *= 0.1;
                            result += (currentChar - '0') * fraction;
                            NextChar();
                        }
                    }
                }
                else if (currentChar == 'x')
                {
                    NextChar();
                    return x;
                }
                else if (currentChar == 'e')
                {
                    NextChar();
                    return Math.E;
                }
                else if (currentChar == 'p' && pos + 1 < expression.Length && expression[pos + 1] == 'i')
                {
                    NextChar(); NextChar();
                    return Math.PI;
                }
                else if (currentChar >= 'a' && currentChar <= 'z')
                {
                    System.Text.StringBuilder func = new System.Text.StringBuilder();
                    while (currentChar >= 'a' && currentChar <= 'z')
                    {
                        func.Append(currentChar);
                        NextChar();
                    }
                    string funcName = func.ToString();

                    double arg;
                    if (currentChar == '(')
                    {
                        Eat('(');
                        arg = ParseExpression();
                        if (!Eat(')'))
                            throw new Exception("Ожидалась закрывающая скобка ')' после аргумента функции " + funcName);
                    }
                    else
                    {
                        arg = ParseExpression();
                    }

                    switch (funcName)
                    {
                        case "sin": return Math.Sin(arg);
                        case "cos": return Math.Cos(arg);
                        case "tan": return Math.Tan(arg);
                        case "ctg":
                        case "cot": return 1.0 / Math.Tan(arg);
                        case "exp": return Math.Exp(arg);
                        case "ln": return Math.Log(arg);
                        case "log": return Math.Log10(arg);
                        case "sqrt": return Math.Sqrt(arg);
                        case "abs": return Math.Abs(arg);
                        default: throw new Exception("Неизвестная функция: " + funcName);
                    }
                }

                return result;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Replace('.', ','), out double a))
            {
                textBox1.Text = "Введите число";
                return;
            }
            if (!double.TryParse(textBox2.Text.Replace('.', ','), out double b))
            {
                textBox2.Text = "Введите число";
                return;
            }
            if (a >= b)
            {
                textBox1.Text = "a должна быть меньше b";
                return;
            }
            if (!double.TryParse(textBox3.Text.Replace('.', ','), out double eps))
            {
                textBox3.Text = "Введите число";
                return;
            }
            if (eps <= 0)
            {
                textBox3.Text = "e должна быть больше 0";
                return;
            }

            string func = textBox4.Text.Trim();
            if (string.IsNullOrEmpty(func))
            {
                textBox4.Text = "Введите Формулу функции";
                return;
            }

            try
            {
                EvaluateFunction(func, 0);
                EvaluateFunction(func, 1);

                double fa = EvaluateFunction(func, a);
                double fb = EvaluateFunction(func, b);

                if (double.IsNaN(fa) || double.IsInfinity(fa) || double.IsNaN(fb) || double.IsInfinity(fb))
                {
                    textBox4.Text = "Функция возвращает некорректные значения на границах.";
                    return;
                }
            }
            catch (Exception ex)
            {
                textBox4.Text = "Ошибка в формуле: " + ex.Message;
                return;
            }

            try
            {
                var (minX, minY) = GoldenSectionMin(a, b, eps, func);

                currentFunction = func;
                graphMinX = a;
                graphMaxX = b;
                foundMinX = minX;
                foundMinY = minY;
                hasMinimum = true;

                ComputeYRange(a, b, func);

                pictureBox1.Invalidate();
                pictureBox1.Update();

                label6.Text = $"Минимум: x = {minX:F6},  f(x) = {minY:F6}";
            }
            catch (Exception ex)
            {
                textBox4.Text = ex.Message;
            }
        }

        private double EvaluateFunction(string function, double x)
        {
            try
            {
                var evaluator = new MathExpressionEvaluator(function, x);
                return evaluator.Evaluate();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка вычисления при x={x}: {ex.Message}");
            }
        }
        private (double minX, double minY) GoldenSectionMin(double a, double b, double eps, string f)
        {
            const double phi = 0.618033988749895; // (sqrt(5) - 1) / 2
            int maxIter = 10000;
            int iter = 0;

            double x1, x2;
            double f1, f2;

            x1 = b - phi * (b - a);
            x2 = a + phi * (b - a);
            f1 = EvaluateFunction(f, x1);
            f2 = EvaluateFunction(f, x2);

            while ((b - a) > eps && iter < maxIter)
            {
                if (f1 < f2)
                {
                    b = x2;
                    x2 = x1;
                    f2 = f1;
                    x1 = b - phi * (b - a);
                    f1 = EvaluateFunction(f, x1);
                }
                else
                {
                    a = x1;
                    x1 = x2;
                    f1 = f2;
                    x2 = a + phi * (b - a);
                    f2 = EvaluateFunction(f, x2);
                }
                iter++;
            }

            double minX = (a + b) / 2.0;
            double minY = EvaluateFunction(f, minX);
            return (minX, minY);
        }

        private void ComputeYRange(double a, double b, string f)
        {
            graphMinY = double.MaxValue;
            graphMaxY = double.MinValue;
            int n = 500;
            double step = (b - a) / n;

            for (int i = 0; i <= n; i++)
            {
                double x = a + i * step;
                try
                {
                    double y = EvaluateFunction(f, x);
                    if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                    if (y < graphMinY) graphMinY = y;
                    if (y > graphMaxY) graphMaxY = y;
                }
                catch { }
            }

            if (graphMinY == double.MaxValue || graphMaxY == double.MinValue)
            {
                graphMinY = -10;
                graphMaxY = 10;
            }

            if (graphMinY == graphMaxY)
            {
                graphMinY -= 1;
                graphMaxY += 1;
            }

            double pad = (graphMaxY - graphMinY) * 0.1;
            if (pad < 1e-6) pad = 1;
            graphMinY -= pad;
            graphMaxY += pad;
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

            if (string.IsNullOrEmpty(currentFunction)) return;

            using (var funcPen = new Pen(Color.Blue, 2))
            {
                int steps = W - 2 * margin;
                double? prevY = null;
                double prevScreenX = 0, prevScreenY = 0;

                for (int i = 0; i <= steps; i++)
                {
                    double x = graphMinX + i * (graphMaxX - graphMinX) / steps;
                    double? y;
                    try { y = EvaluateFunction(currentFunction, x); }
                    catch { y = null; }

                    if (y == null || double.IsNaN(y.Value) || double.IsInfinity(y.Value))
                    {
                        prevY = null;
                        continue;
                    }

                    double sx = MapX(x);
                    double sy = MapY(y.Value);

                    if (float.IsInfinity((float)sx) || float.IsInfinity((float)sy))
                    {
                        prevY = null;
                        continue;
                    }

                    if (prevY.HasValue)
                    {
                        if (Math.Abs(sy - prevScreenY) < H)
                            g.DrawLine(funcPen, (float)prevScreenX, (float)prevScreenY, (float)sx, (float)sy);
                    }
                    prevY = y;
                    prevScreenX = sx;
                    prevScreenY = sy;
                }
            }

            if (hasMinimum)
            {
                float mx = (float)MapX(foundMinX);
                float my = (float)MapY(foundMinY);

                if (!float.IsInfinity(mx) && !float.IsInfinity(my))
                {
                    using (var brush = new SolidBrush(Color.Red))
                        g.FillEllipse(brush, mx - 6, my - 6, 12, 12);
                    using (var pen = new Pen(Color.DarkRed, 2))
                        g.DrawEllipse(pen, mx - 6, my - 6, 12, 12);

                    using (var font = new Font(FontFamily.GenericSansSerif, 9, FontStyle.Bold))
                    {
                        string label = $"min ({foundMinX:F3}; {foundMinY:F3})";
                        g.DrawString(label, font, Brushes.DarkRed, mx + 10, my - 20);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Text = "0.001";
            textBox4.Text = "x*x - 4*x + 4";
            hasMinimum = false;
            currentFunction = "";

            pictureBox1.Invalidate();
            pictureBox1.Update();

            label6.Text = "";
        }
    }
}