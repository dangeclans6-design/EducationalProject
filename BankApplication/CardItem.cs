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
        private readonly (string Text, int Width, TypeButtonCardItem TypeAction)[] buttonsData =
        [
            ("Пополнить", 95, TypeButtonCardItem.Replenish),
            ("Оплатить", 95, TypeButtonCardItem.Pay),
            ("Перевести", 95, TypeButtonCardItem.Transfer),
            ("Реквизиты", 95, TypeButtonCardItem.Requisites),
            ("Заблокировать", 115, TypeButtonCardItem.BlockCard)
        ];

        public event Action<BankCard, TypeButtonCardItem> ActionClicked;

        public CardItem(BankCard card)
        {
            InitializeComponent();

            Card = card;            
        }

        private void RenderButtonCard()
        {
            int x = 10;
            int y = Panel1.Height - 34;

            Panel1.SuspendLayout();

            foreach (var (text, width, typeAction) in buttonsData)
            {                
                bool isDanger = text == "Заблокировать";

                var button = new CustomFlatButton()
                {
                    Text = text,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = ButtonFont,
                    ForeColor = isDanger ? Color.IndianRed : Color.Gainsboro,
                    Radius = 4,
                    MainColor = Color.FromArgb(15, 15, 15),
                    PenColor = Color.FromArgb(15, 15, 15),
                    HoverColor = isDanger ? Color.FromArgb(130, 35, 35) : Color.FromArgb(50, 50, 58),
                    PressedColor = Color.FromArgb(20, 20, 24),
                    ForeColorIsHover = Color.White,
                    ForeColorIsPressed = Color.White,
                    AnimationSpeed = 0.12f,
                    Size = new Size(width, 25),
                    Location = new Point(x, y),
                };

                button.Click += (s, e) => ActionClicked?.Invoke(Card, typeAction);

                Panel1.Controls.Add(button);                
                x += width + 13;
            }

            Panel1.ResumeLayout();
        }

        private void TestFunc(object s, EventArgs e)
        {
            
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
    }
}
