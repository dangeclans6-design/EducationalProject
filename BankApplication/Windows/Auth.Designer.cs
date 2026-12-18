namespace BankApplication
{
    partial class Auth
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
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            bigLabel2 = new ReaLTaiizor.Controls.BigLabel();
            GoAuth = new ReaLTaiizor.Controls.CyberButton();
            bigLabel3 = new ReaLTaiizor.Controls.BigLabel();
            metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            panel1 = new System.Windows.Forms.Panel();
            password_auth = new ReaLTaiizor.Controls.CyberTextBox();
            login_auth = new ReaLTaiizor.Controls.CyberTextBox();
            BackAuth = new ReaLTaiizor.Controls.CyberButton();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = System.Drawing.Color.Transparent;
            bigLabel1.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            bigLabel1.ForeColor = System.Drawing.Color.Azure;
            bigLabel1.Location = new System.Drawing.Point(3, 97);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new System.Drawing.Size(247, 45);
            bigLabel1.TabIndex = 5;
            bigLabel1.Text = "Введите логин:";
            // 
            // bigLabel2
            // 
            bigLabel2.AutoSize = true;
            bigLabel2.BackColor = System.Drawing.Color.Transparent;
            bigLabel2.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            bigLabel2.ForeColor = System.Drawing.Color.Azure;
            bigLabel2.Location = new System.Drawing.Point(3, 169);
            bigLabel2.Name = "bigLabel2";
            bigLabel2.Size = new System.Drawing.Size(268, 45);
            bigLabel2.TabIndex = 7;
            bigLabel2.Text = "Введите пароль:";
            // 
            // GoAuth
            // 
            GoAuth.Alpha = 20;
            GoAuth.BackColor = System.Drawing.Color.Transparent;
            GoAuth.Background = true;
            GoAuth.Background_WidthPen = 4F;
            GoAuth.BackgroundPen = true;
            GoAuth.ColorBackground = System.Drawing.Color.FromArgb(245, 130, 32);
            GoAuth.ColorBackground_1 = System.Drawing.Color.White;
            GoAuth.ColorBackground_2 = System.Drawing.Color.FromArgb(41, 63, 86);
            GoAuth.ColorBackground_Pen = System.Drawing.Color.FromArgb(245, 130, 32);
            GoAuth.ColorLighting = System.Drawing.Color.FromArgb(255, 224, 192);
            GoAuth.ColorPen_1 = System.Drawing.Color.FromArgb(37, 52, 68);
            GoAuth.ColorPen_2 = System.Drawing.Color.FromArgb(41, 63, 86);
            GoAuth.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            GoAuth.Effect_1 = true;
            GoAuth.Effect_1_ColorBackground = System.Drawing.Color.FromArgb(29, 200, 238);
            GoAuth.Effect_1_Transparency = 25;
            GoAuth.Effect_2 = true;
            GoAuth.Effect_2_ColorBackground = System.Drawing.Color.White;
            GoAuth.Effect_2_Transparency = 20;
            GoAuth.Font = new System.Drawing.Font("Segoe UI Semibold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            GoAuth.ForeColor = System.Drawing.Color.Black;
            GoAuth.Lighting = false;
            GoAuth.LinearGradient_Background = false;
            GoAuth.LinearGradientPen = false;
            GoAuth.Location = new System.Drawing.Point(633, 302);
            GoAuth.Name = "GoAuth";
            GoAuth.PenWidth = 15;
            GoAuth.Rounding = true;
            GoAuth.RoundingInt = 20;
            GoAuth.Size = new System.Drawing.Size(241, 83);
            GoAuth.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            GoAuth.TabIndex = 9;
            GoAuth.Tag = "Cyber";
            GoAuth.TextButton = "Войти";
            GoAuth.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            GoAuth.Timer_Effect_1 = 5;
            GoAuth.Timer_RGB = 300;
            GoAuth.Click += GoAuth_Click;
            // 
            // bigLabel3
            // 
            bigLabel3.AutoSize = true;
            bigLabel3.BackColor = System.Drawing.Color.Transparent;
            bigLabel3.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            bigLabel3.ForeColor = System.Drawing.Color.Azure;
            bigLabel3.Location = new System.Drawing.Point(331, 0);
            bigLabel3.Name = "bigLabel3";
            bigLabel3.Size = new System.Drawing.Size(249, 50);
            bigLabel3.TabIndex = 11;
            bigLabel3.Text = "Авторизация";
            // 
            // metroControlBox1
            // 
            metroControlBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            metroControlBox1.CloseHoverBackColor = System.Drawing.Color.FromArgb(183, 40, 40);
            metroControlBox1.CloseHoverForeColor = System.Drawing.Color.White;
            metroControlBox1.CloseNormalForeColor = System.Drawing.Color.Gray;
            metroControlBox1.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            metroControlBox1.DisabledForeColor = System.Drawing.Color.DimGray;
            metroControlBox1.IsDerivedStyle = true;
            metroControlBox1.Location = new System.Drawing.Point(800, -2);
            metroControlBox1.MaximizeBox = true;
            metroControlBox1.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(238, 238, 238);
            metroControlBox1.MaximizeHoverForeColor = System.Drawing.Color.Gray;
            metroControlBox1.MaximizeNormalForeColor = System.Drawing.Color.Gray;
            metroControlBox1.MinimizeBox = true;
            metroControlBox1.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(238, 238, 238);
            metroControlBox1.MinimizeHoverForeColor = System.Drawing.Color.Gray;
            metroControlBox1.MinimizeNormalForeColor = System.Drawing.Color.Gray;
            metroControlBox1.Name = "metroControlBox1";
            metroControlBox1.Size = new System.Drawing.Size(100, 25);
            metroControlBox1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroControlBox1.StyleManager = null;
            metroControlBox1.TabIndex = 86;
            metroControlBox1.Text = "metroControlBox1";
            metroControlBox1.ThemeAuthor = "Taiizor";
            metroControlBox1.ThemeName = "MetroLight";
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            panel1.Controls.Add(password_auth);
            panel1.Controls.Add(login_auth);
            panel1.Controls.Add(bigLabel1);
            panel1.Controls.Add(bigLabel2);
            panel1.Controls.Add(bigLabel3);
            panel1.Location = new System.Drawing.Point(1, 29);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(899, 254);
            panel1.TabIndex = 87;
            // 
            // password_auth
            // 
            password_auth.Alpha = 20;
            password_auth.BackColor = System.Drawing.Color.Transparent;
            password_auth.Background_WidthPen = 3F;
            password_auth.BackgroundPen = true;
            password_auth.ColorBackground = System.Drawing.Color.Black;
            password_auth.ColorBackground_Pen = System.Drawing.Color.Black;
            password_auth.ColorLighting = System.Drawing.Color.Black;
            password_auth.ColorPen_1 = System.Drawing.Color.Black;
            password_auth.ColorPen_2 = System.Drawing.Color.Black;
            password_auth.CyberTextBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            password_auth.Font = new System.Drawing.Font("Arial", 10F);
            password_auth.ForeColor = System.Drawing.Color.FromArgb(245, 245, 245);
            password_auth.Lighting = false;
            password_auth.LinearGradientPen = false;
            password_auth.Location = new System.Drawing.Point(277, 174);
            password_auth.Name = "password_auth";
            password_auth.PenWidth = 15;
            password_auth.RGB = false;
            password_auth.Rounding = true;
            password_auth.RoundingInt = 10;
            password_auth.Size = new System.Drawing.Size(596, 40);
            password_auth.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            password_auth.TabIndex = 89;
            password_auth.Tag = "Cyber";
            password_auth.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            password_auth.TextButton = "";
            password_auth.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            password_auth.Timer_RGB = 300;
            // 
            // login_auth
            // 
            login_auth.Alpha = 20;
            login_auth.Anchor = System.Windows.Forms.AnchorStyles.None;
            login_auth.BackColor = System.Drawing.Color.Transparent;
            login_auth.Background_WidthPen = 3F;
            login_auth.BackgroundPen = true;
            login_auth.ColorBackground = System.Drawing.Color.Black;
            login_auth.ColorBackground_Pen = System.Drawing.Color.Black;
            login_auth.ColorLighting = System.Drawing.Color.Black;
            login_auth.ColorPen_1 = System.Drawing.Color.Black;
            login_auth.ColorPen_2 = System.Drawing.Color.Black;
            login_auth.CyberTextBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            login_auth.Font = new System.Drawing.Font("Arial", 10F);
            login_auth.ForeColor = System.Drawing.Color.FromArgb(245, 245, 245);
            login_auth.Lighting = false;
            login_auth.LinearGradientPen = false;
            login_auth.Location = new System.Drawing.Point(277, 102);
            login_auth.Name = "login_auth";
            login_auth.PenWidth = 15;
            login_auth.RGB = false;
            login_auth.Rounding = true;
            login_auth.RoundingInt = 10;
            login_auth.Size = new System.Drawing.Size(596, 40);
            login_auth.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            login_auth.TabIndex = 88;
            login_auth.Tag = "Cyber";
            login_auth.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            login_auth.TextButton = "";
            login_auth.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            login_auth.Timer_RGB = 300;
            // 
            // BackAuth
            // 
            BackAuth.Alpha = 20;
            BackAuth.BackColor = System.Drawing.Color.Transparent;
            BackAuth.Background = true;
            BackAuth.Background_WidthPen = 4F;
            BackAuth.BackgroundPen = true;
            BackAuth.ColorBackground = System.Drawing.Color.FromArgb(245, 130, 32);
            BackAuth.ColorBackground_1 = System.Drawing.Color.White;
            BackAuth.ColorBackground_2 = System.Drawing.Color.FromArgb(41, 63, 86);
            BackAuth.ColorBackground_Pen = System.Drawing.Color.FromArgb(245, 130, 32);
            BackAuth.ColorLighting = System.Drawing.Color.FromArgb(255, 224, 192);
            BackAuth.ColorPen_1 = System.Drawing.Color.FromArgb(37, 52, 68);
            BackAuth.ColorPen_2 = System.Drawing.Color.FromArgb(41, 63, 86);
            BackAuth.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            BackAuth.Effect_1 = true;
            BackAuth.Effect_1_ColorBackground = System.Drawing.Color.FromArgb(29, 200, 238);
            BackAuth.Effect_1_Transparency = 25;
            BackAuth.Effect_2 = true;
            BackAuth.Effect_2_ColorBackground = System.Drawing.Color.White;
            BackAuth.Effect_2_Transparency = 20;
            BackAuth.Font = new System.Drawing.Font("Segoe UI Semibold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
            BackAuth.ForeColor = System.Drawing.Color.Black;
            BackAuth.Lighting = false;
            BackAuth.LinearGradient_Background = false;
            BackAuth.LinearGradientPen = false;
            BackAuth.Location = new System.Drawing.Point(41, 302);
            BackAuth.Name = "BackAuth";
            BackAuth.PenWidth = 15;
            BackAuth.Rounding = true;
            BackAuth.RoundingInt = 20;
            BackAuth.Size = new System.Drawing.Size(241, 83);
            BackAuth.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            BackAuth.TabIndex = 87;
            BackAuth.Tag = "Cyber";
            BackAuth.TextButton = "Назад";
            BackAuth.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            BackAuth.Timer_Effect_1 = 5;
            BackAuth.Timer_RGB = 300;
            // 
            // Auth
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.ActiveBorder;
            BackgroundColor = System.Drawing.Color.Black;
            ClientSize = new System.Drawing.Size(900, 400);
            Controls.Add(GoAuth);
            Controls.Add(BackAuth);
            Controls.Add(panel1);
            Controls.Add(metroControlBox1);
            MaximumSize = new System.Drawing.Size(900, 400);
            MinimumSize = new System.Drawing.Size(900, 400);
            Name = "Auth";
            SmallLineColor1 = System.Drawing.Color.Transparent;
            SmallLineColor2 = System.Drawing.Color.Transparent;
            Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            TextColor = System.Drawing.Color.White;
            ThemeName = "MetroDark";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.BigLabel bigLabel2;
        private ReaLTaiizor.Controls.CyberButton back_auth;
        private ReaLTaiizor.Controls.CyberButton GoAuth;
        private ReaLTaiizor.Controls.BigLabel bigLabel3;
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
        private System.Windows.Forms.Panel panel1;
        private ReaLTaiizor.Controls.CyberButton BackAuth;
        private ReaLTaiizor.Controls.CyberTextBox password_auth;
        private ReaLTaiizor.Controls.CyberTextBox login_auth;
    }
}