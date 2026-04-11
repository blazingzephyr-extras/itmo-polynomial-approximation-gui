using System.Globalization;
using System.Text;
using ScottPlot;
using SkiaSharp.Views.Desktop;

namespace ITMO;

public partial class MainForm : Form
{
    private int n = 1;
    private int m = 0;
    private double[] x = [];
    private double[] y = [];

    public MainForm()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        InitializeComponent();
        plot.Plot.XLabel("x");
        plot.Plot.YLabel("y");
        plot.Plot.ShowAxesAndGrid();
    }

    private void ValidationHook(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        e.Control.KeyPress += new KeyPressEventHandler(DataGridValidation!);
    }

    private void DataGridValidation(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '-')
        {
            e.Handled = true;
        }
    }

    private void PolynomialPowerChanged(object sender, EventArgs e)
    {
        n = (int)polynomialPower.Value;
        RefreshPolynome();
    }

    private void RowsRefreshed()
    {
        x = new double[series.RowCount - 1];
        y = new double[series.RowCount - 1];
        m = series.RowCount - 1;

        for (int i = 0; i < series.RowCount - 1; i++)
        {
            if (!double.TryParse(series[0, i].Value as string, out double x_i)) return;
            x[i] = x_i;

            if (!double.TryParse(series[1, i].Value as string, out double y_i)) return;
            y[i] = y_i;
        }

        RefreshPolynome();
    }

    private void RefreshPolynome()
    {
        plot.Plot.Clear();
        if (m == 0 || m <= n)
        {
            plot.Plot.Title(string.Empty);
            plot.Refresh();
            return;
        }

        double s(int k)
        {
            double sum = 0;
            for (int i = 0; i < m; i++)
                sum += Math.Pow(x[i], k);
            return sum;
        }

        double[,] S = new double[n + 1, n + 1];
        for (int i = 0; i < n + 1; i++)
        {
            for (int j = 0; j < n + 1; j++)
            {
                S[i, j] = s(i + j);
            }
        }

        StringBuilder builder = new StringBuilder();
        AppendRtf(builder);

        builder.AppendLine(@"Матрица \cf5S\cf0:");
        builder.AppendLine(@"\par");
        builder.AppendLine(S.Print());

        double det = S.DetTri();
        builder.AppendLine(@"\par");
        builder.AppendLine(@$"Определитель матрицы \cf5det S\cf0  = {det}");
        if (det == 0) return;

        double t(int k)
        {
            double sum = 0;
            for (int i = 0; i < m; i++)
                sum += Math.Pow(x[i], k) * y[i];
            return sum;
        }

        double[] T = new double[n + 1];
        for (int i = 0; i < n + 1; i++)
        {
            T[i] = t(i);
        }

        builder.AppendLine(@"\par");
        builder.AppendLine(@"\par");
        builder.AppendLine(@$"Строка \cf5T\cf0  = ( {String.Join(" ", T)} )");
        builder.AppendLine(@"\par");
        builder.AppendLine(@"\par");
        builder.AppendLine(@$"Найденные коэффициенты \cf5a\cf0:");

        double[] coeff = S.SolveLinearSystemFor(T);
        for (int i = 0; i < coeff.Length; i++)
        {
            builder.AppendLine(@"\par");
            builder.AppendLine(@$"\cf5a\cf0\sub {i}\nosupersub  = {coeff[i]}");
        }

        builder.AppendLine(@"\par");
        builder.AppendLine(@"\par");
        builder.AppendLine(@$"Найденные коэффициенты \cf5a\cf0  с округлением:");
        for (int i = 0; i < coeff.Length; i++)
        {
            double c = double.Round(coeff[i], 3);
            builder.AppendLine(@"\par");
            builder.AppendLine(@$"\cf5a\cf0\sub {i}\nosupersub  = {c}");
        }

        builder.AppendLine(@"\par");
        builder.AppendLine(@"\par");

        double sigma = 0;
        for (int j = 0; j < m; j++)
        {
            double Px = 0;
            for (int p = 0; p < coeff.Length; p++)
            {
                Px += coeff[p] * Math.Pow(x[j], p);
            }

            sigma += Math.Pow(Px - y[j], 2);
        }

        builder.AppendLine(@$"Среднеквадратичное отклонение Sigma\sub j=1\nosupersub\super m\nosupersub  " +
            @$"(P(x\sub j\nosupersub ) - y\sub j\nosupersub )\super 2\nosupersub  = {sigma}");

        builder.AppendLine(@"}");
        textBox.Rtf = builder.ToString();

        CreatePlot(coeff);
    }

    private void CreatePlot(double[] coeff)
    {
        double[] xs = Generate.Consecutive(1000, 0.1, -50);
        double[] ys = new double[xs.Length];

        for (int i = 0; i < xs.Length; i++)
        {
            ys[i] = 0;
            for (int p = 0; p < coeff.Length; p++)
            {
                if (coeff[p] == 0) continue;
                ys[i] += coeff[p] * Math.Pow(xs[i], p);
            }
        }

        plot.Plot.Add.Scatter(xs, ys);
        plot.Plot.Add.ScatterPoints(x, y, ScottPlot.Color.FromColor(System.Drawing.Color.Red)).MarkerSize *= 2.0f;
        plot.Plot.Title($"Полином степени {n}, составленный по {m} точкам");
        RenderImage(coeff);
        plot.Refresh();
    }

    private void RenderImage(double[] coeff)
    {
        StringBuilder builder = new StringBuilder();
        AppendRtf(builder);

        for (int p = coeff.Length - 1, prev = 0; p > -1; p--)
        {
            double c = Math.Round(coeff[p], 2);
            if (c == 0) continue;
            if (prev > 0) builder.Append(" + ");
            if (c != 1) builder.Append($"{c}");
            builder.Append('x');
            if (p != 1) builder.Append(@$"\super {p}\nosupersub ");
            prev++;
        }

        builder.AppendLine(@"}");

        int width = 350;
        int height = 35;

        using Bitmap bmp = new Bitmap(width, height);
        using (RichTextBox rtb = new RichTextBox())
        {
            rtb.Rtf = builder.ToString();
            rtb.Width = width;
            rtb.Height = height;
            rtb.DrawToBitmap(bmp, new Rectangle(0, 0, width, height));
        }

        plot.Plot.Add.ImageMarker(new Coordinates(-3, -3), new ScottPlot.Image(bmp.ToSKBitmap()));
    }

    private static void AppendRtf(StringBuilder builder)
    {
        builder.AppendLine(@"{\rtf1\ansi\deff0{\fonttbl{\f0 Arial;}}");
        builder.AppendLine(@"\f0\fs20");
        builder.AppendLine(@"{\colortbl;");
        builder.AppendLine(@"\red0\green0\blue0;");
        builder.AppendLine(@"\red255\green0\blue0;");
        builder.AppendLine(@"\red0\green255\blue0;");
        builder.AppendLine(@"\red0\green0\blue255;");
        builder.AppendLine(@"\red215\green110\blue0;}");
    }
}
