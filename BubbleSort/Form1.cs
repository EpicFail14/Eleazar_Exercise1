namespace BubbleSort
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[] BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            string[] parts = input.Split(',');

            int[] numbers = Array.ConvertAll(parts, int.Parse);

            int[] sorted = BubbleSort(numbers);

            listBoxResults.DataSource = sorted;
        }
    }
}
