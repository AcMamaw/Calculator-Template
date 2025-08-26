namespace Calculator_Template_Cadiente
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            Add = new Button();
            Minus = new Button();
            Multiply = new Button();
            Divide = new Button();
            Num1 = new Label();
            Num2 = new Label();
            Result = new Label();
            Number1 = new TextBox();
            Number2 = new TextBox();
            ResultTotal = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // Add
            // 
            Add.Location = new Point(10, 159);
            Add.Name = "Add";
            Add.Size = new Size(75, 23);
            Add.TabIndex = 0;
            Add.Text = "+";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // Minus
            // 
            Minus.Location = new Point(91, 159);
            Minus.Name = "Minus";
            Minus.Size = new Size(75, 23);
            Minus.TabIndex = 1;
            Minus.Text = "-";
            Minus.UseVisualStyleBackColor = true;
            Minus.Click += Minus_Click;
            // 
            // Multiply
            // 
            Multiply.Location = new Point(172, 159);
            Multiply.Name = "Multiply";
            Multiply.Size = new Size(75, 23);
            Multiply.TabIndex = 2;
            Multiply.Text = "x";
            Multiply.UseVisualStyleBackColor = true;
            Multiply.Click += Multiply_Click;
            // 
            // Divide
            // 
            Divide.Location = new Point(253, 159);
            Divide.Name = "Divide";
            Divide.Size = new Size(75, 23);
            Divide.TabIndex = 3;
            Divide.Text = "/";
            Divide.UseVisualStyleBackColor = true;
            Divide.Click += Divide_Click;
            // 
            // Num1
            // 
            Num1.AutoSize = true;
            Num1.Location = new Point(10, 54);
            Num1.Name = "Num1";
            Num1.Size = new Size(43, 15);
            Num1.TabIndex = 4;
            Num1.Text = "Num 1";
            // 
            // Num2
            // 
            Num2.AutoSize = true;
            Num2.Location = new Point(10, 94);
            Num2.Name = "Num2";
            Num2.Size = new Size(43, 15);
            Num2.TabIndex = 5;
            Num2.Text = "Num 2";
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(19, 214);
            Result.Name = "Result";
            Result.Size = new Size(39, 15);
            Result.TabIndex = 6;
            Result.Text = "Result";
            // 
            // Number1
            // 
            Number1.Location = new Point(82, 54);
            Number1.Name = "Number1";
            Number1.Size = new Size(221, 23);
            Number1.TabIndex = 7;
            // 
            // Number2
            // 
            Number2.Location = new Point(82, 94);
            Number2.Name = "Number2";
            Number2.Size = new Size(221, 23);
            Number2.TabIndex = 8;
            // 
            // ResultTotal
            // 
            ResultTotal.Location = new Point(91, 214);
            ResultTotal.Name = "ResultTotal";
            ResultTotal.Size = new Size(212, 23);
            ResultTotal.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(139, 17);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 10;
            label4.Text = "Calculator";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(342, 270);
            Controls.Add(label4);
            Controls.Add(ResultTotal);
            Controls.Add(Number2);
            Controls.Add(Number1);
            Controls.Add(Result);
            Controls.Add(Num2);
            Controls.Add(Num1);
            Controls.Add(Divide);
            Controls.Add(Multiply);
            Controls.Add(Minus);
            Controls.Add(Add);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Add;
        private Button Minus;
        private Button Multiply;
        private Button Divide;
        private Label Num1;
        private Label Num2;
        private Label Result;
        private TextBox Number1;
        private TextBox Number2;
        private TextBox ResultTotal;
        private Label label4;
    }
}
