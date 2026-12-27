namespace word_spark_assets
{
    partial class frmGameScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGameScreen));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.tmTimer = new System.Windows.Forms.Timer(this.components);
            this.lblCorrect = new System.Windows.Forms.Label();
            this.pnlWord = new System.Windows.Forms.Panel();
            this.lblMisplaced = new System.Windows.Forms.Label();
            this.lblWrong = new System.Windows.Forms.Label();
            this.txtGuess = new System.Windows.Forms.TextBox();
            this.lblTapLetters = new System.Windows.Forms.Label();
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.btnE = new System.Windows.Forms.Button();
            this.btnF = new System.Windows.Forms.Button();
            this.btnG = new System.Windows.Forms.Button();
            this.btnH = new System.Windows.Forms.Button();
            this.btnI = new System.Windows.Forms.Button();
            this.btnR = new System.Windows.Forms.Button();
            this.btnQ = new System.Windows.Forms.Button();
            this.btnP = new System.Windows.Forms.Button();
            this.btnO = new System.Windows.Forms.Button();
            this.btnN = new System.Windows.Forms.Button();
            this.btnM = new System.Windows.Forms.Button();
            this.btnL = new System.Windows.Forms.Button();
            this.btnK = new System.Windows.Forms.Button();
            this.btnJ = new System.Windows.Forms.Button();
            this.btnZ = new System.Windows.Forms.Button();
            this.btnY = new System.Windows.Forms.Button();
            this.btnX = new System.Windows.Forms.Button();
            this.btnW = new System.Windows.Forms.Button();
            this.btnV = new System.Windows.Forms.Button();
            this.btnU = new System.Windows.Forms.Button();
            this.btnT = new System.Windows.Forms.Button();
            this.btnS = new System.Windows.Forms.Button();
            this.btnBackSpace = new System.Windows.Forms.Button();
            this.btnGiveUp = new System.Windows.Forms.Button();
            this.btnNewWord = new System.Windows.Forms.Button();
            this.btnGuess = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Nunito Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.lblTitle.Location = new System.Drawing.Point(66, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(176, 37);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Word Spark";
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.lblDifficulty.ContextMenuStrip = this.contextMenuStrip1;
            this.lblDifficulty.Font = new System.Drawing.Font("Nunito", 9.749998F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDifficulty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(34)))), ((int)(((byte)(204)))));
            this.lblDifficulty.Location = new System.Drawing.Point(561, 19);
            this.lblDifficulty.Margin = new System.Windows.Forms.Padding(5, 0, 3, 0);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(53, 24);
            this.lblDifficulty.TabIndex = 2;
            this.lblDifficulty.Text = "Easy";
            this.lblDifficulty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTimer
            // 
            this.lblTimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.lblTimer.Font = new System.Drawing.Font("Nunito", 9.749998F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(34)))), ((int)(((byte)(204)))));
            this.lblTimer.Location = new System.Drawing.Point(139, 66);
            this.lblTimer.Margin = new System.Windows.Forms.Padding(5, 0, 3, 0);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(82, 23);
            this.lblTimer.TabIndex = 3;
            this.lblTimer.Text = "Time 5:00";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAttempts
            // 
            this.lblAttempts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(218)))));
            this.lblAttempts.Font = new System.Drawing.Font("Nunito", 9.749998F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttempts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.lblAttempts.Location = new System.Drawing.Point(20, 66);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(115, 23);
            this.lblAttempts.TabIndex = 4;
            this.lblAttempts.Text = "Attempts 1 / 10";
            // 
            // tmTimer
            // 
            this.tmTimer.Interval = 1000;
            this.tmTimer.Tick += new System.EventHandler(this.tmTimer_Tick);
            // 
            // lblCorrect
            // 
            this.lblCorrect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(248)))), ((int)(((byte)(239)))));
            this.lblCorrect.Font = new System.Drawing.Font("Nunito", 9.749998F, System.Drawing.FontStyle.Bold);
            this.lblCorrect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(150)))), ((int)(((byte)(139)))));
            this.lblCorrect.Location = new System.Drawing.Point(20, 216);
            this.lblCorrect.Name = "lblCorrect";
            this.lblCorrect.Size = new System.Drawing.Size(104, 24);
            this.lblCorrect.TabIndex = 5;
            this.lblCorrect.Text = "✓ Correct 0";
            this.lblCorrect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlWord
            // 
            this.pnlWord.BackColor = System.Drawing.Color.White;
            this.pnlWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWord.Location = new System.Drawing.Point(20, 102);
            this.pnlWord.Name = "pnlWord";
            this.pnlWord.Size = new System.Drawing.Size(620, 98);
            this.pnlWord.TabIndex = 6;
            this.pnlWord.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlWord_Paint);
            // 
            // lblMisplaced
            // 
            this.lblMisplaced.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(218)))));
            this.lblMisplaced.Font = new System.Drawing.Font("Nunito", 9.749998F, System.Drawing.FontStyle.Bold);
            this.lblMisplaced.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(100)))), ((int)(((byte)(31)))));
            this.lblMisplaced.Location = new System.Drawing.Point(133, 216);
            this.lblMisplaced.Name = "lblMisplaced";
            this.lblMisplaced.Size = new System.Drawing.Size(104, 24);
            this.lblMisplaced.TabIndex = 7;
            this.lblMisplaced.Text = "≠ Misplaced 0";
            this.lblMisplaced.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWrong
            // 
            this.lblWrong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(231)))), ((int)(((byte)(234)))));
            this.lblWrong.Font = new System.Drawing.Font("Nunito", 9.749998F, System.Drawing.FontStyle.Bold);
            this.lblWrong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(59)))), ((int)(((byte)(78)))));
            this.lblWrong.Location = new System.Drawing.Point(245, 216);
            this.lblWrong.Name = "lblWrong";
            this.lblWrong.Size = new System.Drawing.Size(104, 24);
            this.lblWrong.TabIndex = 8;
            this.lblWrong.Text = "✕ Wrong 0";
            this.lblWrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtGuess
            // 
            this.txtGuess.BackColor = System.Drawing.Color.White;
            this.txtGuess.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGuess.Font = new System.Drawing.Font("Nunito Black", 15F, System.Drawing.FontStyle.Bold);
            this.txtGuess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(106)))), ((int)(((byte)(153)))));
            this.txtGuess.Location = new System.Drawing.Point(20, 256);
            this.txtGuess.Multiline = true;
            this.txtGuess.Name = "txtGuess";
            this.txtGuess.Size = new System.Drawing.Size(386, 40);
            this.txtGuess.TabIndex = 9;
            this.txtGuess.WordWrap = false;
            this.txtGuess.TextChanged += new System.EventHandler(this.txtGuess_TextChanged);
            this.txtGuess.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGuess_KeyDown);
            // 
            // lblTapLetters
            // 
            this.lblTapLetters.AutoSize = true;
            this.lblTapLetters.Font = new System.Drawing.Font("Nunito ExtraBold", 9.749998F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTapLetters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(106)))), ((int)(((byte)(153)))));
            this.lblTapLetters.Location = new System.Drawing.Point(20, 305);
            this.lblTapLetters.Name = "lblTapLetters";
            this.lblTapLetters.Size = new System.Drawing.Size(342, 18);
            this.lblTapLetters.TabIndex = 11;
            this.lblTapLetters.Text = "Tap a letter, or type the whole word, then press Enter.";
            // 
            // btnA
            // 
            this.btnA.BackColor = System.Drawing.Color.White;
            this.btnA.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnA.FlatAppearance.BorderSize = 2;
            this.btnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnA.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnA.Location = new System.Drawing.Point(30, 335);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(58, 34);
            this.btnA.TabIndex = 12;
            this.btnA.Tag = "A";
            this.btnA.Text = "A";
            this.btnA.UseVisualStyleBackColor = false;
            this.btnA.Click += new System.EventHandler(this.btnA_Click);
            this.btnA.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnA.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnA.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnA.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnB
            // 
            this.btnB.BackColor = System.Drawing.Color.White;
            this.btnB.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnB.FlatAppearance.BorderSize = 2;
            this.btnB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnB.Location = new System.Drawing.Point(98, 335);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(58, 34);
            this.btnB.TabIndex = 13;
            this.btnB.Tag = "B";
            this.btnB.Text = "B";
            this.btnB.UseVisualStyleBackColor = false;
            this.btnB.Click += new System.EventHandler(this.btnA_Click);
            this.btnB.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnB.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnB.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnB.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnC
            // 
            this.btnC.BackColor = System.Drawing.Color.White;
            this.btnC.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnC.FlatAppearance.BorderSize = 2;
            this.btnC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnC.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnC.Location = new System.Drawing.Point(166, 335);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(58, 34);
            this.btnC.TabIndex = 14;
            this.btnC.Tag = "C";
            this.btnC.Text = "C";
            this.btnC.UseVisualStyleBackColor = false;
            this.btnC.Click += new System.EventHandler(this.btnA_Click);
            this.btnC.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnC.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnC.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnC.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnD
            // 
            this.btnD.BackColor = System.Drawing.Color.White;
            this.btnD.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnD.FlatAppearance.BorderSize = 2;
            this.btnD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnD.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnD.Location = new System.Drawing.Point(234, 335);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(58, 34);
            this.btnD.TabIndex = 15;
            this.btnD.Tag = "D";
            this.btnD.Text = "D";
            this.btnD.UseVisualStyleBackColor = false;
            this.btnD.Click += new System.EventHandler(this.btnA_Click);
            this.btnD.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnD.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnD.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnD.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnE
            // 
            this.btnE.BackColor = System.Drawing.Color.White;
            this.btnE.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnE.FlatAppearance.BorderSize = 2;
            this.btnE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnE.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnE.Location = new System.Drawing.Point(302, 335);
            this.btnE.Name = "btnE";
            this.btnE.Size = new System.Drawing.Size(58, 34);
            this.btnE.TabIndex = 16;
            this.btnE.Tag = "E";
            this.btnE.Text = "E";
            this.btnE.UseVisualStyleBackColor = false;
            this.btnE.Click += new System.EventHandler(this.btnA_Click);
            this.btnE.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnE.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnE.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnE.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnF
            // 
            this.btnF.BackColor = System.Drawing.Color.White;
            this.btnF.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnF.FlatAppearance.BorderSize = 2;
            this.btnF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnF.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnF.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnF.Location = new System.Drawing.Point(370, 335);
            this.btnF.Name = "btnF";
            this.btnF.Size = new System.Drawing.Size(58, 34);
            this.btnF.TabIndex = 17;
            this.btnF.Tag = "F";
            this.btnF.Text = "F";
            this.btnF.UseVisualStyleBackColor = false;
            this.btnF.Click += new System.EventHandler(this.btnA_Click);
            this.btnF.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnF.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnF.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnF.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnG
            // 
            this.btnG.BackColor = System.Drawing.Color.White;
            this.btnG.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnG.FlatAppearance.BorderSize = 2;
            this.btnG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnG.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnG.Location = new System.Drawing.Point(438, 335);
            this.btnG.Name = "btnG";
            this.btnG.Size = new System.Drawing.Size(58, 34);
            this.btnG.TabIndex = 18;
            this.btnG.Tag = "G";
            this.btnG.Text = "G";
            this.btnG.UseVisualStyleBackColor = false;
            this.btnG.Click += new System.EventHandler(this.btnA_Click);
            this.btnG.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnG.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnG.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnG.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnH
            // 
            this.btnH.BackColor = System.Drawing.Color.White;
            this.btnH.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnH.FlatAppearance.BorderSize = 2;
            this.btnH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnH.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnH.Location = new System.Drawing.Point(506, 335);
            this.btnH.Name = "btnH";
            this.btnH.Size = new System.Drawing.Size(58, 34);
            this.btnH.TabIndex = 19;
            this.btnH.Tag = "H";
            this.btnH.Text = "H";
            this.btnH.UseVisualStyleBackColor = false;
            this.btnH.Click += new System.EventHandler(this.btnA_Click);
            this.btnH.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnH.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnH.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnH.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnI
            // 
            this.btnI.BackColor = System.Drawing.Color.White;
            this.btnI.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnI.FlatAppearance.BorderSize = 2;
            this.btnI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnI.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnI.Location = new System.Drawing.Point(574, 335);
            this.btnI.Name = "btnI";
            this.btnI.Size = new System.Drawing.Size(58, 34);
            this.btnI.TabIndex = 20;
            this.btnI.Tag = "I";
            this.btnI.Text = "I";
            this.btnI.UseVisualStyleBackColor = false;
            this.btnI.Click += new System.EventHandler(this.btnA_Click);
            this.btnI.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnI.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnI.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnI.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnR
            // 
            this.btnR.BackColor = System.Drawing.Color.White;
            this.btnR.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnR.FlatAppearance.BorderSize = 2;
            this.btnR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnR.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnR.Location = new System.Drawing.Point(574, 379);
            this.btnR.Name = "btnR";
            this.btnR.Size = new System.Drawing.Size(58, 34);
            this.btnR.TabIndex = 29;
            this.btnR.Tag = "R";
            this.btnR.Text = "R";
            this.btnR.UseVisualStyleBackColor = false;
            this.btnR.Click += new System.EventHandler(this.btnA_Click);
            this.btnR.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnR.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnR.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnR.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnQ
            // 
            this.btnQ.BackColor = System.Drawing.Color.White;
            this.btnQ.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnQ.FlatAppearance.BorderSize = 2;
            this.btnQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQ.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnQ.Location = new System.Drawing.Point(506, 379);
            this.btnQ.Name = "btnQ";
            this.btnQ.Size = new System.Drawing.Size(58, 34);
            this.btnQ.TabIndex = 28;
            this.btnQ.Tag = "Q";
            this.btnQ.Text = "Q";
            this.btnQ.UseVisualStyleBackColor = false;
            this.btnQ.Click += new System.EventHandler(this.btnA_Click);
            this.btnQ.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnQ.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnQ.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnQ.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnP
            // 
            this.btnP.BackColor = System.Drawing.Color.White;
            this.btnP.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnP.FlatAppearance.BorderSize = 2;
            this.btnP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnP.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnP.Location = new System.Drawing.Point(438, 379);
            this.btnP.Name = "btnP";
            this.btnP.Size = new System.Drawing.Size(58, 34);
            this.btnP.TabIndex = 27;
            this.btnP.Tag = "P";
            this.btnP.Text = "P";
            this.btnP.UseVisualStyleBackColor = false;
            this.btnP.Click += new System.EventHandler(this.btnA_Click);
            this.btnP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnP.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnP.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnP.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnO
            // 
            this.btnO.BackColor = System.Drawing.Color.White;
            this.btnO.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnO.FlatAppearance.BorderSize = 2;
            this.btnO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnO.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnO.Location = new System.Drawing.Point(370, 379);
            this.btnO.Name = "btnO";
            this.btnO.Size = new System.Drawing.Size(58, 34);
            this.btnO.TabIndex = 26;
            this.btnO.Tag = "O";
            this.btnO.Text = "O";
            this.btnO.UseVisualStyleBackColor = false;
            this.btnO.Click += new System.EventHandler(this.btnA_Click);
            this.btnO.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnO.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnO.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnO.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnN
            // 
            this.btnN.BackColor = System.Drawing.Color.White;
            this.btnN.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnN.FlatAppearance.BorderSize = 2;
            this.btnN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnN.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnN.Location = new System.Drawing.Point(302, 379);
            this.btnN.Name = "btnN";
            this.btnN.Size = new System.Drawing.Size(58, 34);
            this.btnN.TabIndex = 25;
            this.btnN.Tag = "N";
            this.btnN.Text = "N";
            this.btnN.UseVisualStyleBackColor = false;
            this.btnN.Click += new System.EventHandler(this.btnA_Click);
            this.btnN.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnN.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnN.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnN.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnM
            // 
            this.btnM.BackColor = System.Drawing.Color.White;
            this.btnM.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnM.FlatAppearance.BorderSize = 2;
            this.btnM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnM.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnM.Location = new System.Drawing.Point(234, 379);
            this.btnM.Name = "btnM";
            this.btnM.Size = new System.Drawing.Size(58, 34);
            this.btnM.TabIndex = 24;
            this.btnM.Tag = "M";
            this.btnM.Text = "M";
            this.btnM.UseVisualStyleBackColor = false;
            this.btnM.Click += new System.EventHandler(this.btnA_Click);
            this.btnM.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnM.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnM.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnM.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnL
            // 
            this.btnL.BackColor = System.Drawing.Color.White;
            this.btnL.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnL.FlatAppearance.BorderSize = 2;
            this.btnL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnL.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnL.Location = new System.Drawing.Point(166, 379);
            this.btnL.Name = "btnL";
            this.btnL.Size = new System.Drawing.Size(58, 34);
            this.btnL.TabIndex = 23;
            this.btnL.Tag = "L";
            this.btnL.Text = "L";
            this.btnL.UseVisualStyleBackColor = false;
            this.btnL.Click += new System.EventHandler(this.btnA_Click);
            this.btnL.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnL.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnL.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnL.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnK
            // 
            this.btnK.BackColor = System.Drawing.Color.White;
            this.btnK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnK.FlatAppearance.BorderSize = 2;
            this.btnK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnK.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnK.Location = new System.Drawing.Point(98, 379);
            this.btnK.Name = "btnK";
            this.btnK.Size = new System.Drawing.Size(58, 34);
            this.btnK.TabIndex = 22;
            this.btnK.Tag = "K";
            this.btnK.Text = "K";
            this.btnK.UseVisualStyleBackColor = false;
            this.btnK.Click += new System.EventHandler(this.btnA_Click);
            this.btnK.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnK.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnK.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnK.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnJ
            // 
            this.btnJ.BackColor = System.Drawing.Color.White;
            this.btnJ.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnJ.FlatAppearance.BorderSize = 2;
            this.btnJ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJ.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnJ.Location = new System.Drawing.Point(30, 379);
            this.btnJ.Name = "btnJ";
            this.btnJ.Size = new System.Drawing.Size(58, 34);
            this.btnJ.TabIndex = 21;
            this.btnJ.Tag = "J";
            this.btnJ.Text = "J";
            this.btnJ.UseVisualStyleBackColor = false;
            this.btnJ.Click += new System.EventHandler(this.btnA_Click);
            this.btnJ.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnJ.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnJ.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnJ.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnZ
            // 
            this.btnZ.BackColor = System.Drawing.Color.White;
            this.btnZ.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnZ.FlatAppearance.BorderSize = 2;
            this.btnZ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZ.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnZ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnZ.Location = new System.Drawing.Point(506, 423);
            this.btnZ.Name = "btnZ";
            this.btnZ.Size = new System.Drawing.Size(58, 34);
            this.btnZ.TabIndex = 37;
            this.btnZ.Tag = "Z";
            this.btnZ.Text = "Z";
            this.btnZ.UseVisualStyleBackColor = false;
            this.btnZ.Click += new System.EventHandler(this.btnA_Click);
            this.btnZ.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnZ.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnZ.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnZ.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnY
            // 
            this.btnY.BackColor = System.Drawing.Color.White;
            this.btnY.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnY.FlatAppearance.BorderSize = 2;
            this.btnY.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnY.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnY.Location = new System.Drawing.Point(438, 423);
            this.btnY.Name = "btnY";
            this.btnY.Size = new System.Drawing.Size(58, 34);
            this.btnY.TabIndex = 36;
            this.btnY.Tag = "Y";
            this.btnY.Text = "Y";
            this.btnY.UseVisualStyleBackColor = false;
            this.btnY.Click += new System.EventHandler(this.btnA_Click);
            this.btnY.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnY.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnY.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnY.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnX
            // 
            this.btnX.BackColor = System.Drawing.Color.White;
            this.btnX.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnX.FlatAppearance.BorderSize = 2;
            this.btnX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnX.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnX.Location = new System.Drawing.Point(370, 423);
            this.btnX.Name = "btnX";
            this.btnX.Size = new System.Drawing.Size(58, 34);
            this.btnX.TabIndex = 35;
            this.btnX.Tag = "X";
            this.btnX.Text = "X";
            this.btnX.UseVisualStyleBackColor = false;
            this.btnX.Click += new System.EventHandler(this.btnA_Click);
            this.btnX.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnX.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnX.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnX.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnW
            // 
            this.btnW.BackColor = System.Drawing.Color.White;
            this.btnW.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnW.FlatAppearance.BorderSize = 2;
            this.btnW.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnW.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnW.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnW.Location = new System.Drawing.Point(302, 423);
            this.btnW.Name = "btnW";
            this.btnW.Size = new System.Drawing.Size(58, 34);
            this.btnW.TabIndex = 34;
            this.btnW.Tag = "W";
            this.btnW.Text = "W";
            this.btnW.UseVisualStyleBackColor = false;
            this.btnW.Click += new System.EventHandler(this.btnA_Click);
            this.btnW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnW.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnW.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnV
            // 
            this.btnV.BackColor = System.Drawing.Color.White;
            this.btnV.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnV.FlatAppearance.BorderSize = 2;
            this.btnV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnV.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnV.Location = new System.Drawing.Point(234, 423);
            this.btnV.Name = "btnV";
            this.btnV.Size = new System.Drawing.Size(58, 34);
            this.btnV.TabIndex = 33;
            this.btnV.Tag = "V";
            this.btnV.Text = "V";
            this.btnV.UseVisualStyleBackColor = false;
            this.btnV.Click += new System.EventHandler(this.btnA_Click);
            this.btnV.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnV.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnV.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnV.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnU
            // 
            this.btnU.BackColor = System.Drawing.Color.White;
            this.btnU.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnU.FlatAppearance.BorderSize = 2;
            this.btnU.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnU.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnU.Location = new System.Drawing.Point(166, 423);
            this.btnU.Name = "btnU";
            this.btnU.Size = new System.Drawing.Size(58, 34);
            this.btnU.TabIndex = 32;
            this.btnU.Tag = "U";
            this.btnU.Text = "U";
            this.btnU.UseVisualStyleBackColor = false;
            this.btnU.Click += new System.EventHandler(this.btnA_Click);
            this.btnU.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnU.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnU.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnU.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnT
            // 
            this.btnT.BackColor = System.Drawing.Color.White;
            this.btnT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnT.FlatAppearance.BorderSize = 2;
            this.btnT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnT.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnT.Location = new System.Drawing.Point(98, 423);
            this.btnT.Name = "btnT";
            this.btnT.Size = new System.Drawing.Size(58, 34);
            this.btnT.TabIndex = 31;
            this.btnT.Tag = "T";
            this.btnT.Text = "T";
            this.btnT.UseVisualStyleBackColor = false;
            this.btnT.Click += new System.EventHandler(this.btnA_Click);
            this.btnT.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnT.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnT.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnT.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnS
            // 
            this.btnS.BackColor = System.Drawing.Color.White;
            this.btnS.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(217)))), ((int)(((byte)(250)))));
            this.btnS.FlatAppearance.BorderSize = 2;
            this.btnS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnS.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(16)))), ((int)(((byte)(66)))));
            this.btnS.Location = new System.Drawing.Point(30, 423);
            this.btnS.Name = "btnS";
            this.btnS.Size = new System.Drawing.Size(58, 34);
            this.btnS.TabIndex = 30;
            this.btnS.Tag = "S";
            this.btnS.Text = "S";
            this.btnS.UseVisualStyleBackColor = false;
            this.btnS.Click += new System.EventHandler(this.btnA_Click);
            this.btnS.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseDown);
            this.btnS.MouseEnter += new System.EventHandler(this.btnA_MouseEnter);
            this.btnS.MouseLeave += new System.EventHandler(this.btnA_MouseLeave);
            this.btnS.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnA_MouseUp);
            // 
            // btnBackSpace
            // 
            this.btnBackSpace.BackColor = System.Drawing.Color.Transparent;
            this.btnBackSpace.BackgroundImage = global::word_spark_assets.Properties.Resources.icon_backspace;
            this.btnBackSpace.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBackSpace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackSpace.Font = new System.Drawing.Font("Nunito Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackSpace.ForeColor = System.Drawing.Color.White;
            this.btnBackSpace.Location = new System.Drawing.Point(574, 423);
            this.btnBackSpace.Name = "btnBackSpace";
            this.btnBackSpace.Size = new System.Drawing.Size(58, 34);
            this.btnBackSpace.TabIndex = 40;
            this.btnBackSpace.Tag = "";
            this.btnBackSpace.UseVisualStyleBackColor = false;
            this.btnBackSpace.Click += new System.EventHandler(this.btnBackSpace_Click);
            this.btnBackSpace.MouseEnter += new System.EventHandler(this.btnBackSpace_MouseEnter);
            this.btnBackSpace.MouseLeave += new System.EventHandler(this.btnBackSpace_MouseLeave);
            // 
            // btnGiveUp
            // 
            this.btnGiveUp.BackColor = System.Drawing.Color.Transparent;
            this.btnGiveUp.BackgroundImage = global::word_spark_assets.Properties.Resources.give_up;
            this.btnGiveUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGiveUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiveUp.ForeColor = System.Drawing.Color.White;
            this.btnGiveUp.Location = new System.Drawing.Point(340, 683);
            this.btnGiveUp.Name = "btnGiveUp";
            this.btnGiveUp.Size = new System.Drawing.Size(310, 49);
            this.btnGiveUp.TabIndex = 39;
            this.btnGiveUp.UseVisualStyleBackColor = false;
            this.btnGiveUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnGiveUp_MouseDown);
            this.btnGiveUp.MouseEnter += new System.EventHandler(this.btnGiveUp_MouseEnter);
            this.btnGiveUp.MouseLeave += new System.EventHandler(this.btnGiveUp_MouseLeave);
            this.btnGiveUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnGiveUp_MouseUp);
            // 
            // btnNewWord
            // 
            this.btnNewWord.BackColor = System.Drawing.Color.Transparent;
            this.btnNewWord.BackgroundImage = global::word_spark_assets.Properties.Resources.new_word;
            this.btnNewWord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNewWord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewWord.ForeColor = System.Drawing.Color.White;
            this.btnNewWord.Location = new System.Drawing.Point(17, 683);
            this.btnNewWord.Name = "btnNewWord";
            this.btnNewWord.Size = new System.Drawing.Size(310, 49);
            this.btnNewWord.TabIndex = 38;
            this.btnNewWord.UseVisualStyleBackColor = false;
            this.btnNewWord.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnNewWord_MouseDown);
            this.btnNewWord.MouseEnter += new System.EventHandler(this.btnNewWord_MouseEnter);
            this.btnNewWord.MouseLeave += new System.EventHandler(this.btnNewWord_MouseLeave);
            this.btnNewWord.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnNewWord_MouseUp);
            // 
            // btnGuess
            // 
            this.btnGuess.BackColor = System.Drawing.Color.Transparent;
            this.btnGuess.BackgroundImage = global::word_spark_assets.Properties.Resources.guess;
            this.btnGuess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGuess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuess.ForeColor = System.Drawing.Color.White;
            this.btnGuess.Location = new System.Drawing.Point(412, 255);
            this.btnGuess.Name = "btnGuess";
            this.btnGuess.Size = new System.Drawing.Size(242, 40);
            this.btnGuess.TabIndex = 10;
            this.btnGuess.UseVisualStyleBackColor = false;
            this.btnGuess.Click += new System.EventHandler(this.btnGuess_Click);
            this.btnGuess.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnGuess_MouseDown);
            this.btnGuess.MouseEnter += new System.EventHandler(this.btnGuess_MouseEnter);
            this.btnGuess.MouseLeave += new System.EventHandler(this.btnGuess_MouseLeave);
            this.btnGuess.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnGuess_MouseUp);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::word_spark_assets.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(20, 17);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 36);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 48);
            this.contextMenuStrip1.Text = "show word";
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem1.Text = "show item";
            // 
            // frmGameScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(664, 761);
            this.Controls.Add(this.btnBackSpace);
            this.Controls.Add(this.btnGiveUp);
            this.Controls.Add(this.btnNewWord);
            this.Controls.Add(this.btnZ);
            this.Controls.Add(this.btnY);
            this.Controls.Add(this.btnX);
            this.Controls.Add(this.btnW);
            this.Controls.Add(this.btnV);
            this.Controls.Add(this.btnU);
            this.Controls.Add(this.btnT);
            this.Controls.Add(this.btnS);
            this.Controls.Add(this.btnR);
            this.Controls.Add(this.btnQ);
            this.Controls.Add(this.btnP);
            this.Controls.Add(this.btnO);
            this.Controls.Add(this.btnN);
            this.Controls.Add(this.btnM);
            this.Controls.Add(this.btnL);
            this.Controls.Add(this.btnK);
            this.Controls.Add(this.btnJ);
            this.Controls.Add(this.btnI);
            this.Controls.Add(this.btnH);
            this.Controls.Add(this.btnG);
            this.Controls.Add(this.btnF);
            this.Controls.Add(this.btnE);
            this.Controls.Add(this.btnD);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.btnA);
            this.Controls.Add(this.lblTapLetters);
            this.Controls.Add(this.btnGuess);
            this.Controls.Add(this.txtGuess);
            this.Controls.Add(this.lblWrong);
            this.Controls.Add(this.lblMisplaced);
            this.Controls.Add(this.pnlWord);
            this.Controls.Add(this.lblCorrect);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblDifficulty);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmGameScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Word Spark";
            this.Load += new System.EventHandler(this.frmGameScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.Timer tmTimer;
        private System.Windows.Forms.Label lblCorrect;
        private System.Windows.Forms.Panel pnlWord;
        private System.Windows.Forms.Label lblMisplaced;
        private System.Windows.Forms.Label lblWrong;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.Button btnGuess;
        private System.Windows.Forms.Label lblTapLetters;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Button btnE;
        private System.Windows.Forms.Button btnF;
        private System.Windows.Forms.Button btnG;
        private System.Windows.Forms.Button btnH;
        private System.Windows.Forms.Button btnI;
        private System.Windows.Forms.Button btnR;
        private System.Windows.Forms.Button btnQ;
        private System.Windows.Forms.Button btnP;
        private System.Windows.Forms.Button btnO;
        private System.Windows.Forms.Button btnN;
        private System.Windows.Forms.Button btnM;
        private System.Windows.Forms.Button btnL;
        private System.Windows.Forms.Button btnK;
        private System.Windows.Forms.Button btnJ;
        private System.Windows.Forms.Button btnZ;
        private System.Windows.Forms.Button btnY;
        private System.Windows.Forms.Button btnX;
        private System.Windows.Forms.Button btnW;
        private System.Windows.Forms.Button btnV;
        private System.Windows.Forms.Button btnU;
        private System.Windows.Forms.Button btnT;
        private System.Windows.Forms.Button btnS;
        private System.Windows.Forms.Button btnNewWord;
        private System.Windows.Forms.Button btnGiveUp;
        private System.Windows.Forms.Button btnBackSpace;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
    }
}