using System.Drawing.Drawing2D;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Interpolation
{
    public partial class Form1 : Form
    {
        bool IsRunning = false;
        bool IsViewingInterpolation
        {
            get; set
            {
                dataGridView1.ReadOnly = value;
                button2.Enabled = value;
                button3.Enabled = !value;
                button6.Enabled = !value;
                button1.Text = value ? "Завершить работу с многочленом Лагранжа" : "Вычислить интерполяционный многочлен Лагранжа";
                label5.Text = "";
                label7.Text = "";
                field = value;
            }
        } = false;

        const double a = 3;
        const double b = 6;
        double[] x_array = [];
        double[] y_array = [];
        double[] node_x_array = [];
        double[] node_y_array = [];
        double[] interp_y_array = [];

        Func<double, int, double> basis_l;

        double[][] scoord_array = [];
        int s_args_len = 0;
        const int SPLINE_POINTS = 250;

        Func<double, double> spline_func;

        Random rand = new();

        double LagrangeFunction(double x)
        {
            double res = 0;
            for (int i = 0; i < node_y_array.Length; i++)
            {
                res += node_y_array[i] * basis_l.Invoke(x, i);
            }
            return res;
        }

        double InterpFunction(double x) => Math.Cos(x + Math.Exp(Math.Cos(x)));

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!IsViewingInterpolation)
            {
                IsViewingInterpolation = !IsViewingInterpolation;
                x_array = new double[50];
                y_array = new double[50];
                for (int i = 0; i < 50; i++)
                {
                    x_array[i] = Math.Round(a + (b - a) / (50 - 1) * i, 8);
                    y_array[i] = InterpFunction(x_array[i]);
                }
                chart1.Series[0].Points.DataBindXY(x_array, y_array);
                int n = (int)NumInterpNodes.Value;
                node_x_array = new double[n];
                node_y_array = new double[n];
                interp_y_array = new double[n];
                for (int i = 0; i < n; i++)
                {
                    node_x_array[i] = Math.Round(a + (b - a) / (n - 1) * i, 8);
                    node_y_array[i] = InterpFunction(node_x_array[i]);
                }
                GridUpdateI();
                basis_l = (x, iter) =>
                {
                    double mult = 1;
                    for (int j = 0; j < n; j++)
                    {
                        if (iter == j) continue;
                        mult *= (x - node_x_array[j]) / (node_x_array[iter] - node_x_array[j]);
                    }
                    return mult;
                };
                for (int i = 0; i < n; i++)
                {
                    interp_y_array[i] = LagrangeFunction(node_x_array[i]);
                }
                chart1.Series[1].Points.DataBindXY(node_x_array, interp_y_array);
                chart1.ChartAreas[0].AxisX.Minimum = a;
                chart1.ChartAreas[0].AxisX.Maximum = b;
            }
            else
            {
                chart1.Series[0].Points.Clear();
                chart1.Series[1].Points.Clear();
                IsViewingInterpolation = !IsViewingInterpolation;
                GridReset();
            }

        }

        void GridReset()
        {
            dataGridView1.RowCount = 2;
            dataGridView1.ColumnCount = 1;
            dataGridView1.Rows[0].Cells[0].Value = "x";
            dataGridView1.Rows[1].Cells[0].Value = "y";
        }

        void GridUpdateI()
        {
            dataGridView1.ColumnCount = node_x_array.Length + 1;
            for (int i = 0; i < node_x_array.Length; i++)
            {
                dataGridView1.Rows[0].Cells[i + 1].Value = node_x_array[i];
                dataGridView1.Rows[1].Cells[i + 1].Value = node_y_array[i];
            }
        }

        private void APINCut(double[,] A_matrix, double[] B_matrix, int matrix_size)
        {
            for (int i = 0; i < matrix_size; i++)
            {
                //0
                SwapForMax(i, A_matrix, B_matrix);
                if (A_matrix[i, i] != 0)
                {
                    //1
                    double d = A_matrix[i, i];
                    //2
                    B_matrix[i] /= d;
                    for (int j = i; j < matrix_size; j++)
                    {
                        A_matrix[i, j] /= d;
                    }
                    //3
                    for (int k = 0; k < matrix_size; k++)
                    {
                        if (k == i) continue;
                        double r = A_matrix[k, i];
                        B_matrix[k] -= B_matrix[i] * r;
                        for (int j = i; j < matrix_size; j++)
                        {
                            A_matrix[k, j] -= A_matrix[i, j] * r;
                        }
                    }
                }
                for (int k = 0; k < matrix_size; k++)
                {
                    //4
                    if (k == i) continue;
                    double sum = 0;
                    for (int q = 0; q < matrix_size; q++)
                    {
                        sum += Math.Abs(A_matrix[k, q]);
                    }
                    if (sum == 0 && B_matrix[k] != 0)
                    {
                        throw new Exception("Система не имеет решений");
                    }
                    //примечание
                    if (sum == 0 && B_matrix[k] == 0)
                    {
                        throw new Exception("Система имеет бесконечное количество решений");
                    }
                }
            }
        }
        private void SwapForMax(int i, double[,] A_matrix, double[] B_matrix)
        {
            int max_index = i;
            double max = 0;
            for (int j = i; j < B_matrix.Length; j++)
            {
                if (Math.Abs(A_matrix[j, i]) > max)
                {
                    max_index = j;
                    max = Math.Abs(A_matrix[j, i]);
                }
            }
            SwapBoth(i, max_index, A_matrix, B_matrix);
        }
        private void SwapBoth(int i1, int i2, double[,] A_matrix, double[] B_matrix)
        {
            if (i1 < 0 || i2 < 0 || i1 > B_matrix.Length || i2 > B_matrix.Length) { MessageBox.Show("failedswap"); return; }
            if (i1 == i2) return;
            for (int i = 0; i < B_matrix.Length; i++)
            {
                (A_matrix[i1, i], A_matrix[i2, i]) = (A_matrix[i2, i], A_matrix[i1, i]);
            }
            (B_matrix[i1], B_matrix[i2]) = (B_matrix[i2], B_matrix[i1]);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GridReset();
            numericUpDown2.Minimum = (decimal)a;
            numericUpDown2.Maximum = (decimal)b;
            label5.Text = "";
            label7.Text = "";
            IsRunning = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double y = InterpFunction((double)numericUpDown2.Value);
            double yi = LagrangeFunction((double)numericUpDown2.Value);
            label5.Text = yi.ToString();
            label7.Text = (Math.Abs(yi - y) / Math.Abs(y) * 100).ToString() + "%";
        }

        void GridUpdateS()
        {
            dataGridView1.ColumnCount = s_args_len + 1;
            for (int i = 0; i < s_args_len; i++)
            {
                dataGridView1.Rows[0].Cells[i + 1].Value = scoord_array[i][0];
                dataGridView1.Rows[1].Cells[i + 1].Value = scoord_array[i][1];
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (s_args_len == 0) button4.Enabled = true;
            if (s_args_len == 49) button3.Enabled = false;
            if (s_args_len == 1) button5.Enabled = true;
            s_args_len++;
            scoord_array = [.. scoord_array, [0, 0]];
            GridUpdateS();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (s_args_len == 1) button4.Enabled = false;
            if (s_args_len == 50) button3.Enabled = true;
            if (s_args_len == 2) button5.Enabled = false;
            s_args_len--;
            scoord_array = scoord_array[..^1];
            GridUpdateS();
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsViewingInterpolation && IsRunning)
            {
                if (!Double.TryParse(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString(), out double val) && e.ColumnIndex != 0)
                {
                    dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                }
                else
                {
                    if (e.ColumnIndex != 0) dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = val;
                    scoord_array[e.ColumnIndex - 1][e.RowIndex] = val;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int n = s_args_len - 1;
            double[] coefA = new double[n];
            double[] coefB = new double[n];
            double[] coefC = new double[n + 1];
            double[] coefD = new double[n];
            scoord_array.Sort((c1, c2) => c1[0] < c2[0] ? -1 : (c1[0] == c2[0] ? 0 : 1));
            double[] h = new double[n];
            for (int i = 0; i < n; i++)
            {
                h[i] = scoord_array[i + 1][0] - scoord_array[i][0];
            }
            double[,] a_m = new double[n + 1, n + 1];
            double[] b_m = new double[n + 1];
            a_m[0, 0] = 1;
            a_m[n, n] = 1;
            for (int i = 1; i < n; i++)
            {
                a_m[i, i - 1] = h[i - 1];
                a_m[i, i] = 2 * (h[i - 1] + h[i]);
                a_m[i, i + 1] = h[i];
                b_m[i] = 3 * (((scoord_array[i + 1][1] - scoord_array[i][1]) / h[i]) - (scoord_array[i][1] - scoord_array[i - 1][1]) / h[i - 1]);
            }
            APINCut(a_m, b_m, n + 1);
            coefC = (double[])b_m.Clone();
            for (int i = 0; i < n; i++)
            {
                coefA[i] = scoord_array[i][1];
            }
            for (int i = 0; i < n; i++)
            {
                coefB[i] = (scoord_array[i + 1][1] - scoord_array[i][1]) / h[i] - h[i] * (coefC[i + 1] + 2 * coefC[i]) / 3;
                coefD[i] = (coefC[i + 1] - coefC[i]) / (3 * h[i]);
            }
            spline_func = (x) =>
            {
                int iter = 0;
                while (x > scoord_array[iter + 1][0] && iter + 1 < s_args_len) iter++;
                return coefA[iter] + coefB[iter] * (x - scoord_array[iter][0]) +
            coefC[iter] * Math.Pow(x - scoord_array[iter][0], 2) + coefD[iter] * Math.Pow(x - scoord_array[iter][0], 3);
            };
            double[] sx_array = new double[SPLINE_POINTS];
            double[] sy_array = new double[SPLINE_POINTS];
            double smin = scoord_array[0][0];
            double smax = scoord_array[s_args_len - 1][0];
            for (int i = 0; i < SPLINE_POINTS; i++)
            {
                sx_array[i] = smin + (smax - smin) / (SPLINE_POINTS - 1) * i;
                if (i == SPLINE_POINTS - 1) sx_array[i] = smax;
                sy_array[i] = spline_func(sx_array[i]);
            }
            GridUpdateS();
            chart1.Series[0].Points.DataBindXY(sx_array, sy_array);
            chart1.ChartAreas[0].AxisX.Minimum = smin;
            chart1.ChartAreas[0].AxisX.Maximum = smax;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            s_args_len = rand.Next(2, 15);
            scoord_array = new double[s_args_len][];
            button4.Enabled = true;
            button5.Enabled = true;
            for(int i = 0; i<s_args_len; i++)
            {
                scoord_array[i] = [rand.Next() * rand.NextDouble(), rand.Next() * rand.NextDouble()];
            }
            GridUpdateS();
        }
    }
}
    