namespace Pynashki
{
    partial class MainMenu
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
            labelTitle = new Label();
            button2 = new Button();
            ButtonPlay = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.BackColor = Color.FromArgb(0, 0, 64);
            labelTitle.Font = new Font("Segoe UI Black", 30F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.ForeColor = Color.Snow;
            labelTitle.Location = new Point(81, 51);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(500, 70);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Пятнашки омг бр пщ пфт";
            labelTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 3;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.ForeColor = Color.White;
            button2.Location = new Point(217, 315);
            button2.Name = "button2";
            button2.Size = new Size(250, 60);
            button2.TabIndex = 2;
            button2.Text = "Ливнуть с позором";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ButtonPlay
            // 
            ButtonPlay.Cursor = Cursors.Hand;
            ButtonPlay.FlatAppearance.BorderColor = Color.White;
            ButtonPlay.FlatAppearance.BorderSize = 2;
            ButtonPlay.FlatStyle = FlatStyle.Flat;
            ButtonPlay.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ButtonPlay.ForeColor = Color.White;
            ButtonPlay.Location = new Point(196, 171);
            ButtonPlay.Name = "ButtonPlay";
            ButtonPlay.Size = new Size(284, 60);
            ButtonPlay.TabIndex = 3;
            ButtonPlay.Text = "Играй. Ну пожалуйста";
            ButtonPlay.UseVisualStyleBackColor = true;
            ButtonPlay.Click += ButtonPlay_Click;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(632, 553);
            Controls.Add(ButtonPlay);
            Controls.Add(button2);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Пятнашки";
            Load += MainMenu_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label labelTitle;
        private Button button2;
        private Button ButtonPlay;
    }
}