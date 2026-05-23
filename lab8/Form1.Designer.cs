namespace lab8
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
            btnExportBooks = new Button();
            btnNextPage = new Button();
            btnPreviousPage = new Button();
            lblPageNumber = new Label();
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
            label4 = new Label();
            txtISBN = new TextBox();
            label5 = new Label();
            txtBookDetails = new TextBox();
            btnFetchAPIBook = new Button();
            SuspendLayout();
            // 
            // btnExportBooks
            // 
            btnExportBooks.Location = new Point(935, 665);
            btnExportBooks.Name = "btnExportBooks";
            btnExportBooks.Size = new Size(215, 40);
            btnExportBooks.TabIndex = 64;
            btnExportBooks.Text = "Export Books";
            btnExportBooks.UseVisualStyleBackColor = true;
            btnExportBooks.Click += btnExportBooks_Click;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(1038, 540);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(112, 40);
            btnNextPage.TabIndex = 63;
            btnNextPage.Text = "Next";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Location = new Point(920, 540);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new Size(112, 40);
            btnPreviousPage.TabIndex = 62;
            btnPreviousPage.Text = "Previous";
            btnPreviousPage.UseVisualStyleBackColor = true;
            btnPreviousPage.Click += btnPreviousPage_Click;
            // 
            // lblPageNumber
            // 
            lblPageNumber.AutoSize = true;
            lblPageNumber.Location = new Point(375, 536);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(82, 31);
            lblPageNumber.TabIndex = 61;
            lblPageNumber.Text = "Page 1";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(375, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Book Title...";
            txtSearch.Size = new Size(550, 38);
            txtSearch.TabIndex = 60;
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(472, 665);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(215, 40);
            btnFetchBooks.TabIndex = 59;
            btnFetchBooks.Text = "Fetch Books";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(316, 586);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(834, 52);
            progressBar1.TabIndex = 58;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(935, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(215, 40);
            btnSearch.TabIndex = 57;
            btnSearch.Text = "Search Book";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(242, 665);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(215, 40);
            btnDeleteBook.TabIndex = 56;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(12, 665);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(215, 40);
            btnUpdateBook.TabIndex = 55;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(12, 619);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(215, 40);
            btnShowBooks.TabIndex = 54;
            btnShowBooks.Text = "Show Books";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(12, 573);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(215, 40);
            btnAddBook.TabIndex = 53;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.Location = new Point(375, 64);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(775, 469);
            listBoxBooks.TabIndex = 52;
            listBoxBooks.SelectedIndexChanged += listBoxBooks_SelectedIndexChanged;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(12, 223);
            txtBookID.Name = "txtBookID";
            txtBookID.PlaceholderText = "Enter Book ID...";
            txtBookID.Size = new Size(337, 38);
            txtBookID.TabIndex = 51;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 189);
            label3.Name = "label3";
            label3.Size = new Size(92, 31);
            label3.TabIndex = 50;
            label3.Text = "Book ID";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(12, 134);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.PlaceholderText = "Enter Book Title...";
            txtBookTitle.Size = new Size(337, 38);
            txtBookTitle.TabIndex = 49;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(114, 31);
            label2.TabIndex = 48;
            label2.Text = "Book Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(151, 31);
            label1.TabIndex = 47;
            label1.Text = "Author Name";
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(12, 43);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.PlaceholderText = "Enter Author Name...";
            txtAuthorName.Size = new Size(337, 38);
            txtAuthorName.TabIndex = 46;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 274);
            label4.Name = "label4";
            label4.Size = new Size(118, 31);
            label4.TabIndex = 65;
            label4.Text = "Book ISBN";
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(12, 308);
            txtISBN.Name = "txtISBN";
            txtISBN.PlaceholderText = "Enter Book ISBN...";
            txtISBN.Size = new Size(337, 38);
            txtISBN.TabIndex = 66;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 361);
            label5.Name = "label5";
            label5.Size = new Size(140, 31);
            label5.TabIndex = 67;
            label5.Text = "Book Details";
            // 
            // txtBookDetails
            // 
            txtBookDetails.Location = new Point(12, 395);
            txtBookDetails.Multiline = true;
            txtBookDetails.Name = "txtBookDetails";
            txtBookDetails.PlaceholderText = "Book Details";
            txtBookDetails.ScrollBars = ScrollBars.Vertical;
            txtBookDetails.Size = new Size(337, 172);
            txtBookDetails.TabIndex = 68;
            // 
            // btnFetchAPIBook
            // 
            btnFetchAPIBook.Location = new Point(710, 665);
            btnFetchAPIBook.Name = "btnFetchAPIBook";
            btnFetchAPIBook.Size = new Size(215, 40);
            btnFetchAPIBook.TabIndex = 69;
            btnFetchAPIBook.Text = "Fetch API Books";
            btnFetchAPIBook.UseVisualStyleBackColor = true;
            btnFetchAPIBook.Click += btnFetchAPIBook_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1172, 723);
            Controls.Add(btnFetchAPIBook);
            Controls.Add(txtBookDetails);
            Controls.Add(label5);
            Controls.Add(txtISBN);
            Controls.Add(label4);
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

        private Button btnExportBooks;
        private Button btnNextPage;
        private Button btnPreviousPage;
        private Label lblPageNumber;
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
        private Label label4;
        private TextBox txtISBN;
        private Label label5;
        private TextBox txtBookDetails;
        private Button btnFetchAPIBook;
    }
}
