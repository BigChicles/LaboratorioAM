namespace LaboratorioAM
{
    partial class Loggin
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
            txtUsuario = new TextBox();
            txtPasword = new TextBox();
            lblUsuario = new Label();
            lblPasword = new Label();
            btnLoggin = new Button();
            SuspendLayout();
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(320, 196);
            txtUsuario.MaxLength = 5;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(100, 23);
            txtUsuario.TabIndex = 0;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // txtPasword
            // 
            txtPasword.Location = new Point(320, 239);
            txtPasword.MaxLength = 5;
            txtPasword.Name = "txtPasword";
            txtPasword.Size = new Size(100, 23);
            txtPasword.TabIndex = 1;
            txtPasword.TextChanged += txtPasword_TextChanged;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(267, 199);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 15);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // lblPasword
            // 
            lblPasword.AutoSize = true;
            lblPasword.Location = new Point(247, 242);
            lblPasword.Name = "lblPasword";
            lblPasword.Size = new Size(67, 15);
            lblPasword.TabIndex = 3;
            lblPasword.Text = "Contraseña";
            // 
            // btnLoggin
            // 
            btnLoggin.Location = new Point(320, 298);
            btnLoggin.Name = "btnLoggin";
            btnLoggin.Size = new Size(100, 23);
            btnLoggin.TabIndex = 4;
            btnLoggin.Text = "Iniciar sesión";
            btnLoggin.UseVisualStyleBackColor = true;
            btnLoggin.Click += btnLoggin_Click;
            // 
            // Loggin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoggin);
            Controls.Add(lblPasword);
            Controls.Add(lblUsuario);
            Controls.Add(txtPasword);
            Controls.Add(txtUsuario);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Loggin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loggin";
            FormClosed += Loggin_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsuario;
        private TextBox txtPasword;
        private Label lblUsuario;
        private Label lblPasword;
        private Button btnLoggin;
    }
}