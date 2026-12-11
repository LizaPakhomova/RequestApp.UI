namespace RequestApp.UI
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

        private Button GetChangeStatusButton()
        {
            return changeStatusButton;
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            loadButton = new Button();
            titleTextBox = new TextBox();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            statusComboBox = new ComboBox();
            authorTextBox = new TextBox();
            descriptionTextBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            addButton = new Button();
            updateButton = new Button();
            deleteButton = new Button();
            changeStatusButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // loadButton
            // 
            loadButton.Location = new Point(40, 228);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(112, 23);
            loadButton.TabIndex = 0;
            loadButton.Text = "Обновить";
            loadButton.UseVisualStyleBackColor = true;
            loadButton.Click += loadButton_Click;
            // 
            // titleTextBox
            // 
            titleTextBox.Location = new Point(75, 37);
            titleTextBox.Name = "titleTextBox";
            titleTextBox.Size = new Size(100, 23);
            titleTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(108, 13);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 2;
            label1.Text = "Тема";
            label1.Click += label1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 288);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(900, 150);
            dataGridView1.TabIndex = 3;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Items.AddRange(new object[] { "New", "InProgress", "Done" });
            statusComboBox.Location = new Point(242, 174);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(380, 23);
            statusComboBox.TabIndex = 4;
            // 
            // authorTextBox
            // 
            authorTextBox.Location = new Point(410, 37);
            authorTextBox.Name = "authorTextBox";
            authorTextBox.Size = new Size(100, 23);
            authorTextBox.TabIndex = 5;
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(734, 37);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(100, 23);
            descriptionTextBox.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(442, 13);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 7;
            label2.Text = "Автор";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(751, 13);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 8;
            label3.Text = "Описание";
            // 
            // addButton
            // 
            addButton.Location = new Point(222, 228);
            addButton.Name = "addButton";
            addButton.Size = new Size(112, 23);
            addButton.TabIndex = 9;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // updateButton
            // 
            updateButton.Location = new Point(410, 228);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(118, 23);
            updateButton.TabIndex = 10;
            updateButton.Text = "Изменить";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(596, 228);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(115, 23);
            deleteButton.TabIndex = 11;
            deleteButton.Text = "Удалить";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // changeStatusButton
            // 
            changeStatusButton.Location = new Point(762, 228);
            changeStatusButton.Name = "changeStatusButton";
            changeStatusButton.Size = new Size(124, 23);
            changeStatusButton.TabIndex = 12;
            changeStatusButton.Text = "Сменить статус";
            changeStatusButton.UseVisualStyleBackColor = true;
            changeStatusButton.Click += changeStatusButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 450);
            Controls.Add(changeStatusButton);
            Controls.Add(deleteButton);
            Controls.Add(updateButton);
            Controls.Add(addButton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(descriptionTextBox);
            Controls.Add(authorTextBox);
            Controls.Add(statusComboBox);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(titleTextBox);
            Controls.Add(loadButton);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loadButton;
        private TextBox titleTextBox;
        private Label label1;
        private DataGridView dataGridView1;
        private ComboBox statusComboBox;
        private TextBox authorTextBox;
        private TextBox descriptionTextBox;
        private Label label2;
        private Label label3;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button changeStatusButton;
    }
}
