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
    public partial class frmSetup : Form
    {

        public frmSetup()
        {
            InitializeComponent();
        }

        private void frmSetup_Load(object sender, EventArgs e)
        {
            rbEasy.Checked = true;
        }

        private void btnStartGame_MouseEnter(object sender, EventArgs e)
        {
            btnStartGame.BackgroundImage = Properties.Resources.start_game_hover;
        }

        private void btnStartGame_MouseLeave(object sender, EventArgs e)
        {
            btnStartGame.BackgroundImage = Properties.Resources.start_game;
        }

        private void btnStartGame_MouseUp(object sender, MouseEventArgs e)
        {
            btnStartGame.BackgroundImage = Properties.Resources.start_game_hover;
        }

        private void btnStartGame_MouseDown(object sender, MouseEventArgs e)
        {
            btnStartGame.BackgroundImage = Properties.Resources.start_game_pressed;
        }

        private void btnBack_MouseEnter(object sender, EventArgs e)
        {
            btnBack.BackgroundImage = Properties.Resources.back_hover;
        }

        private void btnBack_MouseLeave(object sender, EventArgs e)
        {
            btnBack.BackgroundImage = Properties.Resources.back;
        }

        private void btnBack_MouseUp(object sender, MouseEventArgs e)
        {
            btnBack.BackgroundImage = Properties.Resources.back_hover;
        }

        private void btnBack_MouseDown(object sender, MouseEventArgs e)
        {
            btnBack.BackgroundImage = Properties.Resources.back_pressed;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            int wordLength;
            int seconds;
            string difficulty;

            if (rbEasy.Checked)
            {
                wordLength = 5;
                seconds = 5 * 60;
                difficulty = "Easy";
            }
            else if (rbMedium.Checked)
            {
                wordLength = 6;
                seconds = 4 * 60;
                difficulty = "Medium";
            }
            else
            {
                wordLength = 7;
                seconds = 3 * 60;
                difficulty = "Hard";
            }

            this.Hide();
            frmGameScreen game = new frmGameScreen();
            game.WordLength = wordLength;
            game.Seconds = seconds;
            game.Difficulty = difficulty;
            game.ShowDialog();
        }
    }
}
