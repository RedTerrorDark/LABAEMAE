namespace LabaLaba
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            menuStrip1 = new MenuStrip();
            крутаяМенюшкаToolStripMenuItem = new ToolStripMenuItem();
            рассчитатьToolStripMenuItem = new ToolStripMenuItem();
            очиститьToolStripMenuItem = new ToolStripMenuItem();
            загрузитьИзExcelToolStripMenuItem = new ToolStripMenuItem();
            загрузитьИзGoogleTableToolStripMenuItem = new ToolStripMenuItem();
            сгенерироватьДанныеToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(334, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(542, 499);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += Paint; // Событие отрисовки
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 24);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(316, 499);
            dataGridView1.TabIndex = 5;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { крутаяМенюшкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(877, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // крутаяМенюшкаToolStripMenuItem
            // 
            крутаяМенюшкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { рассчитатьToolStripMenuItem, очиститьToolStripMenuItem, загрузитьИзExcelToolStripMenuItem, загрузитьИзGoogleTableToolStripMenuItem, сгенерироватьДанныеToolStripMenuItem });
            крутаяМенюшкаToolStripMenuItem.Name = "крутаяМенюшкаToolStripMenuItem";
            крутаяМенюшкаToolStripMenuItem.Size = new Size(114, 20);
            крутаяМенюшкаToolStripMenuItem.Text = "Крутая менюшка";
            // 
            // рассчитатьToolStripMenuItem
            // 
            рассчитатьToolStripMenuItem.Name = "рассчитатьToolStripMenuItem";
            рассчитатьToolStripMenuItem.Size = new Size(214, 22);
            рассчитатьToolStripMenuItem.Text = "Рассчитать";
            рассчитатьToolStripMenuItem.Click += new System.EventHandler(this.рассчитатьToolStripMenuItem_Click); // <-- ДОБАВЛЕНО
            // 
            // очиститьToolStripMenuItem
            // 
            очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            очиститьToolStripMenuItem.Size = new Size(214, 22);
            очиститьToolStripMenuItem.Text = "Очистить";
            очиститьToolStripMenuItem.Click += new System.EventHandler(this.очиститьToolStripMenuItem_Click); // <-- ДОБАВЛЕНО
            // 
            // загрузитьИзExcelToolStripMenuItem
            // 
            загрузитьИзExcelToolStripMenuItem.Name = "загрузитьИзExcelToolStripMenuItem";
            загрузитьИзExcelToolStripMenuItem.Size = new Size(214, 22);
            загрузитьИзExcelToolStripMenuItem.Text = "Загрузить из Excel";
            загрузитьИзExcelToolStripMenuItem.Click += new System.EventHandler(this.загрузитьИзExcelToolStripMenuItem_Click); // <-- ДОБАВЛЕНО
            // 
            // загрузитьИзGoogleTableToolStripMenuItem
            // 
            загрузитьИзGoogleTableToolStripMenuItem.Name = "загрузитьИзGoogleTableToolStripMenuItem";
            загрузитьИзGoogleTableToolStripMenuItem.Size = new Size(214, 22);
            загрузитьИзGoogleTableToolStripMenuItem.Text = "Загрузить из Google Table";
            загрузитьИзGoogleTableToolStripMenuItem.Click += new System.EventHandler(this.загрузитьИзGoogleTableToolStripMenuItem_Click); // <-- ДОБАВЛЕНО
            // 
            // сгенерироватьДанныеToolStripMenuItem
            // 
            сгенерироватьДанныеToolStripMenuItem.Name = "сгенерироватьДанныеToolStripMenuItem";
            сгенерироватьДанныеToolStripMenuItem.Size = new Size(214, 22);
            сгенерироватьДанныеToolStripMenuItem.Text = "Сгенерировать данные";
            сгенерироватьДанныеToolStripMenuItem.Click += new System.EventHandler(this.сгенерироватьДанныеToolStripMenuItem_Click); // <-- ДОБАВЛЕНО
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(877, 535);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            Controls.Add(pictureBox1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "МНК Аппроксимация";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private PictureBox pictureBox1;
        private DataGridView dataGridView1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem крутаяМенюшкаToolStripMenuItem;
        private ToolStripMenuItem рассчитатьToolStripMenuItem;
        private ToolStripMenuItem очиститьToolStripMenuItem;
        private ToolStripMenuItem загрузитьИзExcelToolStripMenuItem;
        private ToolStripMenuItem загрузитьИзGoogleTableToolStripMenuItem;
        private ToolStripMenuItem сгенерироватьДанныеToolStripMenuItem;
    }
}