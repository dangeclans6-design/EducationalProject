using ReaLTaiizor.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

namespace BankApplication
{
    public partial class CardItem : UserControl
    {
        private BankCard Card { get; init; }
        private readonly Font ButtonFont = new("Segoe UI", 10.5f);
        private readonly (string Text, int Width)[] buttonsData =
        [
            ("Пополнить", 95),
            ("Оплатить", 95),
            ("Перевести", 95),
            ("Реквизиты", 95),
            ("Заблокировать", 115)
        ];


        public CardItem(BankCard card)
        {
            InitializeComponent();

            Card = card;

            #region Отрисовка кнопок для карт
            //if (currentItem is IBankCard card)
            //{
            //    NameTarget.Text = "Карта";
            //    NumberTarget.Text = $"Номер: {card.CardNumber}";
            //    BalanceTarget.Text = $"{card.Balance} ₽";
            //    StatusTarget.Text = $"{card.Status}";

            //    if (card.Status == CardStatus.Active) StatusTarget.ForeColor = Color.Green;
            //    if (card.Status == CardStatus.Frozen) StatusTarget.ForeColor = Color.Tan;
            //    if (card.Status == CardStatus.Closed) StatusTarget.ForeColor = Color.Red;

            //    int walk = 10;
            //    foreach (var nameButton in NameButtonForCard)
            //    {
            //        var button = new ReaLTaiizor.Controls.Button()
            //        {
            //            BackColor = Color.Transparent,
            //            BorderColor = Color.FromArgb(32, 34, 37),
            //            EnteredColor = Color.FromArgb(32, 34, 37),
            //            EnteredBorderColor = nameButton switch
            //            {
            //                "Заблокировать" => Color.Maroon,
            //                "Реквизиты" => Color.LightGray,
            //                _ => Color.Tan
            //            },
            //            PressedBorderColor = nameButton switch
            //            {
            //                "Заблокировать" => Color.Maroon,
            //                "Реквизиты" => Color.LightGray,
            //                _ => Color.Tan
            //            },
            //            PressedColor = nameButton switch
            //            {
            //                "Заблокировать" => Color.Maroon,
            //                "Реквизиты" => Color.LightGray,
            //                _ => Color.Tan
            //            },

            //            Size = new Size(103, 30),
            //            Text = nameButton,
            //            Font = new Font("Segoe UI", 10f),

            //            Tag = nameButton,
            //        };

            //        button.Location = new Point(walk, height - button.Size.Height - 10);
            //        button.Click += CardItemButton_Click;

            //        MainPanel.Controls.Add(button);
            //        walk += button.Size.Width + 10; // Шаг кнопки 
            //    }

            //}
            #endregion            
        }

        private void RenderButtonCard()
        {
            int x = 10;
            int y = Panel1.Height - 34;

            Panel1.SuspendLayout();

            foreach (var (text, width) in buttonsData)
            {                
                bool isDanger = text == "Заблокировать";

                var button = new CustomFlatButton()
                {
                    Text = text,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = ButtonFont,
                    ForeColor = isDanger ? Color.IndianRed : Color.DimGray,
                    Radius = 2,
                    MainColor = Color.FromArgb(15, 15, 15),
                    PenColor = Color.FromArgb(15, 15, 15),
                    HoverColor = isDanger ? Color.FromArgb(130, 35, 35) : Color.FromArgb(50, 50, 58),
                    PressedColor = Color.FromArgb(20, 20, 24),
                    ForeColorIsHover = Color.White,
                    ForeColorIsPressed = Color.White,
                    AnimationSpeed = 0.12f,
                    Size = new Size(width, 25),
                    Location = new Point(x, y),
                    Tag = text
                };

                Panel1.Controls.Add(button);
                x += width + 13;
            }

            Panel1.ResumeLayout();
        }

        private void CardItem_Load(object sender, EventArgs e)
        {
            try
            {
                BalanceCard.Text = $"{Card.Balance} рублей";
                NameCard.Text = Card.Name;
                NumberPaymentCard.Text = Card.PaymentAccountCard.Name;
                StatusCard.Text = Card.Status switch
                {
                    CardStatus.Active => "Активна",
                    CardStatus.Closed => "Закрыта",
                    _ => "Заморожена"
                };

                StatusCard.ForeColor = Card.Status switch
                {
                    CardStatus.Active => Color.Green,
                    CardStatus.Closed => Color.Red,
                    _ => Color.White
                };

                RenderButtonCard();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }            
        }

        #region Делегаты
        public event Action<ITarget> OnReplenishButton;
        public event Action<ISource> OnPayButton;
        public event Action<ITransfer> OnTransferButton;
        public event Action<ISource> OnRequisitesButton;
        #endregion

        private void CardItemButton_Click(object sender, EventArgs e)
        {
            //var clickButton = (Control)sender;
            //var nameButton = clickButton.Tag?.ToString();

            //if (CurrentItem is IBankCard card)
            //{
            //    if (card.Status != CardStatus.Active) throw new Exception($"Карта на данный момент недоступна. Причина: {card.Reason}.");

            //    if (nameButton == "Пополнить") OnReplenishButton?.Invoke(card);
            //    else if (nameButton == "Оплатить") OnPayButton?.Invoke(card);
            //    else if (nameButton == "Перевести") OnTransferButton?.Invoke(card);
            //    else if (nameButton == "Заблокировать") MessageBox.Show("Пока пусто");

            //}
            //else if (CurrentItem is PaymentAccount payment)
            //{
            //    if (payment.Status != CardStatus.Active) throw new Exception($"Счет на данный момент недоступен. Причина: {payment.Reason}.");

            //    if (nameButton == "Пополнить") OnReplenishButton?.Invoke(payment);
            //    else if (nameButton == "Оплатить") OnPayButton?.Invoke(payment);
            //    else if (nameButton == "Перевести") OnTransferButton?.Invoke(payment);
            //    else if (nameButton == "Реквизиты") OnRequisitesButton?.Invoke(payment);
            //    else if (nameButton == "Заблокировать") MessageBox.Show("Пока пусто");
            //}
        }
    }
}
