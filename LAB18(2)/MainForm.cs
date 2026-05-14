using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace LAB18
{
    public class MainForm : Form
    {
        private TabControl tabControl;

        private TextBox arrayInputTextBox;
        private TextBox leftBorderTextBox;
        private TextBox rightBorderTextBox;
        private Button processArrayButton;
        private TextBox arrayResultTextBox;

        private TextBox rowsTextBox;
        private TextBox columnsTextBox;
        private TextBox matrixInputTextBox;
        private Button processMatrixButton;
        private TextBox matrixResultTextBox;

        public MainForm()
        {
            InitializeInterface();
        }

        private void InitializeInterface()
        {
            Text = "Обробка масивів";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(850, 650);
            MinimumSize = new Size(800, 600);
            BackColor = Color.FromArgb(245, 247, 250);

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10);

            TabPage oneDimensionalTab = CreateOneDimensionalTab();
            TabPage twoDimensionalTab = CreateTwoDimensionalTab();

            tabControl.TabPages.Add(oneDimensionalTab);
            tabControl.TabPages.Add(twoDimensionalTab);

            Controls.Add(tabControl);
        }

        private TabPage CreateOneDimensionalTab()
        {
            TabPage tabPage = new TabPage("Одновимірний масив");
            tabPage.BackColor = Color.FromArgb(245, 247, 250);

            Label titleLabel = new Label();
            titleLabel.Text = "Обробка одновимірного масиву";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.Location = new Point(25, 20);
            titleLabel.AutoSize = true;

            Label arrayLabel = new Label();
            arrayLabel.Text = "Введіть елементи масиву через пробіл, кому або крапку з комою:";
            arrayLabel.Location = new Point(25, 70);
            arrayLabel.AutoSize = true;

            arrayInputTextBox = new TextBox();
            arrayInputTextBox.Location = new Point(25, 100);
            arrayInputTextBox.Size = new Size(760, 90);
            arrayInputTextBox.Multiline = true;
            arrayInputTextBox.ScrollBars = ScrollBars.Vertical;
            arrayInputTextBox.Font = new Font("Segoe UI", 10);

            Label intervalLabel = new Label();
            intervalLabel.Text = "Інтервал для цілої частини елементів:";
            intervalLabel.Location = new Point(25, 210);
            intervalLabel.AutoSize = true;

            Label leftLabel = new Label();
            leftLabel.Text = "Ліва межа:";
            leftLabel.Location = new Point(25, 245);
            leftLabel.AutoSize = true;

            leftBorderTextBox = new TextBox();
            leftBorderTextBox.Location = new Point(110, 240);
            leftBorderTextBox.Size = new Size(100, 30);

            Label rightLabel = new Label();
            rightLabel.Text = "Права межа:";
            rightLabel.Location = new Point(240, 245);
            rightLabel.AutoSize = true;

            rightBorderTextBox = new TextBox();
            rightBorderTextBox.Location = new Point(335, 240);
            rightBorderTextBox.Size = new Size(100, 30);

            processArrayButton = new Button();
            processArrayButton.Text = "Виконати обробку";
            processArrayButton.Location = new Point(25, 295);
            processArrayButton.Size = new Size(180, 40);
            processArrayButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            processArrayButton.Click += ProcessArrayButton_Click;

            arrayResultTextBox = new TextBox();
            arrayResultTextBox.Location = new Point(25, 360);
            arrayResultTextBox.Size = new Size(760, 190);
            arrayResultTextBox.Multiline = true;
            arrayResultTextBox.ReadOnly = true;
            arrayResultTextBox.ScrollBars = ScrollBars.Vertical;
            arrayResultTextBox.Font = new Font("Consolas", 10);

            tabPage.Controls.Add(titleLabel);
            tabPage.Controls.Add(arrayLabel);
            tabPage.Controls.Add(arrayInputTextBox);
            tabPage.Controls.Add(intervalLabel);
            tabPage.Controls.Add(leftLabel);
            tabPage.Controls.Add(leftBorderTextBox);
            tabPage.Controls.Add(rightLabel);
            tabPage.Controls.Add(rightBorderTextBox);
            tabPage.Controls.Add(processArrayButton);
            tabPage.Controls.Add(arrayResultTextBox);

            return tabPage;
        }

        private TabPage CreateTwoDimensionalTab()
        {
            TabPage tabPage = new TabPage("Двовимірний масив");
            tabPage.BackColor = Color.FromArgb(245, 247, 250);

            Label titleLabel = new Label();
            titleLabel.Text = "Обробка двовимірного масиву";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.Location = new Point(25, 20);
            titleLabel.AutoSize = true;

            Label rowsLabel = new Label();
            rowsLabel.Text = "Кількість рядків:";
            rowsLabel.Location = new Point(25, 75);
            rowsLabel.AutoSize = true;

            rowsTextBox = new TextBox();
            rowsTextBox.Location = new Point(150, 70);
            rowsTextBox.Size = new Size(100, 30);

            Label columnsLabel = new Label();
            columnsLabel.Text = "Кількість стовпців:";
            columnsLabel.Location = new Point(285, 75);
            columnsLabel.AutoSize = true;

            columnsTextBox = new TextBox();
            columnsTextBox.Location = new Point(430, 70);
            columnsTextBox.Size = new Size(100, 30);

            Label matrixLabel = new Label();
            matrixLabel.Text = "Введіть елементи матриці рядками. Елементи розділяйте пробілами, комами або крапками з комою:";
            matrixLabel.Location = new Point(25, 120);
            matrixLabel.AutoSize = true;

            matrixInputTextBox = new TextBox();
            matrixInputTextBox.Location = new Point(25, 150);
            matrixInputTextBox.Size = new Size(760, 180);
            matrixInputTextBox.Multiline = true;
            matrixInputTextBox.ScrollBars = ScrollBars.Vertical;
            matrixInputTextBox.Font = new Font("Consolas", 10);

            processMatrixButton = new Button();
            processMatrixButton.Text = "Виконати обробку";
            processMatrixButton.Location = new Point(25, 350);
            processMatrixButton.Size = new Size(180, 40);
            processMatrixButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            processMatrixButton.Click += ProcessMatrixButton_Click;

            matrixResultTextBox = new TextBox();
            matrixResultTextBox.Location = new Point(25, 410);
            matrixResultTextBox.Size = new Size(760, 140);
            matrixResultTextBox.Multiline = true;
            matrixResultTextBox.ReadOnly = true;
            matrixResultTextBox.ScrollBars = ScrollBars.Vertical;
            matrixResultTextBox.Font = new Font("Consolas", 10);

            tabPage.Controls.Add(titleLabel);
            tabPage.Controls.Add(rowsLabel);
            tabPage.Controls.Add(rowsTextBox);
            tabPage.Controls.Add(columnsLabel);
            tabPage.Controls.Add(columnsTextBox);
            tabPage.Controls.Add(matrixLabel);
            tabPage.Controls.Add(matrixInputTextBox);
            tabPage.Controls.Add(processMatrixButton);
            tabPage.Controls.Add(matrixResultTextBox);

            return tabPage;
        }

        private void ProcessArrayButton_Click(object sender, EventArgs e)
        {
            try
            {
                double[] array = ParseDoubleArray(arrayInputTextBox.Text);
                int leftBorder = ParseInteger(leftBorderTextBox.Text, "ліва межа інтервалу");
                int rightBorder = ParseInteger(rightBorderTextBox.Text, "права межа інтервалу");

                OneDimensionalResult result = ArrayProcessor.ProcessOneDimensionalArray(array, leftBorder, rightBorder);

                StringBuilder output = new StringBuilder();

                output.AppendLine("Початковий масив:");
                output.AppendLine(string.Join(" ", array));
                output.AppendLine();

                output.AppendLine("Номер максимального за модулем елемента: " + result.MaxAbsNumber);
                output.AppendLine("Значення максимального за модулем елемента: " + result.MaxAbsValue);
                output.AppendLine("Сума елементів після першого додатного елемента: " + result.SumAfterFirstPositive);
                output.AppendLine();

                output.AppendLine("Перетворений масив:");
                output.AppendLine(string.Join(" ", result.TransformedArray));

                arrayResultTextBox.Text = output.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ProcessMatrixButton_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = ParseInteger(rowsTextBox.Text, "кількість рядків");
                int columns = ParseInteger(columnsTextBox.Text, "кількість стовпців");

                if (rows < 2 || rows > 50)
                {
                    throw new ArgumentException("Кількість рядків повинна бути в діапазоні від 2 до 50.");
                }

                if (columns < 2 || columns > 50)
                {
                    throw new ArgumentException("Кількість стовпців повинна бути в діапазоні від 2 до 50.");
                }

                int[,] matrix = ParseIntegerMatrix(matrixInputTextBox.Text, rows, columns);
                TwoDimensionalResult result = ArrayProcessor.ProcessTwoDimensionalArray(matrix);

                StringBuilder output = new StringBuilder();

                output.AppendLine("Початкова матриця:");
                output.AppendLine(MatrixToString(matrix));
                output.AppendLine();

                output.AppendLine("Сума верхнього лівого і нижнього правого кутів: " + result.SumMainCorners);
                output.AppendLine("Середнє арифметичне чотирьох кутів: " + result.AverageFourCorners);

                matrixResultTextBox.Text = output.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private double[] ParseDoubleArray(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Поле масиву не може бути порожнім.");
            }

            string[] parts = text.Split(new char[] { ' ', '\n', '\r', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 1 || parts.Length > 100)
            {
                throw new ArgumentException("Кількість елементів одновимірного масиву повинна бути від 1 до 100.");
            }

            double[] array = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out array[i]) &&
                    !double.TryParse(parts[i], NumberStyles.Float, CultureInfo.CurrentCulture, out array[i]))
                {
                    throw new ArgumentException("Елемент масиву №" + (i + 1) + " має некоректний формат.");
                }
            }

            return array;
        }

        private int ParseInteger(string text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Поле \"" + fieldName + "\" не може бути порожнім.");
            }

            int value;

            if (!int.TryParse(text, out value))
            {
                throw new ArgumentException("Поле \"" + fieldName + "\" повинно містити ціле число.");
            }

            return value;
        }

        private int[,] ParseIntegerMatrix(string text, int rows, int columns)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Поле матриці не може бути порожнім.");
            }

            string[] parts = text.Split(new char[] { ' ', '\n', '\r', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != rows * columns)
            {
                throw new ArgumentException("Кількість введених елементів матриці не відповідає розміру " + rows + " x " + columns + ".");
            }

            int[,] matrix = new int[rows, columns];
            int index = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (!int.TryParse(parts[index], out matrix[i, j]))
                    {
                        throw new ArgumentException("Елемент матриці №" + (index + 1) + " має некоректний формат.");
                    }

                    index++;
                }
            }

            return matrix;
        }

        private string MatrixToString(int[,] matrix)
        {
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    builder.Append(matrix[i, j]);
                    builder.Append("\t");
                }

                builder.AppendLine();
            }

            return builder.ToString();
        }
    }
}