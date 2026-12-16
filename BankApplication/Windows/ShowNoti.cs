using ReaLTaiizor.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankApplication.Windows
{
    public partial class ShowNoti : MetroForm
    {
        public ShowNoti()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        //--------------------[Кнопка "Закрыть"]--------------------//
        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Text1_Click(object sender, EventArgs e)
        {

        }
    }
}
