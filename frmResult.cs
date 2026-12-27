using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace word_spark_assets
{
    public partial class frmResult : Form
    {
        private bool isWin;
        private string Info;
        private string word;
        private int attempts;
        private string difficulty;

        public frmResult()
        {
            InitializeComponent();
        }

        public frmResult(bool win, string theWord, int tries, string level, string info) : this()
        {
            isWin = win;
            word = theWord;
            attempts = tries;
            difficulty = level;
            Info = info;
        }

        private void frmResult_Load(object sender, EventArgs e)
        {
            if (isWin)
            {
                pbWinOrLose.Image = Properties.Resources.trophy;
                this.BackColor = Color.FromArgb(255, 246, 236);

            }
            else
            {
                pbWinOrLose.Image = Properties.Resources.sad_face;
                this.BackColor = Color.FromArgb(255, 237, 234);
            }

            lblTitle.Text = isWin ? "You Win!" : "Game Over";
            lblTitle.ForeColor = ColorTranslator.FromHtml(isWin ? "#52CBA0" : "#FF3B4E");

            lblWord.Text = word;
            lblAttempts.Text = Info;

        }

        //buttons
        private void btnPlayAgain_MouseEnter(object sender, EventArgs e)
        {
            btnPlayAgain.BackgroundImage = Properties.Resources.play_again_hover;
        }

        private void btnPlayAgain_MouseLeave(object sender, EventArgs e)
        {
            btnPlayAgain.BackgroundImage = Properties.Resources.play_again;
        }

        private void btnPlayAgain_MouseUp(object sender, MouseEventArgs e)
        {
            btnPlayAgain.BackgroundImage = Properties.Resources.play_again_hover;
        }

        private void btnPlayAgain_MouseDown(object sender, MouseEventArgs e)
        {
            btnPlayAgain.BackgroundImage = Properties.Resources.play_again_pressed;
        }

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            int wordLength;
            int seconds;

            this.Hide();
            this.Close();

            frmGameScreen StartNewGame = new frmGameScreen();
            if (difficulty == "Easy")
            {
                wordLength = 5;
                seconds = 5 * 60;
                difficulty = "Easy";
            }
            else if (difficulty == "Medium")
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
            StartNewGame.WordLength = wordLength;
            StartNewGame.Seconds = seconds;
            StartNewGame.Difficulty = difficulty;

            StartNewGame.ShowDialog();
        }



        private void btnMainMenu_MouseEnter(object sender, EventArgs e)
        {
            btnMainMenu.BackgroundImage = Properties.Resources.main_menu_hover;
        }

        private void btnMainMenu_MouseLeave(object sender, EventArgs e)
        {
            btnMainMenu.BackgroundImage = Properties.Resources.main_menu;
        }

        private void btnMainMenu_MouseUp(object sender, MouseEventArgs e)
        {
            btnMainMenu.BackgroundImage = Properties.Resources.main_menu_hover;
        }

        private void btnMainMenu_MouseDown(object sender, MouseEventArgs e)
        {
            btnMainMenu.BackgroundImage = Properties.Resources.main_menu_pressed;
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblAttempts_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
