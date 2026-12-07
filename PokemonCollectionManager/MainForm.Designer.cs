namespace PokemonCollectionManager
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
            txtSetName = new Label();
            txtTotalCardsInSet = new Label();
            txtCardName = new Label();
            txtCardNumber = new Label();
            textBoxSetName = new TextBox();
            textBoxTotalCardsInSet = new TextBox();
            textBoxCardName = new TextBox();
            textBoxCardNumber = new TextBox();
            checkBoxOwned = new CheckBox();
            btnAdd = new Button();
            dataGridView1 = new DataGridView();
            textOwned = new Label();
            textMissingCount = new Label();
            txtTotalCards = new Label();
            textCompletion = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtSetName
            // 
            txtSetName.AutoSize = true;
            txtSetName.Location = new Point(12, 30);
            txtSetName.Name = "txtSetName";
            txtSetName.Size = new Size(89, 25);
            txtSetName.TabIndex = 0;
            txtSetName.Text = "Set Name";
            txtSetName.Click += label1_Click;
            // 
            // txtTotalCardsInSet
            // 
            txtTotalCardsInSet.AutoSize = true;
            txtTotalCardsInSet.Location = new Point(12, 101);
            txtTotalCardsInSet.Name = "txtTotalCardsInSet";
            txtTotalCardsInSet.Size = new Size(148, 25);
            txtTotalCardsInSet.TabIndex = 1;
            txtTotalCardsInSet.Text = "Total Cards in Set";
            txtTotalCardsInSet.Click += label2_Click;
            // 
            // txtCardName
            // 
            txtCardName.AutoSize = true;
            txtCardName.Location = new Point(12, 172);
            txtCardName.Name = "txtCardName";
            txtCardName.Size = new Size(101, 25);
            txtCardName.TabIndex = 2;
            txtCardName.Text = "Card Name";
            // 
            // txtCardNumber
            // 
            txtCardNumber.AutoSize = true;
            txtCardNumber.Location = new Point(12, 247);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(119, 25);
            txtCardNumber.TabIndex = 3;
            txtCardNumber.Text = "Card Number";
            // 
            // textBoxSetName
            // 
            textBoxSetName.Location = new Point(12, 58);
            textBoxSetName.Name = "textBoxSetName";
            textBoxSetName.Size = new Size(150, 31);
            textBoxSetName.TabIndex = 4;
            // 
            // textBoxTotalCardsInSet
            // 
            textBoxTotalCardsInSet.Location = new Point(12, 129);
            textBoxTotalCardsInSet.Name = "textBoxTotalCardsInSet";
            textBoxTotalCardsInSet.Size = new Size(150, 31);
            textBoxTotalCardsInSet.TabIndex = 5;
            // 
            // textBoxCardName
            // 
            textBoxCardName.Location = new Point(12, 200);
            textBoxCardName.Name = "textBoxCardName";
            textBoxCardName.Size = new Size(150, 31);
            textBoxCardName.TabIndex = 6;
            // 
            // textBoxCardNumber
            // 
            textBoxCardNumber.Location = new Point(12, 275);
            textBoxCardNumber.Name = "textBoxCardNumber";
            textBoxCardNumber.Size = new Size(150, 31);
            textBoxCardNumber.TabIndex = 7;
            // 
            // checkBoxOwned
            // 
            checkBoxOwned.AutoSize = true;
            checkBoxOwned.Location = new Point(14, 319);
            checkBoxOwned.Name = "checkBoxOwned";
            checkBoxOwned.Size = new Size(95, 29);
            checkBoxOwned.TabIndex = 8;
            checkBoxOwned.Text = "Owned";
            checkBoxOwned.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(19, 367);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(226, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(552, 225);
            dataGridView1.TabIndex = 10;
            // 
            // textOwned
            // 
            textOwned.AutoSize = true;
            textOwned.Location = new Point(226, 271);
            textOwned.Name = "textOwned";
            textOwned.Size = new Size(88, 25);
            textOwned.TabIndex = 11;
            textOwned.Text = "Owned: 0";
            // 
            // textMissingCount
            // 
            textMissingCount.AutoSize = true;
            textMissingCount.Location = new Point(226, 305);
            textMissingCount.Name = "textMissingCount";
            textMissingCount.Size = new Size(92, 25);
            textMissingCount.TabIndex = 12;
            textMissingCount.Text = "Missing: 0";
            // 
            // txtTotalCards
            // 
            txtTotalCards.AutoSize = true;
            txtTotalCards.Location = new Point(226, 343);
            txtTotalCards.Name = "txtTotalCards";
            txtTotalCards.Size = new Size(68, 25);
            txtTotalCards.TabIndex = 13;
            txtTotalCards.Text = "Total: 0";
            // 
            // textCompletion
            // 
            textCompletion.AutoSize = true;
            textCompletion.Location = new Point(226, 376);
            textCompletion.Name = "textCompletion";
            textCompletion.Size = new Size(139, 25);
            textCompletion.TabIndex = 14;
            textCompletion.Text = "Completion: 0%";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textCompletion);
            Controls.Add(txtTotalCards);
            Controls.Add(textMissingCount);
            Controls.Add(textOwned);
            Controls.Add(dataGridView1);
            Controls.Add(btnAdd);
            Controls.Add(checkBoxOwned);
            Controls.Add(textBoxCardNumber);
            Controls.Add(textBoxCardName);
            Controls.Add(textBoxTotalCardsInSet);
            Controls.Add(textBoxSetName);
            Controls.Add(txtCardNumber);
            Controls.Add(txtCardName);
            Controls.Add(txtTotalCardsInSet);
            Controls.Add(txtSetName);
            Name = "Form1";
            Text = "Pokemon Collection Manager v1.0";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtSetName;
        private Label txtTotalCardsInSet;
        private Label txtCardName;
        private Label txtCardNumber;
        private TextBox textBoxSetName;
        private TextBox textBoxTotalCardsInSet;
        private TextBox textBoxCardName;
        private TextBox textBoxCardNumber;
        private CheckBox checkBoxOwned;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private Label textOwned;
        private Label textMissingCount;
        private Label txtTotalCards;
        private Label textCompletion;
    }
}
