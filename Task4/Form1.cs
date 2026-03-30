namespace Task4
{
    public partial class Form1 : Form
    {
        public class Sorter
        {
            public int[] SortNumbers(int[] numbers)
            {
                Array.Sort(numbers);
                return numbers;
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 5, 2, 4 };

            Sorter sorter = new Sorter();
            int[] sortedNumbers = sorter.SortNumbers(numbers);

            listBoxResults.DataSource = sortedNumbers;

        }
    }
}
