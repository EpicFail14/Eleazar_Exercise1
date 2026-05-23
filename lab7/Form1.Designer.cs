namespace lab7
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
            txtSearch = new TextBox();
            btnFetchBooks = new Button();
            progressBar1 = new ProgressBar();
            btnSearch = new Button();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            btnShowBooks = new Button();
            btnAddBook = new Button();
            listBoxBooks = new ListBox();
            txtBookID = new TextBox();
            label3 = new Label();
            txtBookTitle = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtAuthorName = new TextBox();
            lblPageNumber = new Label();
            btnPreviousPage = new Button();
            btnNextPage = new Button();
            btnExportBooks = new Button();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(375, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Book Title...";
            txtSearch.Size = new Size(550, 38);
            txtSearch.TabIndex = 41;
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(62, 518);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(215, 40);
            btnFetchBooks.TabIndex = 40;
            btnFetchBooks.Text = "Fetch Books";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(375, 598);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(775, 40);
            progressBar1.TabIndex = 39;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(935, 21);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(215, 40);
            btnSearch.TabIndex = 38;
            btnSearch.Text = "Search Book";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(62, 462);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(215, 40);
            btnDeleteBook.TabIndex = 37;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(62, 406);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(215, 40);
            btnUpdateBook.TabIndex = 36;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(62, 349);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(215, 40);
            btnShowBooks.TabIndex = 35;
            btnShowBooks.Text = "Show Books";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(62, 292);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(215, 40);
            btnAddBook.TabIndex = 34;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.Location = new Point(375, 76);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(775, 469);
            listBoxBooks.TabIndex = 33;
            listBoxBooks.SelectedIndexChanged += listBoxBooks_SelectedIndexChanged;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(12, 235);
            txtBookID.Name = "txtBookID";
            txtBookID.PlaceholderText = "Enter Book ID...";
            txtBookID.Size = new Size(337, 38);
            txtBookID.TabIndex = 32;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 201);
            label3.Name = "label3";
            label3.Size = new Size(92, 31);
            label3.TabIndex = 31;
            label3.Text = "Book ID";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(12, 146);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.PlaceholderText = "Enter Book Title...";
            txtBookTitle.Size = new Size(337, 38);
            txtBookTitle.TabIndex = 30;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 112);
            label2.Name = "label2";
            label2.Size = new Size(114, 31);
            label2.TabIndex = 29;
            label2.Text = "Book Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(151, 31);
            label1.TabIndex = 28;
            label1.Text = "Author Name";
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(12, 55);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.PlaceholderText = "Enter Author Name...";
            txtAuthorName.Size = new Size(337, 38);
            txtAuthorName.TabIndex = 27;
            // 
            // lblPageNumber
            // 
            lblPageNumber.AutoSize = true;
            lblPageNumber.Location = new Point(375, 548);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(82, 31);
            lblPageNumber.TabIndex = 42;
            lblPageNumber.Text = "Page 1";
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Location = new Point(920, 552);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new Size(112, 40);
            btnPreviousPage.TabIndex = 43;
            btnPreviousPage.Text = "Previous";
            btnPreviousPage.UseVisualStyleBackColor = true;
            btnPreviousPage.Click += btnPreviousPage_Click;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(1038, 552);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(112, 40);
            btnNextPage.TabIndex = 44;
            btnNextPage.Text = "Next";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // btnExportBooks
            // 
            btnExportBooks.Location = new Point(62, 578);
            btnExportBooks.Name = "btnExportBooks";
            btnExportBooks.Size = new Size(215, 40);
            btnExportBooks.TabIndex = 45;
            btnExportBooks.Text = "Export Books";
            btnExportBooks.UseVisualStyleBackColor = true;
            btnExportBooks.Click += btnExportBooks_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 661);
            Controls.Add(btnExportBooks);
            Controls.Add(btnNextPage);
            Controls.Add(btnPreviousPage);
            Controls.Add(lblPageNumber);
            Controls.Add(txtSearch);
            Controls.Add(btnFetchBooks);
            Controls.Add(progressBar1);
            Controls.Add(btnSearch);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnShowBooks);
            Controls.Add(btnAddBook);
            Controls.Add(listBoxBooks);
            Controls.Add(txtBookID);
            Controls.Add(label3);
            Controls.Add(txtBookTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAuthorName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnFetchBooks;
        private ProgressBar progressBar1;
        private Button btnSearch;
        private Button btnDeleteBook;
        private Button btnUpdateBook;
        private Button btnShowBooks;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private TextBox txtBookID;
        private Label label3;
        private TextBox txtBookTitle;
        private Label label2;
        private Label label1;
        private TextBox txtAuthorName;
        private Label lblPageNumber;
        private Button btnPreviousPage;
        private Button btnNextPage;
        private Button btnExportBooks;
    }
}
