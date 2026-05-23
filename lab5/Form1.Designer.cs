namespace lab5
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
            txtAuthorName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtBookTitle = new TextBox();
            label3 = new Label();
            txtBookID = new TextBox();
            listBoxBooks = new ListBox();
            btnAddBook = new Button();
            btnShowBooks = new Button();
            btnUpdateBook = new Button();
            btnDeleteBook = new Button();
            btnSearch = new Button();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(22, 71);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.PlaceholderText = "Enter Author Name...";
            txtAuthorName.Size = new Size(337, 38);
            txtAuthorName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 37);
            label1.Name = "label1";
            label1.Size = new Size(151, 31);
            label1.TabIndex = 1;
            label1.Text = "Author Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 128);
            label2.Name = "label2";
            label2.Size = new Size(114, 31);
            label2.TabIndex = 2;
            label2.Text = "Book Title";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(22, 162);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.PlaceholderText = "Enter Book Title...";
            txtBookTitle.Size = new Size(337, 38);
            txtBookTitle.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 217);
            label3.Name = "label3";
            label3.Size = new Size(92, 31);
            label3.TabIndex = 4;
            label3.Text = "Book ID";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(22, 251);
            txtBookID.Name = "txtBookID";
            txtBookID.PlaceholderText = "Enter Book ID...";
            txtBookID.Size = new Size(337, 38);
            txtBookID.TabIndex = 5;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.Location = new Point(385, 37);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(775, 469);
            listBoxBooks.TabIndex = 6;
            listBoxBooks.SelectedIndexChanged += listBoxBooks_SelectedIndexChanged;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(72, 308);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(215, 40);
            btnAddBook.TabIndex = 7;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(72, 354);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(215, 40);
            btnShowBooks.TabIndex = 8;
            btnShowBooks.Text = "Show Books";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(72, 400);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(215, 40);
            btnUpdateBook.TabIndex = 9;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(72, 446);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(215, 40);
            btnDeleteBook.TabIndex = 10;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(72, 492);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(215, 40);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search Book";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 633);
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

        private TextBox txtAuthorName;
        private Label label1;
        private Label label2;
        private TextBox txtBookTitle;
        private Label label3;
        private TextBox txtBookID;
        private ListBox listBoxBooks;
        private Button btnAddBook;
        private Button btnShowBooks;
        private Button btnUpdateBook;
        private Button btnDeleteBook;
        private Button btnSearch;
    }
}
