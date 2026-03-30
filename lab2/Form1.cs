namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int Factorial(int n)
        {
            if (n == 0)
                return 1;
            return n * Factorial(n - 1);
        }
        public int SumArray(int[] arr, int index)
        {
            if (index == arr.Length)
                return 0;

            return arr[index] + SumArray(arr, index + 1);
        }
        public int Fibonacci(int n)
        {
            if (n <= 1)
                return n;

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }
        public int Power(int x, int n)
        {
            if (n == 0)
                return 1;

            return x * Power(x, n - 1);
        }
        private void btnFactorial_Click(object sender, EventArgs e)
        {
            int num = int.Parse(txtNumber.Text);
            int result = Factorial(num);

            lblResult.Text = "Result: " + result.ToString();
        }

        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            string input = txtArrayInput.Text;
            string[] parts = input.Split(',');

            int[] numbers = Array.ConvertAll(parts, int.Parse);

            int sum = SumArray(numbers, 0);

            lblSumResult.Text = "Sum: " + sum.ToString();
        }

        private void btnFibonacci_Click(object sender, EventArgs e)
        {
            int num = int.Parse(txtFibonacci.Text);
            int result = Fibonacci(num);

            lblFibonacciResult.Text = "Result: " + result.ToString();
        }

        private void btnPower_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtBase.Text);
            int n = int.Parse(txtExponent.Text);

            int result = Power(x, n);

            lblPowerResult.Text = "Result: " + result.ToString();
        }
    }
}
