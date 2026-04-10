namespace ITMO
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            plot = new ScottPlot.WinForms.FormsPlot();
            series = new DataGridView();
            X = new DataGridViewTextBoxColumn();
            Y = new DataGridViewTextBoxColumn();
            polynomialPowerLabel = new Label();
            seriesLabel = new Label();
            polynomialPower = new NumericUpDown();
            textBox = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)series).BeginInit();
            ((System.ComponentModel.ISupportInitialize)polynomialPower).BeginInit();
            SuspendLayout();
            // 
            // plot
            // 
            plot.Location = new Point(12, 12);
            plot.Name = "plot";
            plot.Size = new Size(625, 530);
            plot.TabIndex = 0;
            // 
            // series
            // 
            series.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            series.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            series.Columns.AddRange(new DataGridViewColumn[] { X, Y });
            series.Location = new Point(643, 138);
            series.Name = "series";
            series.RowHeadersWidth = 62;
            series.Size = new Size(360, 404);
            series.TabIndex = 1;
            series.CellValueChanged += Series_CellValueChanged;
            series.EditingControlShowing += ValidationHook;
            series.RowsRemoved += Series_RowsRemoved;
            // 
            // X
            // 
            X.HeaderText = "X";
            X.MinimumWidth = 8;
            X.Name = "X";
            // 
            // Y
            // 
            Y.HeaderText = "Y";
            Y.MinimumWidth = 8;
            Y.Name = "Y";
            // 
            // polynomialPowerLabel
            // 
            polynomialPowerLabel.AutoSize = true;
            polynomialPowerLabel.Location = new Point(643, 12);
            polynomialPowerLabel.Name = "polynomialPowerLabel";
            polynomialPowerLabel.Size = new Size(165, 25);
            polynomialPowerLabel.TabIndex = 2;
            polynomialPowerLabel.Text = "Степень полинома";
            // 
            // seriesLabel
            // 
            seriesLabel.AutoSize = true;
            seriesLabel.Location = new Point(643, 100);
            seriesLabel.Name = "seriesLabel";
            seriesLabel.Size = new Size(209, 25);
            seriesLabel.TabIndex = 3;
            seriesLabel.Text = "Ряд измерений величин";
            // 
            // polynomialPower
            // 
            polynomialPower.Location = new Point(643, 50);
            polynomialPower.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            polynomialPower.Name = "polynomialPower";
            polynomialPower.Size = new Size(180, 31);
            polynomialPower.TabIndex = 4;
            polynomialPower.Value = new decimal(new int[] { 1, 0, 0, 0 });
            polynomialPower.ValueChanged += PolynomialPowerChanged;
            // 
            // textBox
            // 
            textBox.Location = new Point(1019, 12);
            textBox.Name = "textBox";
            textBox.ReadOnly = true;
            textBox.Size = new Size(657, 530);
            textBox.TabIndex = 5;
            textBox.Text = "";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1688, 560);
            Controls.Add(textBox);
            Controls.Add(polynomialPower);
            Controls.Add(seriesLabel);
            Controls.Add(polynomialPowerLabel);
            Controls.Add(series);
            Controls.Add(plot);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Полиномиальная аппроксимация методом наименьших квадратов";
            ((System.ComponentModel.ISupportInitialize)series).EndInit();
            ((System.ComponentModel.ISupportInitialize)polynomialPower).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Series_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            RowsRefreshed();
        }

        private void Series_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            RowsRefreshed();
        }

        #endregion

        private ScottPlot.WinForms.FormsPlot plot;
        private DataGridView series;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn Y;
        private Label polynomialPowerLabel;
        private Label seriesLabel;
        private NumericUpDown polynomialPower;
        private RichTextBox textBox;
    }
}
