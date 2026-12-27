using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;

namespace word_spark_assets
{
    public partial class frmGameScreen : Form
    {
        public frmGameScreen()
        {
            InitializeComponent();
        }

        public int WordLength = 5;
        public int Seconds = 300;
        public string Difficulty = "Easy";
        public short Attempts = 1;

        private List<TextBox> letterBoxes = new List<TextBox>();

        private List<string> words;
        private string secretWord;
        private Random rnd = new Random();

        private string lockedGuess = "";
        private int[] lockedState = new int[0];
        private Timer revealTimer = new Timer();
        private bool won = false;
        private string infoText = "";

        private int startSeconds = 300;
        private Color timerBack;
        private Color timerFore;

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void BuildLetterBoxes()
        {
            pnlWord.Controls.Clear();
            letterBoxes.Clear();

            int n = Math.Max(1, WordLength);
            int size = 54;
            int gap = 7;
            int total = n * size + (n - 1) * gap;
            int startX = Math.Max(0, (pnlWord.Width - total) / 2);
            int y = 22;

            for (int i = 0; i < n; i++)
            {
                var box = new TextBox
                {
                    Size = new Size(size, size),
                    Location = new Point(startX + i * (size + gap), y),
                    MaxLength = 1,
                    ReadOnly = true,
                    TabStop = false,
                    TextAlign = HorizontalAlignment.Center,
                    BackColor = Color.White,
                    ForeColor = ColorTranslator.FromHtml("#1E1042"),
                    Font = new Font("Segoe UI", 22, FontStyle.Bold),
                    BorderStyle = BorderStyle.None
                };

                pnlWord.Controls.Add(box);
                letterBoxes.Add(box);
            }

            pnlWord.Invalidate();
        }

        private void SyncBoxesWithGuess()
        {
            string text = lockedGuess != "" ? lockedGuess : txtGuess.Text.ToUpper();

            for (int i = 0; i < letterBoxes.Count; i++)
            {
                letterBoxes[i].Text = i < text.Length ? text[i].ToString() : string.Empty;

                string hex = "#FFFFFF";

                if (lockedGuess != "" && i < lockedState.Length)
                {
                    if (lockedState[i] == 2) hex = "#12C48B";        // صح في مكانه
                    else if (lockedState[i] == 1) hex = "#F5B301";   // صح في مكان تاني
                    else hex = "#9AA0B4";                            // مش موجود
                }

                letterBoxes[i].BackColor = ColorTranslator.FromHtml(hex);
                letterBoxes[i].ForeColor = lockedGuess != "" ? Color.White : ColorTranslator.FromHtml("#1E1042");
            }

            pnlWord.Invalidate();
        }

        private int[] ScoreGuess(string guess, out int rightPlace, out int rightLetter, out int wrong)
        {
            rightPlace = 0;
            rightLetter = 0;
            wrong = 0;

            char[] secret = secretWord.ToCharArray();
            bool[] used = new bool[secret.Length];
            int[] state = new int[guess.Length];

            // 1) الحرف الصح في المكان الصح
            for (int i = 0; i < guess.Length; i++)
            {
                if (i < secret.Length && guess[i] == secret[i])
                {
                    state[i] = 2;
                    used[i] = true;
                    rightPlace++;
                }
            }

            // 2) الحرف موجود بس في مكان تاني
            for (int i = 0; i < guess.Length; i++)
            {
                if (state[i] == 2)
                    continue;

                bool found = false;

                for (int j = 0; j < secret.Length; j++)
                {
                    if (!used[j] && secret[j] == guess[i])
                    {
                        used[j] = true;
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    state[i] = 1;
                    rightLetter++;
                }
                else
                {
                    state[i] = 0;
                    wrong++;
                }
            }

            return state;
        }

        private void DisableWrongLetters(string guess, int[] state)
        {
            for (int i = 0; i < guess.Length; i++)
            {
                if (state[i] == 0)
                    DisableKey(guess[i]);
            }
        }

        private void DisableKey(char ch)
        {
            foreach (Button b in AllButtons(this))
            {
                if (b.Tag == null)
                    continue;

                string tag = b.Tag.ToString().ToUpper();

                if (tag.Length == 1 && tag[0] == ch)
                {
                    b.Enabled = false;
                    b.BackColor = ColorTranslator.FromHtml("#E7E4EF");
                    b.ForeColor = ColorTranslator.FromHtml("#A9A2BD");
                }
            }
        }

        private IEnumerable<Button> AllButtons(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button b)
                    yield return b;

                foreach (Button inner in AllButtons(c))
                    yield return inner;
            }
        }

