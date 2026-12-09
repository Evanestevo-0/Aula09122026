namespace LoginComHora
{
    partial class LoginMagnata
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
            txt1 = new TextBox();
            txt2 = new TextBox();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl1 = new Label();
            btn1 = new Button();
            btnsenha = new Button();
            SuspendLayout();
            // 
            // txt1
            // 
            txt1.BackColor = SystemColors.InactiveCaption;
            txt1.Location = new Point(74, 191);
            txt1.Name = "txt1";
            txt1.Size = new Size(327, 23);
            txt1.TabIndex = 0;
            // 
            // txt2
            // 
            txt2.BackColor = SystemColors.InactiveCaption;
            txt2.HideSelection = false;
            txt2.Location = new Point(74, 269);
            txt2.Name = "txt2";
            txt2.PasswordChar = '*';
            txt2.Size = new Size(327, 23);
            txt2.TabIndex = 1;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(74, 173);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(102, 15);
            lbl2.TabIndex = 3;
            lbl2.Text = "Nome de Usuário:";
            lbl2.Click += label2_Click;
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(74, 251);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(42, 15);
            lbl3.TabIndex = 4;
            lbl3.Text = "Senha:";
            // 
            // lbl1
            // 
            lbl1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl1.Location = new Point(149, 58);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(183, 39);
            lbl1.TabIndex = 5;
            lbl1.Text = "Ola Magnata";
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.ActiveBorder;
            btn1.Cursor = Cursors.Hand;
            btn1.Location = new Point(119, 328);
            btn1.Name = "btn1";
            btn1.Size = new Size(235, 69);
            btn1.TabIndex = 6;
            btn1.Text = "Entrar";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += btn1_Click;
            // 
            // btnsenha
            // 
            btnsenha.BackColor = SystemColors.ActiveCaption;
            btnsenha.Cursor = Cursors.Hand;
            btnsenha.FlatStyle = FlatStyle.Flat;
            btnsenha.Location = new Point(407, 268);
            btnsenha.Name = "btnsenha";
            btnsenha.Size = new Size(27, 23);
            btnsenha.TabIndex = 7;
            btnsenha.Text = "👁️";
            btnsenha.UseVisualStyleBackColor = false;
            btnsenha.Click += this.btnsenha_Click;
            // 
            // LoginMagnata
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(486, 450);
            Controls.Add(btnsenha);
            Controls.Add(btn1);
            Controls.Add(lbl1);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(txt2);
            Controls.Add(txt1);
            Name = "LoginMagnata";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt1;
        private TextBox txt2;
        private Label lbl2;
        private Label lbl3;
        private Label lbl1;
        private Button btn1;
        private Button btnsenha;
    }
}
