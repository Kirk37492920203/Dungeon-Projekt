namespace Dungeon_game_projekt
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        int leben = 30;
        int maxLeben = 30;
        int staerke = 1;
        string modus = "Normal";
        int gold = 0;
        int traenke = 2;
        int raum = 0;

        string gegnerName = "";
        int gegnerLeben = 0;

        bool imKampf = false;
        bool imShop = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnWeiter_Click(object sender, EventArgs e)
        {
            if (leben <= 0 || imKampf || raum >= 10)
            {
                return;
            }

            raum = raum + 1;
            imShop = false;
            int ereignis = rnd.Next(1, 6);

            if (raum == 10)
            {
                gegnerName = "Drache";
                gegnerLeben = 40;
                imKampf = true;
                lblMeldung.ForeColor = Color.Magenta;
                lblMeldung.Text = "BOSS! Ein Drache greift an!";
            }
            else if (ereignis == 1 || ereignis == 2)
            {
                int welcher = rnd.Next(1, 4);
                if (welcher == 1)
                {
                    gegnerName = "Ratte";
                    gegnerLeben = 8;
                }
                else if (welcher == 2)
                {
                    gegnerName = "Goblin";
                    gegnerLeben = 12;
                }
                else
                {
                    gegnerName = "Ork";
                    gegnerLeben = 20;
                }

                imKampf = true;
                lblMeldung.ForeColor = Color.Red;
                lblMeldung.Text = "Ein " + gegnerName + " greift an!";
            }
            else if (ereignis == 3)
            {
                int truhenGold = rnd.Next(5, 16);
                gold = gold + truhenGold;
                lblMeldung.ForeColor = Color.Gold;
                lblMeldung.Text = "Eine Truhe! +" + truhenGold + " Gold";
            }
            else if (ereignis == 4)
            {
                imShop = true;
                lblMeldung.ForeColor = Color.Gold;
                lblMeldung.Text = "Ein Händler!\nKlicke auf Kaufen: 1 Trank für 10 Gold.";
            }
            else
            {
                leben = maxLeben;
                lblMeldung.ForeColor = Color.DeepSkyBlue;
                lblMeldung.Text = "Ein Heilbrunnen! Du bist wieder voll geheilt.";
            }

            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }

        private void btnAngriff_Click(object sender, EventArgs e)
        {
            if (imKampf == false || leben <= 0)
            {
                return;
            }

            int schaden = rnd.Next(3, 8);
            gegnerLeben = gegnerLeben - schaden;
            lblMeldung.ForeColor = Color.LimeGreen;
            lblMeldung.Text = "Du machst " + schaden + " Schaden.";

            if (gegnerLeben <= 0)
            {
                imKampf = false;

                if (gegnerName == "Drache")
                {
                    lblMeldung.ForeColor = Color.Gold;
                    lblMeldung.Text = "Du hast den Drachen besiegt!\n\nDU HAST GEWONNEN!";
                }
                else
                {
                    int beute = rnd.Next(5, 11);
                    gold = gold + beute;
                    lblMeldung.Text = lblMeldung.Text + "\n" + gegnerName + " besiegt! +" + beute + " Gold";
                }
            }
            else
            {
                int gegnerSchaden = rnd.Next(1, 5) + staerke;
                leben = leben - gegnerSchaden;
                lblMeldung.Text = lblMeldung.Text + "\n" + gegnerName + " macht " + gegnerSchaden + " Schaden.";
                lblMeldung.Text = lblMeldung.Text + "\n" + gegnerName + " hat noch " + gegnerLeben + " Leben.";

                if (leben <= 0)
                {
                    leben = 0;
                    lblMeldung.ForeColor = Color.Red;
                    lblMeldung.Text = lblMeldung.Text + "\n\nDU BIST GESTORBEN!";
                }
            }

            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }

        private void btnTrank_Click(object sender, EventArgs e)
        {
            if (leben <= 0)
            {
                return;
            }

            if (traenke > 0)
            {
                traenke = traenke - 1;
                leben = leben + 15;
                if (leben > maxLeben)
                {
                    leben = maxLeben;
                }
                lblMeldung.ForeColor = Color.LimeGreen;
                lblMeldung.Text = "Du trinkst einen Trank.";
            }
            else
            {
                lblMeldung.Text = "Du hast keine Tränke!";
            }

            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }

        private void btnKaufen_Click(object sender, EventArgs e)
        {
            if (imShop == false)
            {
                lblMeldung.Text = "Hier ist kein Händler.";
                return;
            }

            if (gold >= 10)
            {
                gold = gold - 10;
                traenke = traenke + 1;
                lblMeldung.Text = "Du kaufst einen Trank.";
            }
            else
            {
                lblMeldung.Text = "Nicht genug Gold!";
            }

            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }

        private void btnLeicht_Click(object sender, EventArgs e)
        {
            modus = "Leicht";
            maxLeben = 40;
            traenke = 3;
            staerke = 0;

            leben = maxLeben;
            gold = 0;
            raum = 0;
            imKampf = false;
            imShop = false;

            lblMeldung.ForeColor = Color.LimeGreen;
            lblMeldung.Text = "Neues Spiel im Modus Leicht!\nKlicke auf Weitergehen.";
            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }

        private void btnNormal_Click(object sender, EventArgs e)
        {
            modus = "Normal";
            maxLeben = 30;
            traenke = 2;
            staerke = 1;

            leben = maxLeben;
            gold = 0;
            raum = 0;
            imKampf = false;
            imShop = false;

            lblMeldung.ForeColor = Color.Yellow;
            lblMeldung.Text = "Neues Spiel im Modus Normal!\nKlicke auf Weitergehen.";
            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }

        private void btnSchwer_Click(object sender, EventArgs e)
        {
            modus = "Schwer";
            maxLeben = 20;
            traenke = 1;
            staerke = 2;

            leben = maxLeben;
            gold = 0;
            raum = 0;
            imKampf = false;
            imShop = false;

            lblMeldung.ForeColor = Color.Red;
            lblMeldung.Text = "Neues Spiel im Modus Schwer!\nKlicke auf Weitergehen.";
            lblStatus.Text = "Leben: " + leben + "/" + maxLeben + "   Gold: " + gold + "   Tränke: " + traenke + "   Raum: " + raum + "/10   Modus: " + modus;
        }
    }
}
