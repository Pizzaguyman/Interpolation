namespace Interpolation
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dataGridView1 = new DataGridView();
            NumInterpNodes = new NumericUpDown();
            button1 = new Button();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            numericUpDown2 = new NumericUpDown();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button6 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumInterpNodes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.Location = new Point(12, 67);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(1021, 62);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // NumInterpNodes
            // 
            NumInterpNodes.Location = new Point(172, 28);
            NumInterpNodes.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            NumInterpNodes.Name = "NumInterpNodes";
            NumInterpNodes.Size = new Size(120, 23);
            NumInterpNodes.TabIndex = 2;
            NumInterpNodes.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // button1
            // 
            button1.Location = new Point(325, 12);
            button1.Name = "button1";
            button1.Size = new Size(196, 39);
            button1.TabIndex = 3;
            button1.Text = "Вычислить интерполяционный многочлен Лагранжа";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // chart1
            // 
            chartArea1.AxisX.Maximum = 6D;
            chartArea1.AxisX.Minimum = 3D;
            chartArea1.AxisX.Title = "X";
            chartArea1.AxisY.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisY.TextOrientation = System.Windows.Forms.DataVisualization.Charting.TextOrientation.Horizontal;
            chartArea1.AxisY.Title = "Y";
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            chart1.Location = new Point(12, 161);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Name = "Series1";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Name = "Series2";
            chart1.Series.Add(series1);
            chart1.Series.Add(series2);
            chart1.Size = new Size(1010, 359);
            chart1.TabIndex = 5;
            chart1.Text = "chart1";
            // 
            // numericUpDown2
            // 
            numericUpDown2.DecimalPlaces = 5;
            numericUpDown2.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDown2.Location = new Point(20, 554);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(120, 23);
            numericUpDown2.TabIndex = 6;
            // 
            // button2
            // 
            button2.Enabled = false;
            button2.Location = new Point(160, 526);
            button2.Name = "button2";
            button2.Size = new Size(193, 58);
            button2.TabIndex = 7;
            button2.Text = "Вычислить значение многочлена Лагранжа и сравнить с исходной функцией";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(553, 12);
            button3.Name = "button3";
            button3.Size = new Size(84, 39);
            button3.TabIndex = 8;
            button3.Text = "Добавить координату";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Enabled = false;
            button4.Location = new Point(643, 12);
            button4.Name = "button4";
            button4.Size = new Size(86, 39);
            button4.TabIndex = 9;
            button4.Text = "Убрать координату";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Enabled = false;
            button5.Location = new Point(735, 12);
            button5.Name = "button5";
            button5.Size = new Size(144, 39);
            button5.TabIndex = 10;
            button5.Text = "Построить график кубического сплайна";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(160, 8);
            label1.Name = "label1";
            label1.Size = new Size(159, 15);
            label1.TabIndex = 11;
            label1.Text = "Число узлов интерполяции";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 30);
            label2.Name = "label2";
            label2.Size = new Size(140, 15);
            label2.TabIndex = 12;
            label2.Text = "Функция cos(x + e^cosx)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(377, 531);
            label3.Name = "label3";
            label3.Size = new Size(17, 15);
            label3.TabIndex = 13;
            label3.Text = "Y:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 531);
            label4.Name = "label4";
            label4.Size = new Size(17, 15);
            label4.TabIndex = 14;
            label4.Text = "X:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(400, 531);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 15;
            label5.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(377, 562);
            label6.Name = "label6";
            label6.Size = new Size(171, 15);
            label6.TabIndex = 16;
            label6.Text = "Относительная погрешность:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(554, 562);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 17;
            label7.Text = "label7";
            // 
            // button6
            // 
            button6.Location = new Point(885, 12);
            button6.Name = "button6";
            button6.Size = new Size(137, 39);
            button6.TabIndex = 18;
            button6.Text = "Создать случайный список координат";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 604);
            Controls.Add(button6);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(numericUpDown2);
            Controls.Add(chart1);
            Controls.Add(button1);
            Controls.Add(NumInterpNodes);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Интерполяция и сплайны";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumInterpNodes).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private NumericUpDown NumInterpNodes;
        private Button button1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private NumericUpDown numericUpDown2;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button6;
    }
}
