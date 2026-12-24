using System.Runtime.InteropServices;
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
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        public Auth()
        {
            InitializeComponent();
            DoubleBuffered = true;

            int preference = DWMWCP_ROUND;
            DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
        }

        #region Войти (GoAuth)
        private async void GoAuth_Click(object sender, EventArgs e)
        {
            string login = login_auth.TextButton.Trim();              // Введенный пользователем логин
            string password = password_auth.TextButton.Trim();        // Введенный пользователем пароль

            try
            {
                var clientData = await DataBase.CheckPasswordAndOutDataClientAsync(login);

                //await TryReg.TryLoginAuthAsync(login);
                //TryReg.TryPasswordReg(password);

                if (clientData.Password == null)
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

                //MessageBox.Show($"{currentClient.Cards[0].Balance}", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClientMenu clientMenu = new(currentClient);
                Hide();
                clientMenu.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region Назад (BackAuth)
        private void BackAuth_Click(object sender, EventArgs e)
        {
            Hide();
            StartWindow window1 = new();
            window1.Show();
        }
        #endregion
    }
}
