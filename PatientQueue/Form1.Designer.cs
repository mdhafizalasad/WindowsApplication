namespace PatientQueue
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
            btnSerial = new Button();
            txtName = new TextBox();
            listBox1 = new ListBox();
            lblPatient = new Label();
            btnShow = new Button();
            SuspendLayout();
            // 
            // btnSerial
            // 
            btnSerial.BackColor = SystemColors.Highlight;
            btnSerial.Cursor = Cursors.Hand;
            btnSerial.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSerial.ForeColor = SystemColors.Info;
            btnSerial.Location = new Point(45, 88);
            btnSerial.Name = "btnSerial";
            btnSerial.Size = new Size(100, 27);
            btnSerial.TabIndex = 0;
            btnSerial.Text = "Add Serial";
            btnSerial.UseVisualStyleBackColor = false;
            btnSerial.Click += btnSerial_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(45, 50);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(45, 167);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 94);
            listBox1.TabIndex = 2;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(400, 184);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(0, 15);
            lblPatient.TabIndex = 3;
            // 
            // btnShow
            // 
            btnShow.BackColor = SystemColors.Highlight;
            btnShow.ForeColor = SystemColors.Info;
            btnShow.Location = new Point(217, 267);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(93, 28);
            btnShow.TabIndex = 4;
            btnShow.Text = "Show Patient";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShow);
            Controls.Add(lblPatient);
            Controls.Add(listBox1);
            Controls.Add(txtName);
            Controls.Add(btnSerial);
            Name = "Form1";
            Text = "Patient Serial";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSerial;
        private TextBox txtName;
        private ListBox listBox1;
        private Label lblPatient;
        private Button btnShow;
    }
}
