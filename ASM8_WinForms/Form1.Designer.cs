namespace ASM8_WinForms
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
        ///  Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            lblSearchTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvBooks = new DataGridView();
            lblAddTitle = new Label();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            lblImage = new Label();
            txtImage = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblCategoryId = new Label();
            txtCategoryId = new TextBox();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // lblSearchTitle
            // 
            lblSearchTitle.AutoSize = true;
            lblSearchTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSearchTitle.Location = new Point(25, 25);
            lblSearchTitle.Margin = new Padding(4, 0, 4, 0);
            lblSearchTitle.Name = "lblSearchTitle";
            lblSearchTitle.Size = new Size(196, 32);
            lblSearchTitle.TabIndex = 0;
            lblSearchTitle.Text = "TIM KIEM SACH";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(25, 76);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(75, 25);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Tu khoa";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(112, 72);
            txtSearch.Margin = new Padding(4, 4, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(274, 31);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(412, 69);
            btnSearch.Margin = new Padding(4, 4, 4, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(125, 40);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Tim kiem";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(25, 125);
            dgvBooks.Margin = new Padding(4, 4, 4, 4);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.Size = new Size(1175, 312);
            dgvBooks.TabIndex = 4;
            // 
            // lblAddTitle
            // 
            lblAddTitle.AutoSize = true;
            lblAddTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAddTitle.Location = new Point(25, 475);
            lblAddTitle.Margin = new Padding(4, 0, 4, 0);
            lblAddTitle.Name = "lblAddTitle";
            lblAddTitle.Size = new Size(152, 32);
            lblAddTitle.TabIndex = 5;
            lblAddTitle.Text = "THEM SACH";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 525);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(78, 25);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Ten sach";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(150, 521);
            txtTitle.Margin = new Padding(4, 4, 4, 4);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(312, 31);
            txtTitle.TabIndex = 7;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(25, 575);
            lblAuthor.Margin = new Padding(4, 0, 4, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(65, 25);
            lblAuthor.TabIndex = 8;
            lblAuthor.Text = "Tac gia";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(150, 571);
            txtAuthor.Margin = new Padding(4, 4, 4, 4);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(312, 31);
            txtAuthor.TabIndex = 9;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(25, 625);
            lblPrice.Margin = new Padding(4, 0, 4, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(37, 25);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Gia";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(150, 621);
            txtPrice.Margin = new Padding(4, 4, 4, 4);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(312, 31);
            txtPrice.TabIndex = 11;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(25, 675);
            lblQuantity.Margin = new Padding(4, 0, 4, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(84, 25);
            lblQuantity.TabIndex = 12;
            lblQuantity.Text = "So luong";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(150, 671);
            txtQuantity.Margin = new Padding(4, 4, 4, 4);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(312, 31);
            txtQuantity.TabIndex = 13;
            // 
            // lblImage
            // 
            lblImage.AutoSize = true;
            lblImage.Location = new Point(562, 525);
            lblImage.Margin = new Padding(4, 0, 4, 0);
            lblImage.Name = "lblImage";
            lblImage.Size = new Size(44, 25);
            lblImage.TabIndex = 14;
            lblImage.Text = "Anh";
            // 
            // txtImage
            // 
            txtImage.Location = new Point(688, 521);
            txtImage.Margin = new Padding(4, 4, 4, 4);
            txtImage.Name = "txtImage";
            txtImage.Size = new Size(312, 31);
            txtImage.TabIndex = 15;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(562, 575);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(59, 25);
            lblDescription.TabIndex = 16;
            lblDescription.Text = "Mo ta";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(688, 571);
            txtDescription.Margin = new Padding(4, 4, 4, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(312, 31);
            txtDescription.TabIndex = 17;
            // 
            // lblCategoryId
            // 
            lblCategoryId.AutoSize = true;
            lblCategoryId.Location = new Point(562, 625);
            lblCategoryId.Margin = new Padding(4, 0, 4, 0);
            lblCategoryId.Name = "lblCategoryId";
            lblCategoryId.Size = new Size(100, 25);
            lblCategoryId.TabIndex = 18;
            lblCategoryId.Text = "CategoryId";
            // 
            // txtCategoryId
            // 
            txtCategoryId.Location = new Point(688, 621);
            txtCategoryId.Margin = new Padding(4, 4, 4, 4);
            txtCategoryId.Name = "txtCategoryId";
            txtCategoryId.Size = new Size(312, 31);
            txtCategoryId.TabIndex = 19;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(688, 669);
            btnAdd.Margin = new Padding(4, 4, 4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 44);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "Them sach";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 812);
            Controls.Add(btnAdd);
            Controls.Add(txtCategoryId);
            Controls.Add(lblCategoryId);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtImage);
            Controls.Add(lblImage);
            Controls.Add(txtQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(lblAddTitle);
            Controls.Add(dgvBooks);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblSearchTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUAN LY SACH";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSearchTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvBooks;
        private Label lblAddTitle;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Label lblImage;
        private TextBox txtImage;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblCategoryId;
        private TextBox txtCategoryId;
        private Button btnAdd;
    }
}
