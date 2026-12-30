//using BankApplication.Windows;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Design.Metro;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Windows.Navigation;
using static System.Windows.Forms.DataFormats;

namespace BankApplication
{
    public partial class ClientMenu : MetroForm
    {
        private Client CurrentClient { get; init; }


        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;


        public ClientMenu(Client currentClient)
        {
            InitializeComponent();
            DoubleBuffered = true;

            int preference = DWMWCP_ROUND;
            DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));

            CurrentClient = currentClient;
        }

        #region Мои карты
        private void MyCardsButton_Click(object sender, EventArgs e)
        {
            //PanelPayment.Visible = false;

            //while (PanelPayment.Controls.Count > 0) PanelCards.Controls[0].Dispose();

            //int y_card = 10;

            //foreach (IBankCard card in currentClient.Cards)
            //{
            //    CardItem item = new(card);

            //    PanelCards.Controls.Add(item);
            //    item.Location = new Point((PanelCards.Width - item.Width) / 2, y_card);

            //    item.OnReplenishButton += OpenReplenishWindow;
            //    item.OnPayButton += OpenPayhWindow;
            //    item.OnTransferButton += OpenTransferhWindow;

            //    y_card += item.Height + 30;
            //}

            //PanelCards.Visible = true;
        }
        #endregion

        #region Мои счета
        private void MyPaymentAccountButton_Click(object sender, EventArgs e)
        {
            //PanelCards.Visible = false;

            //while (PanelCards.Controls.Count > 0) PanelCards.Controls[0].Dispose();

            //int y_payment = 10;

            //foreach (PaymentAccount payment in currentClient.PaymentAccounts)
            //{
            //    CardItem item = new(payment);

            //    PanelPayment.Controls.Add(item);
            //    item.Location = new Point((PanelCards.Width - item.Width) / 2, y_payment);

            //    item.OnReplenishButton += OpenReplenishWindow;
            //    item.OnPayButton += OpenPayhWindow;
            //    item.OnTransferButton += OpenTransferhWindow;
            //    item.OnRequisitesButton += OpenRequisieshWindow;

            //    y_payment += item.Height + 30;
            //}

            //PanelPayment.Visible = true;
        }
        #endregion

        #region Функции для делегатов
        //private void OpenReplenishWindow(ITarget currentTarget)
        //{
        //    WindowReplenish wr = new(currentTarget);
        //    wr.ShowDialog();
        //    UpdateList();
        //}
        //private void OpenPayhWindow(ISource currentSource)
        //{
        //    WindowPay wr = new(currentSource);
        //    wr.ShowDialog();
        //    UpdateList();
        //}

        //private void OpenTransferhWindow(ITransfer currentSource)
        //{
        //    TransferWindow wr = new(currentSource);
        //    wr.ShowDialog();
        //    UpdateList();
        //}

        //private void OpenRequisieshWindow(ISource currentSource)
        //{
        //    Requisites wr = new(currentSource);
        //    wr.ShowDialog();
        //    UpdateList();
        //}
        #endregion

        #region Обновление спика карт / счетов UpdateList()
        private void UpdateList()
        {
            //PanelCards.Controls.Clear();
            //PanelPayment.Controls.Clear();

            //int y = 10;
            //int y_payment = 10;
            //foreach (IBankCard card in currentClient.Cards)
            //{
            //    CardItem item = new(card);

            //    PanelCards.Controls.Add(item);
            //    item.Location = new Point((PanelCards.Width - item.Width) / 2, y);

            //    item.OnReplenishButton += OpenReplenishWindow;
            //    item.OnPayButton += OpenPayhWindow;
            //    item.OnTransferButton += OpenTransferhWindow;

            //    y += item.Height + 30;
            //}
            //foreach (PaymentAccount paymant in currentClient.PaymentAccounts)
            //{
            //    CardItem item = new(paymant);

            //    PanelPayment.Controls.Add(item);
            //    item.Location = new Point((PanelCards.Width - item.Width) / 2, y_payment);

            //    item.OnReplenishButton += OpenReplenishWindow;
            //    item.OnPayButton += OpenPayhWindow;
            //    item.OnTransferButton += OpenTransferhWindow;
            //    item.OnRequisitesButton += OpenRequisieshWindow;

            //    y_payment += item.Height + 30;
            //}
        }
        #endregion

        private void RenderCards()
        {
            int step = 90;
            int padding = 20;

            foreach (var oldCard in Panel1.Controls.OfType<CardItem>()?.ToList())
            {
                Panel1.Controls.Remove(oldCard);
                oldCard.Dispose();
            }

            if (CurrentClient.Cards == null) return;

            Panel1.SuspendLayout();

            foreach (BankCard cards in CurrentClient.Cards)
            {
                var cardItem = new CardItem(cards)
                {
                    Location = new Point(padding, step)
                };

                cardItem.ActionClicked += ItemButton_Click;

                Panel1.Controls.Add(cardItem);                
                step += (cardItem.Height + 20);
            }

            Panel1.ResumeLayout();
        }

        private void ClientMenu_Load(object sender, EventArgs e)
        {
            RenderCards();
        }

        private void ItemButton_Click(BankCard card, TypeButtonCardItem typeAction)
        {
            switch (typeAction)
            {
                case TypeButtonCardItem.Replenish:
                    {

                        break;
                    }                    
                case TypeButtonCardItem.Pay:
                    {
                        if (card is not IPay payableCard) return;

                        using var wp = new WindowPay(payableCard);
                        wp.ShowDialog();

                        break;
                    }
                case TypeButtonCardItem.Transfer:
                    {
                        break;
                    }
                case TypeButtonCardItem.Requisites:
                    {
                        break;
                    }
                case TypeButtonCardItem.BlockCard:
                    {
                        break;
                    }
            }
        }

        private void ClientMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
