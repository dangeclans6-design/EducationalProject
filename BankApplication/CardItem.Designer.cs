namespace BankApplication
{
    partial class CardItem
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            customPanel1 = new CustomPanel();
            NumberPaymentCard = new System.Windows.Forms.Label();
            StatusCard = new System.Windows.Forms.Label();
            BalanceCard = new System.Windows.Forms.Label();
            NameCard = new System.Windows.Forms.Label();
            customPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // customPanel1
            // 
            customPanel1.BackColor = System.Drawing.Color.Transparent;
            customPanel1.Controls.Add(NumberPaymentCard);
            customPanel1.Controls.Add(StatusCard);
            customPanel1.Controls.Add(BalanceCard);
            customPanel1.Controls.Add(NameCard);
            customPanel1.Location = new System.Drawing.Point(0, 0);
            customPanel1.MainColor = System.Drawing.Color.Black;
            customPanel1.Name = "customPanel1";
            customPanel1.PenColor = System.Drawing.Color.FromArgb(50, 50, 50);
            customPanel1.Radius = 10;
            customPanel1.Size = new System.Drawing.Size(490, 150);
            customPanel1.TabIndex = 0;
            // 
            // NumberPaymentCard
            // 
            NumberPaymentCard.AutoSize = true;
            NumberPaymentCard.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            NumberPaymentCard.ForeColor = System.Drawing.Color.Beige;
            NumberPaymentCard.Location = new System.Drawing.Point(19, 85);
            NumberPaymentCard.Name = "NumberPaymentCard";
            NumberPaymentCard.Size = new System.Drawing.Size(53, 25);
            NumberPaymentCard.TabIndex = 3;
            NumberPaymentCard.Text = "Счет";
            // 
            // StatusCard
            // 
            StatusCard.AutoSize = true;
            StatusCard.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            StatusCard.ForeColor = System.Drawing.Color.Beige;
            StatusCard.Location = new System.Drawing.Point(337, 78);
            StatusCard.Name = "StatusCard";
            StatusCard.Size = new System.Drawing.Size(85, 32);
            StatusCard.TabIndex = 2;
            StatusCard.Text = "Статус";
            // 
            // BalanceCard
            // 
            BalanceCard.AutoSize = true;
            BalanceCard.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            BalanceCard.ForeColor = System.Drawing.Color.Beige;
            BalanceCard.Location = new System.Drawing.Point(16, 11);
            BalanceCard.Name = "BalanceCard";
            BalanceCard.Size = new System.Drawing.Size(92, 32);
            BalanceCard.TabIndex = 1;
            BalanceCard.Text = "Баланс";
            // 
            // NameCard
            // 
            NameCard.AutoSize = true;
            NameCard.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            NameCard.ForeColor = System.Drawing.Color.Beige;
            NameCard.Location = new System.Drawing.Point(19, 61);
            NameCard.Name = "NameCard";
            NameCard.Size = new System.Drawing.Size(63, 25);
            NameCard.TabIndex = 0;
            NameCard.Text = "Карта";
            // 
            // CardItem
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(customPanel1);
            Margin = new System.Windows.Forms.Padding(2);
            Name = "CardItem";
            Size = new System.Drawing.Size(490, 150);
            Load += CardItem_Load;
            customPanel1.ResumeLayout(false);
            customPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CustomPanel customPanel1;
        private System.Windows.Forms.Label BalanceCard;
        private System.Windows.Forms.Label NameCard;
        private System.Windows.Forms.Label StatusCard;
        private System.Windows.Forms.Label NumberPaymentCard;
    }
}
