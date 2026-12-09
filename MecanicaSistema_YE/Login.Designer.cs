namespace MecanicaSistema_YE
{
    partial class Login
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
            textLogin = new TextBox();
            textLoggin = new TextBox();
            label2 = new Label();
            btnLogar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 133);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // textLogin
            // 
            textLogin.Location = new Point(125, 125);
            textLogin.Name = "textLogin";
            textLogin.PlaceholderText = "Nome";
            textLogin.Size = new Size(210, 23);
            textLogin.TabIndex = 1;
            // 
            // textLoggin
            // 
            textLoggin.Location = new Point(125, 180);
            textLoggin.Name = "textLoggin";
            textLoggin.PlaceholderText = "Senha";
            textLoggin.Size = new Size(210, 23);
            textLoggin.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(64, 188);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 2;
            // 
            // btnLogar
            // 
            btnLogar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogar.Location = new Point(148, 267);
            btnLogar.Name = "btnLogar";
            btnLogar.Size = new Size(156, 35);
            btnLogar.TabIndex = 4;
            btnLogar.Text = "Logar";
            btnLogar.UseVisualStyleBackColor = true;
            btnLogar.Click += btnLogar_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(443, 450);
            Controls.Add(btnLogar);
            Controls.Add(textLoggin);
            Controls.Add(label2);
            Controls.Add(textLogin);
            Controls.Add(label1);
            Name = "Login";
            Text = "Form1";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textLogin;
        private TextBox textLoggin;
        private Label label2;
        private Button btnLogar;
    }
}
