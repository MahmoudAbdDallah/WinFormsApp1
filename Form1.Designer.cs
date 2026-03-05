namespace WinFormsApp1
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
            label1 = new Label();
            label2 = new Label();
            lblTurn = new Label();
            label4 = new Label();
            lblWinner = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 27.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(280, 9);
            label1.Name = "label1";
            label1.Size = new Size(187, 46);
            label1.TabIndex = 0;
            label1.Text = "X&O Game";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(12, 89);
            label2.Name = "label2";
            label2.Size = new Size(78, 27);
            label2.TabIndex = 1;
            label2.Text = "Turn :";
            // 
            // lblTurn
            // 
            lblTurn.AutoSize = true;
            lblTurn.Font = new Font("Showcard Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTurn.ForeColor = Color.White;
            lblTurn.Location = new Point(12, 132);
            lblTurn.Name = "lblTurn";
            lblTurn.Size = new Size(100, 27);
            lblTurn.TabIndex = 2;
            lblTurn.Text = "Player1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Lime;
            label4.Location = new Point(12, 225);
            label4.Name = "label4";
            label4.Size = new Size(105, 27);
            label4.TabIndex = 3;
            label4.Text = "Winner :";
            // 
            // lblWinner
            // 
            lblWinner.AutoSize = true;
            lblWinner.Font = new Font("Showcard Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWinner.ForeColor = Color.White;
            lblWinner.Location = new Point(12, 273);
            lblWinner.Name = "lblWinner";
            lblWinner.Size = new Size(141, 27);
            lblWinner.TabIndex = 4;
            lblWinner.Text = "In Progress";
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.Black;
            button1.Image = Properties.Resources.question_mark_96;
            button1.Location = new Point(292, 89);
            button1.Name = "button1";
            button1.Size = new Size(89, 112);
            button1.TabIndex = 5;
            button1.Tag = "?";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button_Click;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.Black;
            button2.Image = Properties.Resources.question_mark_96;
            button2.Location = new Point(460, 89);
            button2.Name = "button2";
            button2.Size = new Size(89, 112);
            button2.TabIndex = 6;
            button2.Tag = "?";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button_Click;
            // 
            // button3
            // 
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.Black;
            button3.Image = Properties.Resources.question_mark_96;
            button3.Location = new Point(628, 89);
            button3.Name = "button3";
            button3.Size = new Size(89, 112);
            button3.TabIndex = 7;
            button3.Tag = "?";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button_Click;
            // 
            // button4
            // 
            button4.Cursor = Cursors.Hand;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.Black;
            button4.Image = Properties.Resources.question_mark_96;
            button4.Location = new Point(292, 188);
            button4.Name = "button4";
            button4.Size = new Size(89, 112);
            button4.TabIndex = 10;
            button4.Tag = "?";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button_Click;
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.Black;
            button5.Image = Properties.Resources.question_mark_96;
            button5.Location = new Point(460, 188);
            button5.Name = "button5";
            button5.Size = new Size(89, 112);
            button5.TabIndex = 9;
            button5.Tag = "?";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button_Click;
            // 
            // button6
            // 
            button6.Cursor = Cursors.Hand;
            button6.FlatStyle = FlatStyle.Flat;
            button6.ForeColor = Color.Black;
            button6.Image = Properties.Resources.question_mark_96;
            button6.Location = new Point(628, 188);
            button6.Name = "button6";
            button6.Size = new Size(89, 112);
            button6.TabIndex = 8;
            button6.Tag = "?";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button_Click;
            // 
            // button7
            // 
            button7.Cursor = Cursors.Hand;
            button7.FlatStyle = FlatStyle.Flat;
            button7.ForeColor = Color.Black;
            button7.Image = Properties.Resources.question_mark_96;
            button7.Location = new Point(292, 295);
            button7.Name = "button7";
            button7.Size = new Size(89, 112);
            button7.TabIndex = 13;
            button7.Tag = "?";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button_Click;
            // 
            // button8
            // 
            button8.Cursor = Cursors.Hand;
            button8.FlatStyle = FlatStyle.Flat;
            button8.ForeColor = Color.Black;
            button8.Image = Properties.Resources.question_mark_96;
            button8.Location = new Point(460, 295);
            button8.Name = "button8";
            button8.Size = new Size(89, 112);
            button8.TabIndex = 12;
            button8.Tag = "?";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button_Click;
            // 
            // button9
            // 
            button9.Cursor = Cursors.Hand;
            button9.FlatStyle = FlatStyle.Flat;
            button9.ForeColor = Color.Black;
            button9.Image = Properties.Resources.question_mark_96;
            button9.Location = new Point(628, 295);
            button9.Name = "button9";
            button9.Size = new Size(89, 112);
            button9.TabIndex = 11;
            button9.Tag = "?";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(64, 64, 64);
            button10.FlatStyle = FlatStyle.Flat;
            button10.ForeColor = SystemColors.ActiveCaptionText;
            button10.Location = new Point(12, 339);
            button10.Name = "button10";
            button10.Size = new Size(173, 68);
            button10.TabIndex = 14;
            button10.Text = "Restart Game";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(button10);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblWinner);
            Controls.Add(label4);
            Controls.Add(lblTurn);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblTurn;
        private Label label4;
        private Label lblWinner;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
    }
}
