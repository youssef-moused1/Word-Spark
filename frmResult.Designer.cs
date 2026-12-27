namespace word_spark_assets
{
    partial class frmResult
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmResult));
            this.pbWinOrLose = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblWord = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.btnPlayAgain = new System.Windows.Forms.Button();
            this.btnMainMenu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbWinOrLose)).BeginInit();
            this.SuspendLayout();
            // 
            // pbWinOrLose
            // 
            this.pbWinOrLose.Image = global::word_spark_assets.Properties.Resources.trophy1;
            this.pbWinOrLose.Location = new System.Drawing.Point(277, 82);
            this.pbWinOrLose.Name = "pbWinOrLose";
            this.pbWinOrLose.Size = new System.Drawing.Size(110, 110);
            this.pbWinOrLose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbWinOrLose.TabIndex = 0;
            this.pbWinOrLose.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Nunito Black", 33.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(203)))), ((int)(((byte)(160)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 217);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(640, 70);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "You Win!";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nunito ExtraBold", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(123)))), ((int)(((byte)(184)))));
            this.label1.Location = new System.Drawing.Point(268, 294);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "The word was:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWord
            // 
            this.lblWord.Font = new System.Drawing.Font("Nunito Black", 40F, System.Drawing.FontStyle.Bold);
            this.lblWord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(203)))), ((int)(((byte)(160)))));
            this.lblWord.Location = new System.Drawing.Point(12, 324);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(640, 72);
            this.lblWord.TabIndex = 3;
            this.lblWord.Text = "word";
            this.lblWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAttempts
            // 
            this.lblAttempts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
            this.lblAttempts.Font = new System.Drawing.Font("Nunito", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttempts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(34)))), ((int)(((byte)(204)))));
            this.lblAttempts.Location = new System.Drawing.Point(196, 420);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblAttempts.Size = new System.Drawing.Size(273, 23);
            this.lblAttempts.TabIndex = 4;
            this.lblAttempts.Text = "Solved in 1 of 10 guessed";
            this.lblAttempts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAttempts.Click += new System.EventHandler(this.lblAttempts_Click);
            // 
            // btnPlayAgain
            // 
            this.btnPlayAgain.BackColor = System.Drawing.Color.Transparent;
            this.btnPlayAgain.BackgroundImage = global::word_spark_assets.Properties.Resources.play_again;
            this.btnPlayAgain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPlayAgain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlayAgain.ForeColor = System.Drawing.Color.White;
            this.btnPlayAgain.Location = new System.Drawing.Point(12, 607);
            this.btnPlayAgain.Name = "btnPlayAgain";
            this.btnPlayAgain.Size = new System.Drawing.Size(640, 52);
            this.btnPlayAgain.TabIndex = 5;
            this.btnPlayAgain.UseVisualStyleBackColor = false;
            this.btnPlayAgain.Click += new System.EventHandler(this.btnPlayAgain_Click);
            this.btnPlayAgain.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnPlayAgain_MouseDown);
            this.btnPlayAgain.MouseEnter += new System.EventHandler(this.btnPlayAgain_MouseEnter);
            this.btnPlayAgain.MouseLeave += new System.EventHandler(this.btnPlayAgain_MouseLeave);
            this.btnPlayAgain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnPlayAgain_MouseUp);
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnMainMenu.BackgroundImage = global::word_spark_assets.Properties.Resources.main_menu;
            this.btnMainMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMainMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainMenu.ForeColor = System.Drawing.Color.White;
            this.btnMainMenu.Location = new System.Drawing.Point(12, 665);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(640, 52);
            this.btnMainMenu.TabIndex = 6;
            this.btnMainMenu.UseVisualStyleBackColor = false;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            this.btnMainMenu.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMainMenu_MouseDown);
            this.btnMainMenu.MouseEnter += new System.EventHandler(this.btnMainMenu_MouseEnter);
            this.btnMainMenu.MouseLeave += new System.EventHandler(this.btnMainMenu_MouseLeave);
            this.btnMainMenu.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMainMenu_MouseUp);
            // 
            // frmResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(664, 761);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.btnPlayAgain);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.lblWord);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pbWinOrLose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmResult";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Word Spark";
            this.Load += new System.EventHandler(this.frmResult_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbWinOrLose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbWinOrLose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.Button btnPlayAgain;
        private System.Windows.Forms.Button btnMainMenu;
    }
}