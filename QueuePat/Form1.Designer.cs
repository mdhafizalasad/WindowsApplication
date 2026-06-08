namespace QueuePat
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
            txtcnt1 = new TextBox();
            lblmsg = new Label();
            listBox1 = new ListBox();
            btnserial = new Button();
            btncnt1 = new Button();
            btnctn2 = new Button();
            txtcnt2 = new TextBox();
            btncnt3 = new Button();
            txtcnt3 = new TextBox();
            btncnt4 = new Button();
            txtcnt4 = new TextBox();
            SuspendLayout();
            // 
            // txtcnt1
            // 
            txtcnt1.Location = new Point(26, 30);
            txtcnt1.Name = "txtcnt1";
            txtcnt1.Size = new Size(100, 23);
            txtcnt1.TabIndex = 0;
            // 
            // lblmsg
            // 
            lblmsg.AutoSize = true;
            lblmsg.Location = new Point(598, 199);
            lblmsg.Name = "lblmsg";
            lblmsg.Size = new Size(0, 15);
            lblmsg.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(332, 182);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 94);
            listBox1.TabIndex = 2;
            // 
            // btnserial
            // 
            btnserial.Location = new Point(351, 293);
            btnserial.Name = "btnserial";
            btnserial.Size = new Size(75, 23);
            btnserial.TabIndex = 3;
            btnserial.Text = "Add Serial";
            btnserial.UseVisualStyleBackColor = true;
            btnserial.Click += btnserial_Click;
            // 
            // btncnt1
            // 
            btncnt1.Location = new Point(26, 59);
            btncnt1.Name = "btncnt1";
            btncnt1.Size = new Size(100, 23);
            btncnt1.TabIndex = 4;
            btncnt1.Text = "Counter 1";
            btncnt1.UseVisualStyleBackColor = true;
            btncnt1.Click += btncnt1_Click;
            // 
            // btnctn2
            // 
            btnctn2.Location = new Point(234, 59);
            btnctn2.Name = "btnctn2";
            btnctn2.Size = new Size(100, 23);
            btnctn2.TabIndex = 6;
            btnctn2.Text = "Counter 2";
            btnctn2.UseVisualStyleBackColor = true;
            btnctn2.Click += btnctn2_Click;
            // 
            // txtcnt2
            // 
            txtcnt2.Location = new Point(234, 30);
            txtcnt2.Name = "txtcnt2";
            txtcnt2.Size = new Size(100, 23);
            txtcnt2.TabIndex = 5;
            // 
            // btncnt3
            // 
            btncnt3.Location = new Point(445, 59);
            btncnt3.Name = "btncnt3";
            btncnt3.Size = new Size(100, 23);
            btncnt3.TabIndex = 8;
            btncnt3.Text = "Counter 3";
            btncnt3.UseVisualStyleBackColor = true;
            btncnt3.Click += button2_Click;
            // 
            // txtcnt3
            // 
            txtcnt3.Location = new Point(445, 30);
            txtcnt3.Name = "txtcnt3";
            txtcnt3.Size = new Size(100, 23);
            txtcnt3.TabIndex = 7;
            // 
            // btncnt4
            // 
            btncnt4.Location = new Point(660, 59);
            btncnt4.Name = "btncnt4";
            btncnt4.Size = new Size(100, 23);
            btncnt4.TabIndex = 10;
            btncnt4.Text = "Counter 4";
            btncnt4.UseVisualStyleBackColor = true;
            btncnt4.Click += button3_Click;
            // 
            // txtcnt4
            // 
            txtcnt4.Location = new Point(660, 30);
            txtcnt4.Name = "txtcnt4";
            txtcnt4.Size = new Size(100, 23);
            txtcnt4.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btncnt4);
            Controls.Add(txtcnt4);
            Controls.Add(btncnt3);
            Controls.Add(txtcnt3);
            Controls.Add(btnctn2);
            Controls.Add(txtcnt2);
            Controls.Add(btncnt1);
            Controls.Add(btnserial);
            Controls.Add(listBox1);
            Controls.Add(lblmsg);
            Controls.Add(txtcnt1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtcnt1;
        private Label lblmsg;
        private ListBox listBox1;
        private Button btnserial;
        private Button btncnt1;
        private Button btnctn2;
        private TextBox txtcnt2;
        private Button btncnt3;
        private TextBox txtcnt3;
        private Button btncnt4;
        private TextBox txtcnt4;
    }
}
