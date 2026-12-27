using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace word_spark_assets
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // Play Game
        private void btnPlayGame_MouseEnter(object sender, EventArgs e)
        {
            btnPlayGame.BackgroundImage = Properties.Resources.play_game_hover;
        }

        private void btnPlayGame_MouseLeave(object sender, EventArgs e)
        {
            btnPlayGame.BackgroundImage = Properties.Resources.play_game;
        }

        private void btnPlayGame_MouseDown(object sender, MouseEventArgs e)
        {
            btnPlayGame.BackgroundImage = Properties.Resources.play_game_pressed;
        }

        private void btnPlayGame_MouseUp(object sender, MouseEventArgs e)
        {
            btnPlayGame.BackgroundImage = Properties.Resources.play_game_hover;
        }

        // How To Play
        private void btnHowToPlay_MouseEnter(object sender, EventArgs e)
        {
            btnHowToPlay.BackgroundImage = Properties.Resources.how_to_play_hover;
        }

        private void btnHowToPlay_MouseLeave(object sender, EventArgs e)
        {
            btnHowToPlay.BackgroundImage = Properties.Resources.how_to_play;
        }

        private void btnHowToPlay_MouseDown(object sender, MouseEventArgs e)
        {
            btnHowToPlay.BackgroundImage = Properties.Resources.how_to_play_pressed;
        }

        private void btnHowToPlay_MouseUp(object sender, MouseEventArgs e)
        {
            btnHowToPlay.BackgroundImage = Properties.Resources.how_to_play_hover;
        }

        // Exit
        private void btnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackgroundImage = Properties.Resources.exit_hover;
        }

        private void btnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackgroundImage = Properties.Resources.exit;
        }

        private void btnExit_MouseDown(object sender, MouseEventArgs e)
        {
            btnExit.BackgroundImage = Properties.Resources.exit_pressed;
        }

        private void btnExit_MouseUp(object sender, MouseEventArgs e)
        {
            btnExit.BackgroundImage = Properties.Resources.exit_hover;
        }


        // MainMenu
        private void btnPlayGame_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm1 = new frmSetup();
            frm1.ShowDialog();
            this.Show();
        }

        private void btnHowToPlay_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm1 = new frmHowToPlay();
            frm1.ShowDialog();
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}

