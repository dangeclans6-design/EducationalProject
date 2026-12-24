namespace BankApplication
{
    partial class TestForm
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
            metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            customPanel2 = new CustomPanel();
            customFlatButton1 = new CustomFlatButton();
            SuspendLayout();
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
            metroControlBox1.Location = new System.Drawing.Point(898, -5);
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
            metroControlBox1.TabIndex = 1;
            metroControlBox1.Text = "metroControlBox1";
            metroControlBox1.ThemeAuthor = "Taiizor";
            metroControlBox1.ThemeName = "MetroLight";
            // 
            // customPanel2
            // 
            customPanel2.BackColor = System.Drawing.Color.Transparent;
            customPanel2.ForeColor = System.Drawing.Color.Black;
            customPanel2.Location = new System.Drawing.Point(274, 144);
            customPanel2.MainColor = System.Drawing.Color.FromArgb(64, 0, 64);
            customPanel2.Name = "customPanel2";
            customPanel2.PenColor = System.Drawing.Color.Red;
            customPanel2.Radius = 20;
            customPanel2.Size = new System.Drawing.Size(443, 269);
            customPanel2.TabIndex = 9;
            // 
            // customFlatButton1
            // 
            customFlatButton1.AnimationSpeed = 0.2F;
            customFlatButton1.BackColor = System.Drawing.Color.Transparent;
            customFlatButton1.ColorPressed = System.Drawing.Color.FromArgb(100, 100, 100);
            customFlatButton1.ForeColor = System.Drawing.Color.White;
            customFlatButton1.ForeColorIsHover = System.Drawing.Color.FromArgb(255, 192, 255);
            customFlatButton1.ForeColorIsPressed = System.Drawing.Color.FromArgb(0, 64, 0);
            customFlatButton1.HoverColor = System.Drawing.Color.FromArgb(65, 65, 70);
            customFlatButton1.IntervalTimer = 15;
            customFlatButton1.Location = new System.Drawing.Point(326, 474);
            customFlatButton1.MainColor = System.Drawing.Color.FromArgb(50, 30, 50);
            customFlatButton1.Name = "customFlatButton1";
            customFlatButton1.PenColor = System.Drawing.Color.FromArgb(50, 50, 50);
            customFlatButton1.Radius = 5;
            customFlatButton1.Size = new System.Drawing.Size(214, 72);
            customFlatButton1.TabIndex = 10;
            customFlatButton1.Text = "customFlatButton1";
            customFlatButton1.UseVisualStyleBackColor = false;
            // 
            // TestForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
            ClientSize = new System.Drawing.Size(998, 595);
            Controls.Add(customFlatButton1);
            Controls.Add(customPanel2);
            Controls.Add(metroControlBox1);
            Name = "TestForm";
            Style = ReaLTaiizor.Enum.Metro.Style.Dark;
            Text = "TestForm";
            TextColor = System.Drawing.Color.White;
            ThemeName = "MetroDark";
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
        private CustomPanel customPanel2;
        private CustomFlatButton customFlatButton1;
    }
}