        private void btnNewWord_Click(object sender, EventArgs e)
        {
            NewRound();
        }

        private void btnGiveUp_Click(object sender, EventArgs e)
        {
            StartReveal(false, "You gave up · " + Attempts + " of 10 used");
        }

        private void NewRound()
        {
            StartRound();

            Attempts = 0;
            lblAttempts.Text = "Attempts " + Attempts + " / 10";

            ResetCounters();
            ResetKeyboard();

            lockedGuess = "";
            lockedState = new int[0];

            txtGuess.Clear();
            SyncBoxesWithGuess();

            Seconds = startSeconds;
            lblTimer.Text = "Time " + TimeSpan.FromSeconds(Seconds).ToString(@"m\:ss");
            lblTimer.BackColor = timerBack;
            lblTimer.ForeColor = timerFore;

            revealTimer.Stop();
            tmTimer.Enabled = true;
            txtGuess.Focus();
        }

        private void ResetKeyboard()
        {
            foreach (Button b in AllButtons(this))
            {
                if (b.Tag == null)
                    continue;

                if (b.Tag.ToString().Length != 1)
                    continue;

                b.Enabled = true;
                b.BackColor = Color.FromArgb(255, 246, 236);
                b.ForeColor = Color.FromArgb(30, 16, 66);
            }
        }

        private void StartReveal(bool isWin, string info)
        {
            won = isWin;
            infoText = info;
            tmTimer.Stop();

            // نعرض الكلمة الصح
            lockedGuess = secretWord;
            lockedState = new int[secretWord.Length];

            for (int i = 0; i < lockedState.Length; i++)
                lockedState[i] = 2;

            txtGuess.Clear();
            SyncBoxesWithGuess();

            revealTimer.Start();   // 3 ثواني وبعدها فورم النتيجة
        }

        private void revealTimer_Tick(object sender, EventArgs e)
        {
            revealTimer.Stop();

            // ================== فورم النتيجة ==================
            frmResult result = new frmResult(won, secretWord, Attempts, Difficulty, infoText);
            this.Hide();
            this.Close();
            result.ShowDialog();
            // ==================================================
        }

        private List<string> LoadWords(string level)
        {
            string path = Path.Combine(Application.StartupPath, level.ToLower() + ".txt");

            if (!File.Exists(path))
            {
                MessageBox.Show("file not found:\n" + path);
                return new List<string>();
            }

            List<string> list = new List<string>();

            foreach (string line in File.ReadAllLines(path))
            {
                if (line.Trim() != "")
                    list.Add(line.Trim().ToUpper());
            }

            return list;
        }

        private void StartRound()
        {
            if (words == null || words.Count == 0)
            {
                MessageBox.Show("you have done all the words in this difficulty.");
                return;
            }
            int index = rnd.Next(words.Count);
            secretWord = words[index];
            words.RemoveAt(index);
            toolStripMenuItem1.Text = secretWord;
        }

        private void SubmitGuess()
        {
            if (lockedGuess != "")
                return;

            string guess = txtGuess.Text.Trim().ToUpper();

            if (guess.Length != WordLength)
                return;

            int rightPlace, rightLetter, wrong;
            lockedState = ScoreGuess(guess, out rightPlace, out rightLetter, out wrong);
            lockedGuess = guess;

            ShowCounters(rightPlace, rightLetter, wrong);
            DisableWrongLetters(guess, lockedState);

            Attempts++;
            lblAttempts.Text = "Attempts " + Attempts + " / 10";

            txtGuess.Clear();
            SyncBoxesWithGuess();

            if (guess == secretWord)
            {
                StartReveal(true, "Solved in " + Attempts + " of 10 guesses · " +
                    TimeSpan.FromSeconds(Seconds).ToString(@"m\:ss") + " left");
                return;
            }

            if (Attempts >= 10)
            {
                StartReveal(false, "Out of guesses · " + Attempts + " of 10 used");
            }
        }

