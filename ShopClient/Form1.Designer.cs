namespace ShopClient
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
            dataGridView1 = new DataGridView();
            buttonLoadProducts = new Button();
            buttonLoadClients = new Button();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonEdit = new Button();
            buttonExit = new Button();
            buttonSqlLoad = new Button();
            buttonSqlAdd = new Button();
            buttonSqlDelete = new Button();
            buttonSqlEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.GradientInactiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(46, 97);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(561, 297);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // buttonLoadProducts
            // 
            buttonLoadProducts.BackColor = Color.Pink;
            buttonLoadProducts.ForeColor = SystemColors.ActiveCaptionText;
            buttonLoadProducts.Location = new Point(46, 44);
            buttonLoadProducts.Name = "buttonLoadProducts";
            buttonLoadProducts.Size = new Size(191, 47);
            buttonLoadProducts.TabIndex = 1;
            buttonLoadProducts.Text = "Загрузить товары";
            buttonLoadProducts.UseVisualStyleBackColor = false;
            buttonLoadProducts.Click += buttonLoadProducts_Click;
            // 
            // buttonLoadClients
            // 
            buttonLoadClients.BackColor = Color.Pink;
            buttonLoadClients.Location = new Point(255, 46);
            buttonLoadClients.Name = "buttonLoadClients";
            buttonLoadClients.Size = new Size(179, 45);
            buttonLoadClients.TabIndex = 2;
            buttonLoadClients.Text = "Загрузить клиентов";
            buttonLoadClients.UseVisualStyleBackColor = false;
            buttonLoadClients.Click += buttonLoadClients_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.BackColor = SystemColors.Window;
            textBoxSearch.Location = new Point(461, 53);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(195, 27);
            textBoxSearch.TabIndex = 3;
            // 
            // buttonSearch
            // 
            buttonSearch.BackColor = Color.FromArgb(255, 192, 255);
            buttonSearch.Location = new Point(662, 52);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 29);
            buttonSearch.TabIndex = 5;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.ActiveCaption;
            buttonAdd.Location = new Point(613, 97);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(153, 40);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Добавить товар";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = SystemColors.ActiveCaption;
            buttonDelete.Location = new Point(613, 143);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(153, 37);
            buttonDelete.TabIndex = 7;
            buttonDelete.Text = "Удалить товар";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = SystemColors.ActiveCaption;
            buttonEdit.Location = new Point(613, 186);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(153, 38);
            buttonEdit.TabIndex = 8;
            buttonEdit.Text = "Изменить товар";
            buttonEdit.UseVisualStyleBackColor = false;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(12, 9);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(94, 29);
            buttonExit.TabIndex = 9;
            buttonExit.Text = "Выход";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // buttonSqlLoad
            // 
            buttonSqlLoad.Location = new Point(12, 409);
            buttonSqlLoad.Name = "buttonSqlLoad";
            buttonSqlLoad.Size = new Size(214, 29);
            buttonSqlLoad.TabIndex = 10;
            buttonSqlLoad.Text = "SQL Загрузить товар";
            buttonSqlLoad.UseVisualStyleBackColor = true;
            buttonSqlLoad.Click += buttonSqlLoad_Click;
            // 
            // buttonSqlAdd
            // 
            buttonSqlAdd.Location = new Point(232, 409);
            buttonSqlAdd.Name = "buttonSqlAdd";
            buttonSqlAdd.Size = new Size(207, 29);
            buttonSqlAdd.TabIndex = 11;
            buttonSqlAdd.Text = "SQL Добавить товар";
            buttonSqlAdd.UseVisualStyleBackColor = true;
            buttonSqlAdd.Click += buttonSqlAdd_Click;
            // 
            // buttonSqlDelete
            // 
            buttonSqlDelete.Location = new Point(612, 409);
            buttonSqlDelete.Name = "buttonSqlDelete";
            buttonSqlDelete.Size = new Size(129, 29);
            buttonSqlDelete.TabIndex = 12;
            buttonSqlDelete.Text = "SQL Удалить товар";
            buttonSqlDelete.UseVisualStyleBackColor = true;
            buttonSqlDelete.Click += buttonSqlDelete_Click;
            // 
            // buttonSqlEdit
            // 
            buttonSqlEdit.Location = new Point(466, 409);
            buttonSqlEdit.Name = "buttonSqlEdit";
            buttonSqlEdit.Size = new Size(141, 29);
            buttonSqlEdit.TabIndex = 13;
            buttonSqlEdit.Text = "SQL Изменить товар";
            buttonSqlEdit.UseVisualStyleBackColor = true;
            buttonSqlEdit.Click += buttonSqlEdit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonSqlEdit);
            Controls.Add(buttonSqlDelete);
            Controls.Add(buttonSqlAdd);
            Controls.Add(buttonSqlLoad);
            Controls.Add(buttonExit);
            Controls.Add(buttonEdit);
            Controls.Add(buttonDelete);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(buttonLoadClients);
            Controls.Add(buttonLoadProducts);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button buttonLoadProducts;
        private Button buttonLoadClients;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonEdit;
        private Button buttonExit;
        private Button buttonSqlLoad;
        private Button buttonSqlAdd;
        private Button buttonSqlDelete;
        private Button buttonSqlEdit;
    }
}
