using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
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
using System.Windows.Media.Media3D;
using static BankApplication.DataBase;

namespace BankApplication
{
    public partial class WindowPay : MetroForm
    {
        private IPay Source { get; }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        public WindowPay(IPay source)
        {
            InitializeComponent();
            DoubleBuffered = true;

            int preference = DWMWCP_ROUND;
            DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));

            Source = source;
        }

        #region Отрисовка кнопок
        private void DrawButtons()
        {
            //while (PanelCategories.Controls.Count > 0) PanelCategories.Controls[0]?.Dispose();
        }
        #endregion

        #region Загрузка формы
        private async void WindowPay_Load(object sender, EventArgs e)
        {
            try
            {
                
            }
            catch
            {
                throw;
            }
        }
        #endregion

        private void WindowPay_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