        private void ShowCounters(int rightPlace, int rightLetter, int wrong)
        {
            lblCorrect.Text = rightPlace.ToString();
            lblMisplaced.Text = rightLetter.ToString();
            lblWrong.Text = wrong.ToString();
        }

        private void ResetCounters()
        {
            lblCorrect.Text = "0";
            lblMisplaced.Text = "0";
            lblWrong.Text = "0";
        }

        private void pnlWord_Paint(object sender, PaintEventArgs e)
        {
            foreach (var box in letterBoxes)
            {
                var r = new Rectangle(box.Left - 2, box.Top - 2, box.Width + 3, box.Height + 3);
                bool filled = box.Text.Length > 0;
                int index = letterBoxes.IndexOf(box);
                string hex = filled ? "#12C48B" : "#E4D9FA";

                if (lockedGuess != "" && index < lockedState.Length)
                {
                    if (lockedState[index] == 2) hex = "#12C48B";       // صح في مكانه
                    else if (lockedState[index] == 1) hex = "#F5B301";  // صح في مكان تاني
                    else hex = "#9AA0B4";                               // مش موجود في الكلمة
                }

                var color = ColorTranslator.FromHtml(hex);

                using (var pen = new Pen(color, 2))
                using (var path = RoundedRect(r, 8))
                {
                    if (!filled) pen.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void frmGameScreen_Load(object sender, EventArgs e)
        {
            // الطول والوقت بيتحددوا من الصعوبة عشان Play Again يفتح بنفس المستوى
            switch (Difficulty.ToLower())
            {
                case "easy": WordLength = 5; Seconds = 300; break;
                case "medium": WordLength = 6; Seconds = 240; break;
                case "hard": WordLength = 7; Seconds = 180; break;
            }

            words = LoadWords(Difficulty);
            StartRound();

            Attempts = 0;
            lblAttempts.Text = "Attempts " + Attempts + " / 10";
            ResetCounters();

            revealTimer.Interval = 3000;
            revealTimer.Tick += revealTimer_Tick;

            startSeconds = Seconds;
            timerBack = lblTimer.BackColor;
            timerFore = lblTimer.ForeColor;

            btnNewWord.Click += btnNewWord_Click;
            btnGiveUp.Click += btnGiveUp_Click;

            lblDifficulty.Text = Difficulty;
            lblTimer.Text = "Time " + TimeSpan.FromSeconds(Seconds).ToString(@"m\:ss");
            txtGuess.MaxLength = WordLength;
            lblDifficulty.Width = TextRenderer.MeasureText(lblDifficulty.Text, lblDifficulty.Font).Width + 24;

            BuildLetterBoxes();
            SyncBoxesWithGuess();

            tmTimer.Enabled = true;
            txtGuess.Focus();
        }

        private void tmTimer_Tick(object sender, EventArgs e)
        {
            lblTimer.Text = "Time " + TimeSpan.FromSeconds(Seconds).ToString(@"m\:ss");

            if (Seconds <= 10)
            {
                if (Seconds % 2 == 0)
                {
                    lblTimer.BackColor = ColorTranslator.FromHtml("#FF3B4E");
                    lblTimer.ForeColor = Color.White;
                }
                else
                {
                    lblTimer.BackColor = ColorTranslator.FromHtml("#FFE7EA");
                    lblTimer.ForeColor = ColorTranslator.FromHtml("#FF3B4E");
                }
            }
            else if (Seconds <= 30)
            {
                lblTimer.BackColor = ColorTranslator.FromHtml("#FFE7EA");
                lblTimer.ForeColor = ColorTranslator.FromHtml("#FF3B4E");
            }

            Seconds--;

            if (Seconds < 0)
            {
                tmTimer.Stop();
                lblTimer.Text = "Time 0:00";
                lblTimer.BackColor = ColorTranslator.FromHtml("#FF3B4E");
                lblTimer.ForeColor = Color.White;
                StartReveal(false, "Out of time · " + Attempts + " of 10 used");
            }
        }

        private void txtGuess_TextChanged(object sender, EventArgs e)
        {
            // أول ما يبدأ يكتب كلمة جديدة، الكلمة القديمة وألوانها تتشال
            if (lockedGuess != "" && txtGuess.Text.Length > 0)
            {
                lockedGuess = "";
                lockedState = new int[0];
            }

            SyncBoxesWithGuess();
        }

        private void txtGuess_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SubmitGuess();
            }
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            SubmitGuess();
        }

        // buttons
        private void btnGuess_MouseEnter(object sender, EventArgs e)
        {
            btnGuess.BackgroundImage = Properties.Resources.guess_hover;
        }

        private void btnGuess_MouseLeave(object sender, EventArgs e)
        {
            btnGuess.BackgroundImage = Properties.Resources.guess;
        }

        private void btnGuess_MouseUp(object sender, MouseEventArgs e)
        {
            btnGuess.BackgroundImage = Properties.Resources.guess_hover;
        }

        private void btnGuess_MouseDown(object sender, MouseEventArgs e)
        {
            btnGuess.BackgroundImage = Properties.Resources.guess_pressed;
        }

        private void btnNewWord_MouseEnter(object sender, EventArgs e)
        {
            btnNewWord.BackgroundImage = Properties.Resources.new_word_hover;
        }

        private void btnNewWord_MouseLeave(object sender, EventArgs e)
        {
            btnNewWord.BackgroundImage = Properties.Resources.new_word;
        }

        private void btnNewWord_MouseUp(object sender, MouseEventArgs e)
        {
            btnNewWord.BackgroundImage = Properties.Resources.new_word_hover;
        }

        private void btnNewWord_MouseDown(object sender, MouseEventArgs e)
        {
            btnNewWord.BackgroundImage = Properties.Resources.new_word_pressed;
        }

        private void btnGiveUp_MouseEnter(object sender, EventArgs e)
        {
            btnGiveUp.BackgroundImage = Properties.Resources.give_up_hover;
        }

        private void btnGiveUp_MouseLeave(object sender, EventArgs e)
        {
            btnGiveUp.BackgroundImage = Properties.Resources.give_up;
        }

        private void btnGiveUp_MouseUp(object sender, MouseEventArgs e)
        {
            btnGiveUp.BackgroundImage = Properties.Resources.give_up_hover;
        }

        private void btnGiveUp_MouseDown(object sender, MouseEventArgs e)
        {
            btnGiveUp.BackgroundImage = Properties.Resources.give_up_pressed;
        }

        // Keyboard
        private void btnA_Click(object sender, EventArgs e)
        {
            if (txtGuess.Text.Length >= txtGuess.MaxLength)
                return;

            Button a = (Button)sender;
            txtGuess.Text += a.Tag.ToString();
            txtGuess.SelectionStart = txtGuess.Text.Length;
        }

        private void btnA_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.FromArgb(242, 235, 255);
        }

        private void btnA_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.FromArgb(255, 246, 236);
        }

        private void btnA_MouseUp(object sender, MouseEventArgs e)
        {
            Button b = (Button)sender;
            b.BackColor = Color.FromArgb(242, 235, 255);
            b.ForeColor = Color.FromArgb(30, 16, 66);
        }

        private void btnA_MouseDown(object sender, MouseEventArgs e)
        {
            Button b = (Button)sender;
            b.BackColor = Color.FromArgb(86, 34, 204);
            b.ForeColor = Color.White;
        }

        private void btnBackSpace_Click(object sender, EventArgs e)
        {
            if (txtGuess.Text.Length > 0)
                txtGuess.Text = txtGuess.Text.Substring(0, txtGuess.Text.Length - 1);

            txtGuess.SelectionStart = txtGuess.Text.Length;
        }

        private void btnBackSpace_MouseEnter(object sender, EventArgs e)
        {
            btnBackSpace.BackgroundImage = Properties.Resources.icon_backspace_hover;
        }

        private void btnBackSpace_MouseLeave(object sender, EventArgs e)
        {
            btnBackSpace.BackgroundImage = Properties.Resources.icon_backspace;
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
