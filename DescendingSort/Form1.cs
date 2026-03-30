namespace DescendingSort
{
    public partial class Form1 : Form
    {
        public class DescendingSorter
        {
            public int[] SortDescending(int[] arr)
            {
                Array.Sort(arr);
                Array.Reverse(arr);
                return arr;
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            string[] parts = input.Split(',');

            int[] numbers = Array.ConvertAll(parts, int.Parse);

            DescendingSorter sorter = new DescendingSorter();
            int[] sorted = sorter.SortDescending(numbers);

            listBoxResults.DataSource = sorted;
        }
    }
}
