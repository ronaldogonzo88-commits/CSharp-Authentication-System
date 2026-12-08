namespace LogInForm
{
    partial class userRegisteration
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
            lblPasswordReg = new Label();
            lblUsernameReg = new Label();
            btnRegister = new Button();
            txtPasswordReg = new TextBox();
            txtUsernameReg = new TextBox();
            SuspendLayout();
            // 
            // lblPasswordReg
            // 
            lblPasswordReg.AutoSize = true;
            lblPasswordReg.Location = new Point(252, 94);
            lblPasswordReg.Name = "lblPasswordReg";
            lblPasswordReg.Size = new Size(60, 15);
            lblPasswordReg.TabIndex = 0;
            lblPasswordReg.Text = "Password:";
            // 
            // lblUsernameReg
            // 
            lblUsernameReg.AutoSize = true;
            lblUsernameReg.Location = new Point(252, 54);
            lblUsernameReg.Name = "lblUsernameReg";
            lblUsernameReg.Size = new Size(63, 15);
            lblUsernameReg.TabIndex = 1;
            lblUsernameReg.Text = "Username:";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(364, 136);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPasswordReg
            // 
            txtPasswordReg.Location = new Point(321, 86);
            txtPasswordReg.Name = "txtPasswordReg";
            txtPasswordReg.Size = new Size(172, 23);
            txtPasswordReg.TabIndex = 3;
            // 
            // txtUsernameReg
            // 
            txtUsernameReg.Location = new Point(321, 46);
            txtUsernameReg.Name = "txtUsernameReg";
            txtUsernameReg.Size = new Size(172, 23);
            txtUsernameReg.TabIndex = 4;
            // 
            // userRegisteration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtUsernameReg);
            Controls.Add(txtPasswordReg);
            Controls.Add(btnRegister);
            Controls.Add(lblUsernameReg);
            Controls.Add(lblPasswordReg);
            Name = "userRegisteration";
            Text = "userRegisteration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPasswordReg;
        private Label lblUsernameReg;
        private Button btnRegister;
        private TextBox txtPasswordReg;
        private TextBox txtUsernameReg;
    }
}