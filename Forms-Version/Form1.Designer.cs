namespace Dungeon_game_projekt
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Vom Windows Form-Designer generierter Code

        private void InitializeComponent()
        {
            lblTitel = new Label();
            lblStatus = new Label();
            lblMeldung = new Label();
            btnWeiter = new Button();
            btnAngriff = new Button();
            btnTrank = new Button();
            btnKaufen = new Button();
            btnLeicht = new Button();
            btnNormal = new Button();
            btnSchwer = new Button();
            SuspendLayout();
            // 
            // lblTitel
            // 
            lblTitel.AutoSize = true;
            lblTitel.Font = new Font("Consolas", 20F, FontStyle.Bold);
            lblTitel.ForeColor = Color.Gold;
            lblTitel.Location = new Point(20, 15);
            lblTitel.Name = "lblTitel";
            lblTitel.Size = new Size(220, 32);
            lblTitel.TabIndex = 0;
            lblTitel.Text = "⚔ DUNGEON ⚔";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Consolas", 12F);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(20, 65);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(300, 19);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Leben: 30/30   Gold: 0   Tränke: 2   Raum: 0/10   Modus: Normal";
            // 
            // lblMeldung
            // 
            lblMeldung.BackColor = Color.FromArgb(20, 20, 20);
            lblMeldung.Font = new Font("Consolas", 12F);
            lblMeldung.ForeColor = Color.Silver;
            lblMeldung.Location = new Point(20, 135);
            lblMeldung.Name = "lblMeldung";
            lblMeldung.Padding = new Padding(10);
            lblMeldung.Size = new Size(650, 230);
            lblMeldung.TabIndex = 2;
            lblMeldung.Text = "Willkommen im Dungeon!\n\nBesiege den Drachen in Raum 10.\nKlicke auf Weitergehen.\nUnten kannst du den Schwierigkeitsgrad wählen.";
            // 
            // btnWeiter
            // 
            btnWeiter.BackColor = Color.DarkRed;
            btnWeiter.FlatStyle = FlatStyle.Flat;
            btnWeiter.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnWeiter.ForeColor = Color.White;
            btnWeiter.Location = new Point(20, 390);
            btnWeiter.Name = "btnWeiter";
            btnWeiter.Size = new Size(150, 45);
            btnWeiter.TabIndex = 3;
            btnWeiter.Text = "Weitergehen";
            btnWeiter.UseVisualStyleBackColor = false;
            btnWeiter.Click += btnWeiter_Click;
            // 
            // btnAngriff
            // 
            btnAngriff.BackColor = Color.DarkRed;
            btnAngriff.FlatStyle = FlatStyle.Flat;
            btnAngriff.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnAngriff.ForeColor = Color.White;
            btnAngriff.Location = new Point(180, 390);
            btnAngriff.Name = "btnAngriff";
            btnAngriff.Size = new Size(150, 45);
            btnAngriff.TabIndex = 4;
            btnAngriff.Text = "Angreifen";
            btnAngriff.UseVisualStyleBackColor = false;
            btnAngriff.Click += btnAngriff_Click;
            // 
            // btnTrank
            // 
            btnTrank.BackColor = Color.DarkRed;
            btnTrank.FlatStyle = FlatStyle.Flat;
            btnTrank.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnTrank.ForeColor = Color.White;
            btnTrank.Location = new Point(340, 390);
            btnTrank.Name = "btnTrank";
            btnTrank.Size = new Size(150, 45);
            btnTrank.TabIndex = 5;
            btnTrank.Text = "Trank";
            btnTrank.UseVisualStyleBackColor = false;
            btnTrank.Click += btnTrank_Click;
            // 
            // btnKaufen
            // 
            btnKaufen.BackColor = Color.DarkRed;
            btnKaufen.FlatStyle = FlatStyle.Flat;
            btnKaufen.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnKaufen.ForeColor = Color.White;
            btnKaufen.Location = new Point(500, 390);
            btnKaufen.Name = "btnKaufen";
            btnKaufen.Size = new Size(150, 45);
            btnKaufen.TabIndex = 6;
            btnKaufen.Text = "Kaufen (10 G)";
            btnKaufen.UseVisualStyleBackColor = false;
            btnKaufen.Click += btnKaufen_Click;
            // 
            // btnLeicht
            // 
            btnLeicht.BackColor = Color.DarkGreen;
            btnLeicht.FlatStyle = FlatStyle.Flat;
            btnLeicht.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnLeicht.ForeColor = Color.White;
            btnLeicht.Location = new Point(20, 445);
            btnLeicht.Name = "btnLeicht";
            btnLeicht.Size = new Size(150, 35);
            btnLeicht.TabIndex = 7;
            btnLeicht.Text = "Leicht";
            btnLeicht.UseVisualStyleBackColor = false;
            btnLeicht.Click += btnLeicht_Click;
            // 
            // btnNormal
            // 
            btnNormal.BackColor = Color.DarkGoldenrod;
            btnNormal.FlatStyle = FlatStyle.Flat;
            btnNormal.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnNormal.ForeColor = Color.White;
            btnNormal.Location = new Point(180, 445);
            btnNormal.Name = "btnNormal";
            btnNormal.Size = new Size(150, 35);
            btnNormal.TabIndex = 8;
            btnNormal.Text = "Normal";
            btnNormal.UseVisualStyleBackColor = false;
            btnNormal.Click += btnNormal_Click;
            // 
            // btnSchwer
            // 
            btnSchwer.BackColor = Color.Maroon;
            btnSchwer.FlatStyle = FlatStyle.Flat;
            btnSchwer.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnSchwer.ForeColor = Color.White;
            btnSchwer.Location = new Point(340, 445);
            btnSchwer.Name = "btnSchwer";
            btnSchwer.Size = new Size(150, 35);
            btnSchwer.TabIndex = 9;
            btnSchwer.Text = "Schwer";
            btnSchwer.UseVisualStyleBackColor = false;
            btnSchwer.Click += btnSchwer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(690, 500);
            Controls.Add(btnSchwer);
            Controls.Add(btnNormal);
            Controls.Add(btnLeicht);
            Controls.Add(btnKaufen);
            Controls.Add(btnTrank);
            Controls.Add(btnAngriff);
            Controls.Add(btnWeiter);
            Controls.Add(lblMeldung);
            Controls.Add(lblStatus);
            Controls.Add(lblTitel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dungeon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitel;
        private Label lblStatus;
        private Label lblMeldung;
        private Button btnWeiter;
        private Button btnAngriff;
        private Button btnTrank;
        private Button btnKaufen;
        private Button btnLeicht;
        private Button btnNormal;
        private Button btnSchwer;
    }
}
