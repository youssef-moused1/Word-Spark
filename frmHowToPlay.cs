using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace word_spark_assets
{
    public partial class frmHowToPlay : Form
    {
        public frmHowToPlay()
        {
            InitializeComponent();
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackToMenu_MouseEnter(object sender, EventArgs e)
        {
            btnBackToMenu.BackgroundImage = Properties.Resources.back_to_menu_hover;
        }

        private void btnBackToMenu_MouseLeave(object sender, EventArgs e)
        {
            btnBackToMenu.BackgroundImage = Properties.Resources.back_to_menu;
        }

        private void btnBackToMenu_MouseUp(object sender, MouseEventArgs e)
        {
            btnBackToMenu.BackgroundImage = Properties.Resources.back_to_menu_hover;
        }

        private void btnBackToMenu_MouseDown(object sender, MouseEventArgs e)
        {
            btnBackToMenu.BackgroundImage = Properties.Resources.back_to_menu_pressed;
        }
    }
}
