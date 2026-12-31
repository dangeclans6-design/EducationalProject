namespace BankApplication
{
    partial class WindowPay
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
            bigLabel3 = new ReaLTaiizor.Controls.BigLabel();
            Panel1 = new CustomPanel();
            ControlBox = new ReaLTaiizor.Controls.MetroControlBox();
            SuspendLayout();
            // 
            // bigLabel3
            // 
            bigLabel3.AutoSize = true;
            bigLabel3.BackColor = System.Drawing.Color.Transparent;
            bigLabel3.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            bigLabel3.ForeColor = System.Drawing.Color.Azure;
            bigLabel3.Location = new System.Drawing.Point(254, 2);
            bigLabel3.Name = "bigLabel3";
            bigLabel3.Size = new System.Drawing.Size(152, 50);
            bigLabel3.TabIndex = 96;
            bigLabel3.Text = "Оплата";
            // 
            // Panel1
            // 
            Panel1.BackColor = System.Drawing.Color.Transparent;
            Panel1.ForeColor = System.Drawing.Color.FromArgb(10, 10, 10);
            Panel1.Location = new System.Drawing.Point(15, 55);
            Panel1.MainColor = System.Drawing.Color.FromArgb(10, 10, 10);
            Panel1.Name = "Panel1";
            Panel1.PenColor = System.Drawing.Color.FromArgb(50, 50, 50);
            Panel1.Radius = 20;
            Panel1.Size = new System.Drawing.Size(652, 769);
            Panel1.TabIndex = 104;
            // 
            // ControlBox
            // 
            ControlBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ControlBox.CloseHoverBackColor = System.Drawing.Color.FromArgb(183, 40, 40);
            ControlBox.CloseHoverForeColor = System.Drawing.Color.White;
            ControlBox.CloseNormalForeColor = System.Drawing.Color.Gray;
            ControlBox.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            ControlBox.DisabledForeColor = System.Drawing.Color.DimGray;
            ControlBox.IsDerivedStyle = true;
            ControlBox.Location = new System.Drawing.Point(582, 2);
            ControlBox.MaximizeBox = true;
            ControlBox.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(238, 238, 238);
            ControlBox.MaximizeHoverForeColor = System.Drawing.Color.Gray;
            ControlBox.MaximizeNormalForeColor = System.Drawing.Color.Gray;
            ControlBox.MinimizeBox = true;
            ControlBox.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(238, 238, 238);
            ControlBox.MinimizeHoverForeColor = System.Drawing.Color.Gray;
            ControlBox.MinimizeNormalForeColor = System.Drawing.Color.Gray;
            ControlBox.Name = "ControlBox";
            ControlBox.Size = new System.Drawing.Size(100, 25);
            ControlBox.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            ControlBox.StyleManager = null;
            ControlBox.TabIndex = 105;
            ControlBox.Text = "metroControlBox1";
            ControlBox.ThemeAuthor = "Taiizor";
            ControlBox.ThemeName = "MetroLight";
            // 
            // WindowPay
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackgroundColor = System.Drawing.Color.Black;
            ClientSize = new System.Drawing.Size(682, 839);
            Controls.Add(ControlBox);
            Controls.Add(Panel1);
            Controls.Add(bigLabel3);
            Name = "WindowPay";
            SmallLineColor1 = System.Drawing.Color.Black;
            SmallLineColor2 = System.Drawing.Color.Black;
            Style = ReaLTaiizor.Enum.Metro.Style.Dark;
            TextColor = System.Drawing.Color.White;
            ThemeName = "MetroDark";
            FormClosed += WindowPay_FormClosed;
            Load += WindowPay_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ReaLTaiizor.Controls.BigLabel bigLabel3;
        private CustomPanel Panel1;
        private ReaLTaiizor.Controls.MetroControlBox ControlBox;
    }
}