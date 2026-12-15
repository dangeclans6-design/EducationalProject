using ReaLTaiizor.Forms;
using ReaLTaiizor.Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankApplication
{
    public partial class Auth : MetroForm
    {
        private int count = 1;      // Количество попыток
        public Auth()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        //--------------------[Кнопка "Войти"]---------------------//
        private async void GoAuth_Click(object sender, EventArgs e)
        {
            string login = login_auth.Text.Trim();              // Введенный пользователем логин
            string password = password_auth.Text.Trim();        // Введенный пользователем пароль

            try
            {
                var clientData = await DataBase.CheckPasswordAndOutDataClient(login);

                if (clientData.Login == null)
                {
                    MessageBox.Show($"Вы ввели неверный логин.", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (clientData.Password != password)
                {
                    MessageBox.Show($"Вы ввели неверный пароль!", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                }

                var currentClient = await Client.CreateClientAsync(clientData);

                Session.CurrentClient = currentClient;                

                MessageBox.Show($"Вы успешно авторизировались!", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClientMenu clientMenu = new();
                Hide();
                clientMenu.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        //--------------------[Кнопка "Назад"]---------------------//
        private void BackAuthClick(object sender, EventArgs e)
        {
            Hide();
            StartWindow window1 = new();
            window1.Show();
        }

        //--------------------[Кнопка "Закрыть"]---------------------//
        private void CloseAuth_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
