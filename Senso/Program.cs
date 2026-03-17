namespace Senso
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new HauptForm());
        }
    }

    public class HighscoreEintrag
    {
        public string Name { get; set; } = "";
        public int Runde { get; set; }

        public override string ToString()
        {
            return Name + " - Runde " + Runde;
        }
    }

    public class HauptForm : Form
    {
        private readonly List<HighscoreEintrag> highscores = new List<HighscoreEintrag>();
        private readonly Panel menuPanel = new Panel();
        private readonly Panel spielPanel = new Panel();
        private readonly Panel highscorePanel = new Panel();
        private readonly Panel eintragPanel = new Panel();
        private readonly Label menuTitelLabel = new Label();
        private readonly Button menuStartButton = new Button();
        private readonly Button menuHighscoreButton = new Button();
        private readonly Button menuBeendenButton = new Button();
        private readonly Label spielTitelLabel = new Label();
        private readonly Label rundenLabel = new Label();
        private readonly Label statusLabel = new Label();
        private readonly Button[] farbButtons = new Button[4];
        private readonly Button spielZurueckButton = new Button();
        private readonly System.Windows.Forms.Timer anzeigeTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer weiterTimer = new System.Windows.Forms.Timer();
        private readonly List<int> sequenz = new List<int>();
        private readonly Random random = new Random();
        private readonly Color[] normaleFarben =
        {
            Color.Red,
            Color.LimeGreen,
            Color.Gold,
            Color.DodgerBlue
        };
        private readonly Color[] helleFarben =
        {
            Color.LightCoral,
            Color.LightGreen,
            Color.LightYellow,
            Color.LightSkyBlue
        };
        private int anzeigeIndex = 0;
        private bool buttonLeuchtet = false;
        private int spielerIndex = 0;
        private int runde = 0;
        private bool spielerIstDran = false;
        private int letzteErreichteRunde = 0;
        private readonly Label highscoreTitelLabel = new Label();
        private readonly ListBox highscoreListBox = new ListBox();
        private readonly Button highscoreZurueckButton = new Button();
        private readonly Label eintragTitelLabel = new Label();
        private readonly Label eintragInfoLabel = new Label();
        private readonly TextBox nameTextBox = new TextBox();
        private readonly Button speichernButton = new Button();
        private readonly Button ohneSpeichernButton = new Button();

        public HauptForm()
        {
            FensterEinrichten();
            PanelsErstellen();
            MenuErstellen();
            SpielErstellen();
            HighscoreErstellen();
            EintragErstellen();
            EventsVerbinden();
            ZeigePanel(menuPanel);
        }

        private void FensterEinrichten()
        {
            Text = "Merkspiel für Kinder";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(700, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.WhiteSmoke;
        }

        private void PanelsErstellen()
        {
            menuPanel.Size = ClientSize;
            menuPanel.Location = new Point(0, 0);
            menuPanel.BackColor = Color.WhiteSmoke;

            spielPanel.Size = ClientSize;
            spielPanel.Location = new Point(0, 0);
            spielPanel.BackColor = Color.WhiteSmoke;

            highscorePanel.Size = ClientSize;
            highscorePanel.Location = new Point(0, 0);
            highscorePanel.BackColor = Color.WhiteSmoke;

            eintragPanel.Size = ClientSize;
            eintragPanel.Location = new Point(0, 0);
            eintragPanel.BackColor = Color.WhiteSmoke;

            Controls.Add(menuPanel);
            Controls.Add(spielPanel);
            Controls.Add(highscorePanel);
            Controls.Add(eintragPanel);
        }

        private void MenuErstellen()
        {
            menuTitelLabel.Text = "Simon / Senso";
            menuTitelLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            menuTitelLabel.AutoSize = true;
            menuTitelLabel.Location = new Point(240, 80);

            menuStartButton.Text = "Spiel starten";
            menuStartButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            menuStartButton.Size = new Size(220, 50);
            menuStartButton.Location = new Point(240, 220);

            menuHighscoreButton.Text = "Highscores";
            menuHighscoreButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            menuHighscoreButton.Size = new Size(220, 50);
            menuHighscoreButton.Location = new Point(240, 300);

            menuBeendenButton.Text = "Beenden";
            menuBeendenButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            menuBeendenButton.Size = new Size(220, 50);
            menuBeendenButton.Location = new Point(240, 380);

            menuPanel.Controls.Add(menuTitelLabel);
            menuPanel.Controls.Add(menuStartButton);
            menuPanel.Controls.Add(menuHighscoreButton);
            menuPanel.Controls.Add(menuBeendenButton);
        }

        private void SpielErstellen()
        {
            spielTitelLabel.Text = "Merkspiel";
            spielTitelLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            spielTitelLabel.AutoSize = true;
            spielTitelLabel.Location = new Point(280, 20);

            rundenLabel.Text = "Runde: 0";
            rundenLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            rundenLabel.AutoSize = true;
            rundenLabel.Location = new Point(50, 70);

            statusLabel.Text = "Merke dir die Reihenfolge...";
            statusLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            statusLabel.Size = new Size(500, 30);
            statusLabel.Location = new Point(50, 105);

            spielZurueckButton.Text = "Zurück ins Menü";
            spielZurueckButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            spielZurueckButton.Size = new Size(150, 35);
            spielZurueckButton.Location = new Point(520, 60);

            spielPanel.Controls.Add(spielTitelLabel);
            spielPanel.Controls.Add(rundenLabel);
            spielPanel.Controls.Add(statusLabel);
            spielPanel.Controls.Add(spielZurueckButton);

            for (int i = 0; i < 4; i++)
            {
                farbButtons[i] = new Button();
                farbButtons[i].Size = new Size(220, 220);
                farbButtons[i].Font = new Font("Segoe UI", 20, FontStyle.Bold);
                farbButtons[i].FlatStyle = FlatStyle.Flat;
                farbButtons[i].FlatAppearance.BorderSize = 2;
                farbButtons[i].BackColor = normaleFarben[i];
                farbButtons[i].UseVisualStyleBackColor = false;
                farbButtons[i].Tag = i;

                if (i == 0)
                {
                    farbButtons[i].Text = "1";
                    farbButtons[i].Location = new Point(90, 170);
                }
                else if (i == 1)
                {
                    farbButtons[i].Text = "2";
                    farbButtons[i].Location = new Point(390, 170);
                }
                else if (i == 2)
                {
                    farbButtons[i].Text = "3";
                    farbButtons[i].Location = new Point(90, 430);
                }
                else
                {
                    farbButtons[i].Text = "4";
                    farbButtons[i].Location = new Point(390, 430);
                }

                spielPanel.Controls.Add(farbButtons[i]);
            }

            anzeigeTimer.Interval = 700;
            weiterTimer.Interval = 1000;
        }

        private void HighscoreErstellen()
        {
            highscoreTitelLabel.Text = "Highscore-Liste";
            highscoreTitelLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            highscoreTitelLabel.AutoSize = true;
            highscoreTitelLabel.Location = new Point(220, 40);

            highscoreListBox.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            highscoreListBox.Size = new Size(400, 420);
            highscoreListBox.Location = new Point(150, 120);

            highscoreZurueckButton.Text = "Zurück ins Menü";
            highscoreZurueckButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            highscoreZurueckButton.Size = new Size(180, 45);
            highscoreZurueckButton.Location = new Point(260, 580);

            highscorePanel.Controls.Add(highscoreTitelLabel);
            highscorePanel.Controls.Add(highscoreListBox);
            highscorePanel.Controls.Add(highscoreZurueckButton);
        }

        private void EintragErstellen()
        {
            eintragTitelLabel.Text = "Spiel vorbei";
            eintragTitelLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            eintragTitelLabel.AutoSize = true;
            eintragTitelLabel.Location = new Point(260, 80);

            eintragInfoLabel.Text = "Du hast Runde 0 erreicht.\nTrage deinen Namen ein:";
            eintragInfoLabel.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            eintragInfoLabel.AutoSize = true;
            eintragInfoLabel.Location = new Point(200, 180);

            nameTextBox.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            nameTextBox.Size = new Size(300, 40);
            nameTextBox.Location = new Point(200, 280);
            nameTextBox.MaxLength = 20;

            speichernButton.Text = "Speichern";
            speichernButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            speichernButton.Size = new Size(140, 45);
            speichernButton.Location = new Point(200, 360);

            ohneSpeichernButton.Text = "Ohne Speichern";
            ohneSpeichernButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            ohneSpeichernButton.Size = new Size(160, 45);
            ohneSpeichernButton.Location = new Point(360, 360);

            eintragPanel.Controls.Add(eintragTitelLabel);
            eintragPanel.Controls.Add(eintragInfoLabel);
            eintragPanel.Controls.Add(nameTextBox);
            eintragPanel.Controls.Add(speichernButton);
            eintragPanel.Controls.Add(ohneSpeichernButton);
        }

        private void EventsVerbinden()
        {
            menuStartButton.Click += MenuStartButton_Click;
            menuHighscoreButton.Click += MenuHighscoreButton_Click;
            menuBeendenButton.Click += MenuBeendenButton_Click;

            spielZurueckButton.Click += SpielZurueckButton_Click;

            highscoreZurueckButton.Click += HighscoreZurueckButton_Click;

            speichernButton.Click += SpeichernButton_Click;
            ohneSpeichernButton.Click += OhneSpeichernButton_Click;

            anzeigeTimer.Tick += AnzeigeTimer_Tick;
            weiterTimer.Tick += WeiterTimer_Tick;

            foreach (Button button in farbButtons)
            {
                button.Click += FarbButton_Click;
            }
        }

        private void MenuStartButton_Click(object? sender, EventArgs e)
        {
            NeuesSpielStarten();
            ZeigePanel(spielPanel);
        }

        private void MenuHighscoreButton_Click(object? sender, EventArgs e)
        {
            HighscoresAnzeigen();
            ZeigePanel(highscorePanel);
        }

        private void MenuBeendenButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void SpielZurueckButton_Click(object? sender, EventArgs e)
        {
            SpielStoppenUndZurueckInsMenue();
        }

        private void AnzeigeTimer_Tick(object? sender, EventArgs e)
        {
            if (anzeigeIndex >= sequenz.Count)
            {
                anzeigeTimer.Stop();
                AlleButtonsNormal();
                spielerIstDran = true;
                AlleSpielButtonsAktiv(true);
                statusLabel.Text = "Jetzt bist du dran.";
                return;
            }

            int aktuellerButtonIndex = sequenz[anzeigeIndex];

            if (!buttonLeuchtet)
            {
                farbButtons[aktuellerButtonIndex].BackColor = helleFarben[aktuellerButtonIndex];
                buttonLeuchtet = true;
                anzeigeTimer.Interval = 500;
            }
            else
            {
                farbButtons[aktuellerButtonIndex].BackColor = normaleFarben[aktuellerButtonIndex];
                buttonLeuchtet = false;
                anzeigeIndex++;
                anzeigeTimer.Interval = 250;
            }
        }

        private void WeiterTimer_Tick(object? sender, EventArgs e)
        {
            weiterTimer.Stop();
            SequenzAnzeigen();
        }

        private void FarbButton_Click(object? sender, EventArgs e)
        {
            if (!spielerIstDran)
            {
                return;
            }

            if (sender is not Button gedrueckterButton)
            {
                return;
            }

            if (gedrueckterButton.Tag is not int index)
            {
                return;
            }

            ButtonKurzAufleuchten(index);

            if (index == sequenz[spielerIndex])
            {
                spielerIndex++;
                statusLabel.Text = "Richtig: " + spielerIndex + " / " + sequenz.Count;

                if (spielerIndex == sequenz.Count)
                {
                    RundeGeschafft();
                }
            }
            else
            {
                SpielVerloren();
            }
        }

        private void HighscoreZurueckButton_Click(object? sender, EventArgs e)
        {
            ZeigePanel(menuPanel);
        }

        private void SpeichernButton_Click(object? sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            if (name == "")
            {
                MessageBox.Show(
                    "Bitte einen Namen eingeben.",
                    "Hinweis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            highscores.Add(new HighscoreEintrag
            {
                Name = name,
                Runde = letzteErreichteRunde
            });

            highscores.Sort((a, b) => b.Runde.CompareTo(a.Runde));

            if (highscores.Count > 10)
            {
                highscores.RemoveRange(10, highscores.Count - 10);
            }

            nameTextBox.Text = "";
            ZeigePanel(menuPanel);
        }

        private void OhneSpeichernButton_Click(object? sender, EventArgs e)
        {
            nameTextBox.Text = "";
            ZeigePanel(menuPanel);
        }

        private void NeuesSpielStarten()
        {
            anzeigeTimer.Stop();
            weiterTimer.Stop();

            sequenz.Clear();
            runde = 1;
            spielerIndex = 0;
            anzeigeIndex = 0;
            buttonLeuchtet = false;
            spielerIstDran = false;

            rundenLabel.Text = "Runde: " + runde;
            statusLabel.Text = "Merke dir die Reihenfolge...";

            NeuenSchrittHinzufuegen();
            SequenzAnzeigen();
        }

        private void NeuenSchrittHinzufuegen()
        {
            int neuerWert = random.Next(0, 4);
            sequenz.Add(neuerWert);
        }

        private void SequenzAnzeigen()
        {
            AlleSpielButtonsAktiv(false);
            AlleButtonsNormal();

            anzeigeIndex = 0;
            buttonLeuchtet = false;
            spielerIndex = 0;
            spielerIstDran = false;

            statusLabel.Text = "Merke dir die Reihenfolge...";
            anzeigeTimer.Interval = 700;
            anzeigeTimer.Start();
        }

        private void RundeGeschafft()
        {
            spielerIstDran = false;
            AlleSpielButtonsAktiv(false);

            statusLabel.Text = "Richtig! Nächste Runde...";
            runde++;
            rundenLabel.Text = "Runde: " + runde;

            NeuenSchrittHinzufuegen();
            weiterTimer.Start();
        }

        private void SpielVerloren()
        {
            anzeigeTimer.Stop();
            weiterTimer.Stop();
            spielerIstDran = false;

            AlleSpielButtonsAktiv(false);
            AlleButtonsNormal();

            letzteErreichteRunde = runde;
            eintragInfoLabel.Text = "Du hast Runde " + letzteErreichteRunde + " erreicht.\nTrage deinen Namen ein:";
            nameTextBox.Text = "";

            ZeigePanel(eintragPanel);
        }

        private void SpielStoppenUndZurueckInsMenue()
        {
            anzeigeTimer.Stop();
            weiterTimer.Stop();
            spielerIstDran = false;
            AlleSpielButtonsAktiv(false);
            AlleButtonsNormal();
            ZeigePanel(menuPanel);
        }

        // Hilfsmethoden
        private void HighscoresAnzeigen()
        {
            highscoreListBox.Items.Clear();

            if (highscores.Count == 0)
            {
                highscoreListBox.Items.Add("Noch keine Einträge vorhanden.");
                return;
            }

            for (int i = 0; i < highscores.Count; i++)
            {
                string text = (i + 1) + ". " + highscores[i].Name + " - Runde " + highscores[i].Runde;
                highscoreListBox.Items.Add(text);
            }
        }

        private void ZeigePanel(Panel panel)
        {
            menuPanel.Visible = false;
            spielPanel.Visible = false;
            highscorePanel.Visible = false;
            eintragPanel.Visible = false;

            panel.Visible = true;
            panel.BringToFront();
        }

        private void AlleSpielButtonsAktiv(bool aktiv)
        {
            foreach (Button button in farbButtons)
            {
                button.Enabled = aktiv;
            }
        }

        private void AlleButtonsNormal()
        {
            for (int i = 0; i < farbButtons.Length; i++)
            {
                farbButtons[i].BackColor = normaleFarben[i];
            }
        }

        private void ButtonKurzAufleuchten(int index)
        {
            farbButtons[index].BackColor = helleFarben[index];

            System.Windows.Forms.Timer klickTimer = new System.Windows.Forms.Timer();
            klickTimer.Interval = 150;

            klickTimer.Tick += (object? sender, EventArgs e) =>
            {
                klickTimer.Stop();
                klickTimer.Dispose();
                farbButtons[index].BackColor = normaleFarben[index];
            };

            klickTimer.Start();
        }
    }
}