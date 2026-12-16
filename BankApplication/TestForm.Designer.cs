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
            panel1 = new System.Windows.Forms.Panel();
            metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            panel1.Location = new System.Drawing.Point(0, 26);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(800, 424);
            panel1.TabIndex = 0;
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
            metroControlBox1.Location = new System.Drawing.Point(700, -5);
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
            // TestForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(metroControlBox1);
            Controls.Add(panel1);
            Name = "TestForm";
            Style = ReaLTaiizor.Enum.Metro.Style.Dark;
            Text = "TestForm";
            TextColor = System.Drawing.Color.White;
            ThemeName = "MetroDark";
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
    }
}