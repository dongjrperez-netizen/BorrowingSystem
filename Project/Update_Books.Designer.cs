namespace Project
{
    partial class Update_Books
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1Title = new System.Windows.Forms.TextBox();
            this.textBox2Author = new System.Windows.Forms.TextBox();
            this.comboBoxGenre = new System.Windows.Forms.ComboBox();
            this.textBox3QTY = new System.Windows.Forms.TextBox();
            this.button6 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label3Title = new System.Windows.Forms.Label();
            this.label5Author = new System.Windows.Forms.Label();
            this.label6Genre = new System.Windows.Forms.Label();
            this.label7Quantity = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1Title
            // 
            this.textBox1Title.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1Title.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1Title.Location = new System.Drawing.Point(154, 42);
            this.textBox1Title.Name = "textBox1Title";
            this.textBox1Title.Size = new System.Drawing.Size(251, 22);
            this.textBox1Title.TabIndex = 0;
            this.textBox1Title.Enter += new System.EventHandler(this.textBox1Title_Enter);
            // 
            // textBox2Author
            // 
            this.textBox2Author.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2Author.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2Author.Location = new System.Drawing.Point(154, 88);
            this.textBox2Author.Name = "textBox2Author";
            this.textBox2Author.Size = new System.Drawing.Size(251, 22);
            this.textBox2Author.TabIndex = 1;
            this.textBox2Author.Enter += new System.EventHandler(this.textBox2Author_Enter);
            // 
            // comboBoxGenre
            // 
            this.comboBoxGenre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxGenre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxGenre.FormattingEnabled = true;
            this.comboBoxGenre.Items.AddRange(new object[] {
            "Drama",
            "Fantasy",
            "Horror",
            "Novel",
            "Mystery",
            "Romance Novel",
            "Programming"});
            this.comboBoxGenre.Location = new System.Drawing.Point(154, 139);
            this.comboBoxGenre.Name = "comboBoxGenre";
            this.comboBoxGenre.Size = new System.Drawing.Size(251, 29);
            this.comboBoxGenre.TabIndex = 15;
            this.comboBoxGenre.Enter += new System.EventHandler(this.comboBoxGenre_Enter);
            // 
            // textBox3QTY
            // 
            this.textBox3QTY.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox3QTY.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3QTY.Location = new System.Drawing.Point(154, 205);
            this.textBox3QTY.Name = "textBox3QTY";
            this.textBox3QTY.Size = new System.Drawing.Size(58, 22);
            this.textBox3QTY.TabIndex = 16;
            this.textBox3QTY.Enter += new System.EventHandler(this.textBox3QTY_Enter);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.Transparent;
            this.button6.FlatAppearance.BorderSize = 0;
            this.button6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(33, 262);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(70, 30);
            this.button6.TabIndex = 17;
            this.button6.Text = "Save";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 21);
            this.label1.TabIndex = 18;
            this.label1.Text = "New Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(29, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 21);
            this.label2.TabIndex = 19;
            this.label2.Text = "New Author:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(29, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 21);
            this.label3.TabIndex = 20;
            this.label3.Text = "New Genre:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(29, 209);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 21);
            this.label4.TabIndex = 21;
            this.label4.Text = "New Quantity:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(154, 67);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 1);
            this.panel1.TabIndex = 22;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(154, 113);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(250, 1);
            this.panel2.TabIndex = 23;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(154, 167);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(250, 1);
            this.panel3.TabIndex = 23;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Black;
            this.panel4.Location = new System.Drawing.Point(154, 229);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(70, 1);
            this.panel4.TabIndex = 23;
            // 
            // label3Title
            // 
            this.label3Title.AutoSize = true;
            this.label3Title.Font = new System.Drawing.Font("Tahoma", 5.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3Title.ForeColor = System.Drawing.Color.Red;
            this.label3Title.Location = new System.Drawing.Point(152, 71);
            this.label3Title.Name = "label3Title";
            this.label3Title.Size = new System.Drawing.Size(38, 8);
            this.label3Title.TabIndex = 46;
            this.label3Title.Text = "*Required";
            this.label3Title.Visible = false;
            // 
            // label5Author
            // 
            this.label5Author.AutoSize = true;
            this.label5Author.Font = new System.Drawing.Font("Tahoma", 5.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5Author.ForeColor = System.Drawing.Color.Red;
            this.label5Author.Location = new System.Drawing.Point(152, 117);
            this.label5Author.Name = "label5Author";
            this.label5Author.Size = new System.Drawing.Size(38, 8);
            this.label5Author.TabIndex = 47;
            this.label5Author.Text = "*Required";
            this.label5Author.Visible = false;
            // 
            // label6Genre
            // 
            this.label6Genre.AutoSize = true;
            this.label6Genre.Font = new System.Drawing.Font("Tahoma", 5.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6Genre.ForeColor = System.Drawing.Color.Red;
            this.label6Genre.Location = new System.Drawing.Point(152, 171);
            this.label6Genre.Name = "label6Genre";
            this.label6Genre.Size = new System.Drawing.Size(38, 8);
            this.label6Genre.TabIndex = 48;
            this.label6Genre.Text = "*Required";
            this.label6Genre.Visible = false;
            // 
            // label7Quantity
            // 
            this.label7Quantity.AutoSize = true;
            this.label7Quantity.Font = new System.Drawing.Font("Tahoma", 5.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7Quantity.ForeColor = System.Drawing.Color.Red;
            this.label7Quantity.Location = new System.Drawing.Point(152, 233);
            this.label7Quantity.Name = "label7Quantity";
            this.label7Quantity.Size = new System.Drawing.Size(38, 8);
            this.label7Quantity.TabIndex = 49;
            this.label7Quantity.Text = "*Required";
            this.label7Quantity.Visible = false;
            // 
            // Update_Books
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(428, 331);
            this.Controls.Add(this.label7Quantity);
            this.Controls.Add(this.label6Genre);
            this.Controls.Add(this.label5Author);
            this.Controls.Add(this.label3Title);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.textBox3QTY);
            this.Controls.Add(this.comboBoxGenre);
            this.Controls.Add(this.textBox2Author);
            this.Controls.Add(this.textBox1Title);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Update_Books";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update";
            this.Load += new System.EventHandler(this.Update_Books_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1Title;
        private System.Windows.Forms.TextBox textBox2Author;
        private System.Windows.Forms.ComboBox comboBoxGenre;
        private System.Windows.Forms.TextBox textBox3QTY;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3Title;
        private System.Windows.Forms.Label label5Author;
        private System.Windows.Forms.Label label6Genre;
        private System.Windows.Forms.Label label7Quantity;
    }
}