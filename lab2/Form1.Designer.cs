namespace lab2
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
            txtNumber = new TextBox();
            btnFactorial = new Button();
            lblResult = new Label();
            txtArrayInput = new TextBox();
            btnCalculateSum = new Button();
            lblSumResult = new Label();
            txtFibonacci = new TextBox();
            btnFibonacci = new Button();
            lblFibonacciResult = new Label();
            txtBase = new TextBox();
            btnPower = new Button();
            lblPowerResult = new Label();
            txtExponent = new TextBox();
            SuspendLayout();
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(207, 42);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(100, 23);
            txtNumber.TabIndex = 0;
            // 
            // btnFactorial
            // 
            btnFactorial.Location = new Point(220, 84);
            btnFactorial.Name = "btnFactorial";
            btnFactorial.Size = new Size(75, 23);
            btnFactorial.TabIndex = 1;
            btnFactorial.Text = "Calculate";
            btnFactorial.UseVisualStyleBackColor = true;
            btnFactorial.Click += btnFactorial_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(237, 123);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(45, 15);
            lblResult.TabIndex = 2;
            lblResult.Text = "Result: ";
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(390, 42);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(100, 23);
            txtArrayInput.TabIndex = 3;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(390, 84);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(100, 23);
            btnCalculateSum.TabIndex = 4;
            btnCalculateSum.Text = "Calculate Sum";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(418, 123);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(37, 15);
            lblSumResult.TabIndex = 5;
            lblSumResult.Text = "Sum: ";
            // 
            // txtFibonacci
            // 
            txtFibonacci.Location = new Point(207, 175);
            txtFibonacci.Name = "txtFibonacci";
            txtFibonacci.Size = new Size(100, 23);
            txtFibonacci.TabIndex = 6;
            // 
            // btnFibonacci
            // 
            btnFibonacci.Location = new Point(220, 216);
            btnFibonacci.Name = "btnFibonacci";
            btnFibonacci.Size = new Size(75, 23);
            btnFibonacci.TabIndex = 7;
            btnFibonacci.Text = "Fibonacci";
            btnFibonacci.UseVisualStyleBackColor = true;
            btnFibonacci.Click += btnFibonacci_Click;
            // 
            // lblFibonacciResult
            // 
            lblFibonacciResult.AutoSize = true;
            lblFibonacciResult.Location = new Point(237, 252);
            lblFibonacciResult.Name = "lblFibonacciResult";
            lblFibonacciResult.Size = new Size(45, 15);
            lblFibonacciResult.TabIndex = 8;
            lblFibonacciResult.Text = "Result: ";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(390, 175);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(100, 23);
            txtBase.TabIndex = 9;
            // 
            // btnPower
            // 
            btnPower.Location = new Point(450, 216);
            btnPower.Name = "btnPower";
            btnPower.Size = new Size(75, 23);
            btnPower.TabIndex = 10;
            btnPower.Text = "Power";
            btnPower.UseVisualStyleBackColor = true;
            btnPower.Click += btnPower_Click;
            // 
            // lblPowerResult
            // 
            lblPowerResult.AutoSize = true;
            lblPowerResult.Location = new Point(465, 252);
            lblPowerResult.Name = "lblPowerResult";
            lblPowerResult.Size = new Size(45, 15);
            lblPowerResult.TabIndex = 11;
            lblPowerResult.Text = "Result: ";
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(496, 175);
            txtExponent.Name = "txtExponent";
            txtExponent.Size = new Size(100, 23);
            txtExponent.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtExponent);
            Controls.Add(lblPowerResult);
            Controls.Add(btnPower);
            Controls.Add(txtBase);
            Controls.Add(lblFibonacciResult);
            Controls.Add(btnFibonacci);
            Controls.Add(txtFibonacci);
            Controls.Add(lblSumResult);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtArrayInput);
            Controls.Add(lblResult);
            Controls.Add(btnFactorial);
            Controls.Add(txtNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumber;
        private Button btnFactorial;
        private Label lblResult;
        private TextBox txtArrayInput;
        private Button btnCalculateSum;
        private Label lblSumResult;
        private TextBox txtFibonacci;
        private Button btnFibonacci;
        private Label lblFibonacciResult;
        private TextBox txtBase;
        private Button btnPower;
        private Label lblPowerResult;
        private TextBox txtExponent;
    }
}
