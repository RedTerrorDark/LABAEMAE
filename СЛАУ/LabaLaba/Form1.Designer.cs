namespace LabaLaba
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            действияToolStripMenuItem = new ToolStripMenuItem();
            рассчитатьToolStripMenuItem = new ToolStripMenuItem();
            гауссаToolStripMenuItem = new ToolStripMenuItem();
            жорданаГауссаToolStripMenuItem = new ToolStripMenuItem();
            крамераToolStripMenuItem = new ToolStripMenuItem();
            очиститьToolStripMenuItem = new ToolStripMenuItem();
            данныеToolStripMenuItem = new ToolStripMenuItem();
            сгенерироватьДанныеToolStripMenuItem = new ToolStripMenuItem();
            загрузитьИзExcelCSVToolStripMenuItem = new ToolStripMenuItem();
            экспортироватьВExcelCSVToolStripMenuItem = new ToolStripMenuItem();
            dataGridViewA = new DataGridView();
            dataGridViewB = new DataGridView();
            dataGridViewX = new DataGridView();
            labelInfo = new Label();
            labelTime = new Label();
            numericUpDownN = new NumericUpDown();
            labelN = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownN).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { действияToolStripMenuItem, данныеToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1031, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // действияToolStripMenuItem
            // 
            действияToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { рассчитатьToolStripMenuItem, очиститьToolStripMenuItem });
            действияToolStripMenuItem.Name = "действияToolStripMenuItem";
            действияToolStripMenuItem.Size = new Size(70, 20);
            действияToolStripMenuItem.Text = "Действия";
            // 
            // рассчитатьToolStripMenuItem
            // 
            рассчитатьToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { гауссаToolStripMenuItem, жорданаГауссаToolStripMenuItem, крамераToolStripMenuItem });
            рассчитатьToolStripMenuItem.Name = "рассчитатьToolStripMenuItem";
            рассчитатьToolStripMenuItem.Size = new Size(179, 22);
            рассчитатьToolStripMenuItem.Text = "Рассчитать (метод)";
            // 
            // гауссаToolStripMenuItem
            // 
            гауссаToolStripMenuItem.Name = "гауссаToolStripMenuItem";
            гауссаToolStripMenuItem.Size = new Size(203, 22);
            гауссаToolStripMenuItem.Text = "Метод Гаусса";
            гауссаToolStripMenuItem.Click += гауссаToolStripMenuItem_Click;
            // 
            // жорданаГауссаToolStripMenuItem
            // 
            жорданаГауссаToolStripMenuItem.Name = "жорданаГауссаToolStripMenuItem";
            жорданаГауссаToolStripMenuItem.Size = new Size(203, 22);
            жорданаГауссаToolStripMenuItem.Text = "Метод Жордана-Гаусса";
            жорданаГауссаToolStripMenuItem.Click += жорданаГауссаToolStripMenuItem_Click;
            // 
            // крамераToolStripMenuItem
            // 
            крамераToolStripMenuItem.Name = "крамераToolStripMenuItem";
            крамераToolStripMenuItem.Size = new Size(203, 22);
            крамераToolStripMenuItem.Text = "Метод Крамера";
            крамераToolStripMenuItem.Click += крамераToolStripMenuItem_Click;
            // 
            // очиститьToolStripMenuItem
            // 
            очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            очиститьToolStripMenuItem.Size = new Size(179, 22);
            очиститьToolStripMenuItem.Text = "Очистить";
            очиститьToolStripMenuItem.Click += очиститьToolStripMenuItem_Click;
            // 
            // данныеToolStripMenuItem
            // 
            данныеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сгенерироватьДанныеToolStripMenuItem, загрузитьИзExcelCSVToolStripMenuItem, экспортироватьВExcelCSVToolStripMenuItem });
            данныеToolStripMenuItem.Name = "данныеToolStripMenuItem";
            данныеToolStripMenuItem.Size = new Size(62, 20);
            данныеToolStripMenuItem.Text = "Данные";
            // 
            // сгенерироватьДанныеToolStripMenuItem
            // 
            сгенерироватьДанныеToolStripMenuItem.Name = "сгенерироватьДанныеToolStripMenuItem";
            сгенерироватьДанныеToolStripMenuItem.Size = new Size(234, 22);
            сгенерироватьДанныеToolStripMenuItem.Text = "Сгенерировать данные";
            сгенерироватьДанныеToolStripMenuItem.Click += сгенерироватьДанныеToolStripMenuItem_Click;
            // 
            // загрузитьИзExcelCSVToolStripMenuItem
            // 
            загрузитьИзExcelCSVToolStripMenuItem.Name = "загрузитьИзExcelCSVToolStripMenuItem";
            загрузитьИзExcelCSVToolStripMenuItem.Size = new Size(234, 22);
            загрузитьИзExcelCSVToolStripMenuItem.Text = "Загрузить из Excel / CSV";
            загрузитьИзExcelCSVToolStripMenuItem.Click += загрузитьИзExcelCSVToolStripMenuItem_Click;
            // 
            // экспортироватьВExcelCSVToolStripMenuItem
            // 
            экспортироватьВExcelCSVToolStripMenuItem.Name = "экспортироватьВExcelCSVToolStripMenuItem";
            экспортироватьВExcelCSVToolStripMenuItem.Size = new Size(234, 22);
            экспортироватьВExcelCSVToolStripMenuItem.Text = "Экспортировать в Excel / CSV";
            экспортироватьВExcelCSVToolStripMenuItem.Click += экспортироватьВExcelCSVToolStripMenuItem_Click;
            // 
            // dataGridViewA
            // 
            dataGridViewA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewA.Location = new Point(14, 58);
            dataGridViewA.Margin = new Padding(4, 3, 4, 3);
            dataGridViewA.Name = "dataGridViewA";
            dataGridViewA.Size = new Size(391, 462);
            dataGridViewA.TabIndex = 1;
            // 
            // dataGridViewB
            // 
            dataGridViewB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewB.Location = new Point(413, 58);
            dataGridViewB.Margin = new Padding(4, 3, 4, 3);
            dataGridViewB.Name = "dataGridViewB";
            dataGridViewB.Size = new Size(277, 462);
            dataGridViewB.TabIndex = 2;
            // 
            // dataGridViewX
            // 
            dataGridViewX.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewX.Location = new Point(698, 58);
            dataGridViewX.Margin = new Padding(4, 3, 4, 3);
            dataGridViewX.Name = "dataGridViewX";
            dataGridViewX.ReadOnly = true;
            dataGridViewX.Size = new Size(306, 462);
            dataGridViewX.TabIndex = 3;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelInfo.Location = new Point(14, 31);
            labelInfo.Margin = new Padding(4, 0, 4, 0);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(472, 15);
            labelInfo.TabIndex = 4;
            labelInfo.Text = "Решается система A * X = -B (исходя из условия задачи: A * X + B = 0)";
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTime.ForeColor = Color.DarkBlue;
            labelTime.Location = new Point(635, 531);
            labelTime.Margin = new Padding(4, 0, 4, 0);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(0, 17);
            labelTime.TabIndex = 5;
            // 
            // numericUpDownN
            // 
            numericUpDownN.Location = new Point(670, 24);
            numericUpDownN.Margin = new Padding(4, 3, 4, 3);
            numericUpDownN.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numericUpDownN.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownN.Name = "numericUpDownN";
            numericUpDownN.Size = new Size(70, 23);
            numericUpDownN.TabIndex = 6;
            numericUpDownN.Value = new decimal(new int[] { 3, 0, 0, 0 });
            numericUpDownN.ValueChanged += numericUpDownN_ValueChanged;
            // 
            // labelN
            // 
            labelN.AutoSize = true;
            labelN.Location = new Point(512, 32);
            labelN.Margin = new Padding(4, 0, 4, 0);
            labelN.Name = "labelN";
            labelN.Size = new Size(150, 15);
            labelN.TabIndex = 7;
            labelN.Text = "Размер матрицы N (2..50):";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 590);
            Controls.Add(labelN);
            Controls.Add(numericUpDownN);
            Controls.Add(labelTime);
            Controls.Add(labelInfo);
            Controls.Add(dataGridViewX);
            Controls.Add(dataGridViewB);
            Controls.Add(dataGridViewA);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Лабораторная №6: Решение СЛАУ";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewB).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem действияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem рассчитатьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem гауссаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem жорданаГауссаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem крамераToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem очиститьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem данныеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сгенерироватьДанныеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem загрузитьИзExcelCSVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem экспортироватьВExcelCSVToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridViewA;
        private System.Windows.Forms.DataGridView dataGridViewB;
        private System.Windows.Forms.DataGridView dataGridViewX;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.NumericUpDown numericUpDownN;
        private System.Windows.Forms.Label labelN;
    }
}