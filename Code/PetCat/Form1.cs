using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Media;

namespace PetCat
{
    public partial class Form1 : Form
    {
        // --- Stats du Tamagotchi ---
        private int faim = 100;
        private int soif = 100;
        private int energie = 100;
        private int affection = 100;

        // --- États ---
        private enum State { Sleeping = 0, Walking = 1, Idle = 2, Eating = 3, Playing = 2, Drinking = 4 }
        private State currentState = State.Idle;

        // --- Outils ---
        private System.Windows.Forms.Timer lifeCycleTimer;
        private System.Windows.Forms.Timer actionTimer;
        private Random random = new Random();
        private int targetX, targetY;
        private int speed = 5;
        private bool isDragging = false;
        private Point lastCursorPos;

        private bool isDoNotDisturb = false;

        // --- Mini-Jeu Laser ---
        private bool isPlayingLaser = false;

        // --- Lecteurs Audio ---
        private SoundPlayer soundMeow;
        private SoundPlayer soundPurr;

        private ToolStripMenuItem dndMenuItem;
        private ToolStripMenuItem statsMenuItem; // Référence pour mise à jour langue

        // --- Messages et Interface ---
        private string currentMessage = "";
        private System.Windows.Forms.Timer messageTimer;
        private bool showStats = false;

        private int topMargin = 110;

        // --- Animation & Graphismes ---
        private Image spriteSheet;
        private System.Windows.Forms.Timer animationTimer;
        private int currentFrameIndex = 0;
        private int totalFramesPerRow = 8;

        private int frameWidth = 32;
        private int frameHeight = 32;
        private float scaleFactor = 4f;

        private bool isFacingRight = true;

        // --- COEUR ---
        private Image heartImg;
        private List<HeartParticle> hearts = new List<HeartParticle>();

        private class HeartParticle
        {
            public float X, Y;
            public float SpeedY;
            public float DriftX;
            public float Size;
        }

        // ==========================================
        // --- AJOUT LANGUES : Variables et Enum ---
        // ==========================================
        private enum Language { French, English, Tamazight, Arabic }
        private Language currentLanguage = Language.French; // Langue par défaut
        private Dictionary<Language, Dictionary<string, string>> translations;
        // ==========================================

        public Form1()
        {
            InitializeComponent();

            // 1. D'abord on charge les traductions
            LoadTranslations();

            LoadResources();

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;

            int scaledW = (int)(frameWidth * scaleFactor);
            int scaledH = (int)(frameHeight * scaleFactor);

            this.Width = scaledW;
            this.Height = scaledH + topMargin;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;
            this.DoubleBuffered = true;

            InitializeAnimationTimer();
            InitializeTimers();

            // 2. On initialise le menu après avoir chargé les langues
            InitializeContextMenu();
        }

        // ==========================================
        // --- AJOUT LANGUES : La méthode à compléter ---
        // ==========================================
        private void LoadTranslations()
        {
            translations = new Dictionary<Language, Dictionary<string, string>>();

            // --- FRANÇAIS ---
            translations[Language.French] = new Dictionary<string, string> {
                { "menu_feed", "Donner à manger" },
                { "menu_drink", "Donner à boire" },
                { "menu_pet", "Caresser" },
                { "menu_game", "Jeu de la souris" },
                { "menu_dnd", "Ne pas déranger (Panier)" },
                { "menu_stats", "Afficher les besoins" },
                { "menu_quit", "Quitter" },
                { "menu_lang", "Langue / Language" },

                { "msg_yum", "Miam !" },
                { "msg_slurp", "Slurp !" },
                { "msg_purr", "Prrr..." },
                { "msg_where_mouse", "Où est la souris ?!" },
                { "msg_stop_play", "Fini de jouer." },
                { "msg_caught", "ATTRAPÉ !!" },
                { "msg_sleep", "Je vais au lit..." },
                { "msg_wake", "Je suis réveillé !" },
                { "msg_hungry", "J'ai faim !" },
                { "msg_thirsty", "J'ai soif !" },
                { "msg_revived", "Réveillé !" }, // Quand il se réveille tout seul
                
                { "stat_hunger", "FAIM" },
                { "stat_thirst", "SOIF" },
                { "stat_love", "AMOUR" },
                { "stat_energy", "ÉNERGIE" }
            };

            // --- ANGLAIS ---
            translations[Language.English] = new Dictionary<string, string> {
                { "menu_feed", "Feed" },
                { "menu_drink", "Give Water" },
                { "menu_pet", "Pet" },
                { "menu_game", "Mouse Game (Chase)" },
                { "menu_dnd", "Do Not Disturb (Sleep)" },
                { "menu_stats", "Show Needs" },
                { "menu_quit", "Quit" },
                { "menu_lang", "Language" },

                { "msg_yum", "Yum!" },
                { "msg_slurp", "Slurp!" },
                { "msg_purr", "Purr..." },
                { "msg_where_mouse", "Where is the mouse?!" },
                { "msg_stop_play", "Done playing." },
                { "msg_caught", "CAUGHT IT!!" },
                { "msg_sleep", "Going to sleep..." },
                { "msg_wake", "I'm awake!" },
                { "msg_hungry", "I'm hungry!" },
                { "msg_thirsty", "I'm thirsty!" },
                { "msg_revived", "Awake!" },

                { "stat_hunger", "HUNGER" },
                { "stat_thirst", "THIRST" },
                { "stat_love", "LOVE" },
                { "stat_energy", "ENERGY" }
            };

            // --- TAMAZIGHT (KABYLE) ---
            // TODO : REMPLACE LES VALEURS PAR TES TRADUCTIONS ICI
            translations[Language.Tamazight] = new Dictionary<string, string> {
                { "menu_feed", "ⵙⴻⵛⵛ" },  // Exemple
                { "menu_drink", "ⵙⵙⵡ-ⵉⵜ" }, // Exemple
                { "menu_pet", "ⵀⴻⵍⵍⴻⵍ" },
                { "menu_game", "ⵓⵔⴰⵔ ⵏ ⵓⵖⴻⵔⴷⴰ" },
                { "menu_dnd", "ⵓⵔ ⵙⴷⵓⵇⵓⵙ ⴰⵔⴰ" },
                { "menu_stats", "ⵙⴽⴻⵏ-ⴷ ⵜⵉⵊⵎⵓⵢⴰ" },
                { "menu_quit", "ⴼⴼⴻⵖ" },
                { "menu_lang", "ⴱⴻⴷⴷⴻⵍ ⵜⵓⵜⵍⴰⵢⵜ" },

                { "msg_yum", "ⴱⵏⵉⵏ!" },
                { "msg_slurp", "ⵙⵍⵓⵔⴱ!" },
                { "msg_purr", "ⵀⵔⵔ..." },
                { "msg_where_mouse", "ⴰⵏⴷⴰ-ⵜ ⵓⵖⴻⵔⴷⴰ?!" },
                { "msg_stop_play", "ⴽⴼⵉⵖ ⵓⵔⴰⵔ." },
                { "msg_caught", "ⵟⵟⴼⴻⵖ-ⵜ!" },
                { "msg_sleep", "ⴰⴷ ⵕⵃⵓⵖ ⴰⴷ ⴳⵏⴻⵖ..." },
                { "msg_wake", "ⵓⴽⵉⵖ-ⴷ!" },
                { "msg_hungry", "ⵍⵍⵓⵥⴻⵖ!" },
                { "msg_thirsty", "ⴼⴼⵓⴷⴻⵖ!" },
                { "msg_revived", "ⵓⴽⵉⵖ!" },

                { "stat_hunger", "ⵍⴰⵥ" },
                { "stat_thirst", "ⴼⴼⴰⴷ" },
                { "stat_love", "ⵜⴰⵢⵔⵉ" },
                { "stat_energy", "ⵜⴰⵣⵎⴻⵔⵜ" }
            };

            // --- ARABE ---
            // TODO : REMPLACE LES VALEURS PAR TES TRADUCTIONS ICI
            translations[Language.Arabic] = new Dictionary<string, string> {
                { "menu_feed", "إطعام" },
                { "menu_drink", "سقي" },
                { "menu_pet", "مداعبة" },
                { "menu_game", "لعبة الفأر" },
                { "menu_dnd", "لا تزعجني (نوم)" },
                { "menu_stats", "عرض الاحتياجات" },
                { "menu_quit", "خروج" },
                { "menu_lang", "اللغة" },

                { "msg_yum", "لذيذ !" },
                { "msg_slurp", "رشف !" },
                { "msg_purr", "خرخرة..." },
                { "msg_where_mouse", "أين الفأر ؟!" },
                { "msg_stop_play", "انتهى اللعب." },
                { "msg_caught", "أمسكت به !!" },
                { "msg_sleep", "سأذهب للنوم..." },
                { "msg_wake", "لقد استيقظت !" },
                { "msg_hungry", "أنا جائع !" },
                { "msg_thirsty", "أنا عطشان !" },
                { "msg_revived", "مستيقظ !" },

                { "stat_hunger", "جوع" },
                { "stat_thirst", "عطش" },
                { "stat_love", "حب" },
                { "stat_energy", "طاقة" }
            };
        }

        // Fonction utilitaire pour récupérer le texte traduit
        private string GetText(string key)
        {
            if (translations.ContainsKey(currentLanguage) && translations[currentLanguage].ContainsKey(key))
            {
                return translations[currentLanguage][key];
            }
            return key; // Retourne la clé si traduction non trouvée
        }

        // Fonction pour changer la langue et recharger le menu
        private void ChangeLanguage(Language lang)
        {
            currentLanguage = lang;
            InitializeContextMenu(); 
            this.Invalidate(); 
        }
        // ==========================================


        private void Form1_Load(object sender, EventArgs e) { }

        private void LoadResources()
        {
            try { spriteSheet = Properties.Resources.cat_spritesheet; } catch { }
            try { if (Properties.Resources.ResourceManager.GetObject("heart") != null) heartImg = Properties.Resources.heart; } catch { }
            try
            {
                if (Properties.Resources.ResourceManager.GetObject("meow") != null) soundMeow = new SoundPlayer(Properties.Resources.meow);
                if (Properties.Resources.ResourceManager.GetObject("purr") != null) soundPurr = new SoundPlayer(Properties.Resources.purr);
            }
            catch { }
        }

        private void PlaySound(string type)
        {
            if (isDoNotDisturb) return;
            try
            {
                if (type == "meow" && soundMeow != null) soundMeow.Play();
                else if (type == "purr" && soundPurr != null) soundPurr.Play();
            }
            catch { }
        }

        private void SpawnHearts(int count)
        {
            if (heartImg == null) return;
            for (int i = 0; i < count; i++)
            {
                HeartParticle h = new HeartParticle();
                h.X = (this.Width / 2) - 10 + random.Next(-15, 15);
                h.Y = topMargin + 10 + random.Next(0, 20);
                h.SpeedY = (float)(random.NextDouble() * 1.5 + 0.5);
                h.DriftX = (float)(random.NextDouble() * 1.0 - 0.5);
                h.Size = random.Next(16, 24);
                hearts.Add(h);
            }
        }

        private void InitializeAnimationTimer()
        {
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 240;
            animationTimer.Tick += (s, e) => {
                int targetInterval;
                if (currentState == State.Walking)
                {
                    targetInterval = 120;
                } else if(currentState == State.Sleeping)
                {
                    targetInterval = 600;
                } else
                {
                    targetInterval = 240;
                }

                if (animationTimer.Interval != targetInterval) animationTimer.Interval = targetInterval;
                currentFrameIndex = (currentFrameIndex + 1) % totalFramesPerRow;
                this.Invalidate();
            };
            animationTimer.Start();
        }

        private void InitializeTimers()
        {
            lifeCycleTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            lifeCycleTimer.Tick += UpdateStats;
            lifeCycleTimer.Start();

            actionTimer = new System.Windows.Forms.Timer { Interval = 50 };
            actionTimer.Tick += UpdateAction;
            actionTimer.Start();
        }

        private void InitializeContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            // --- SOUS-MENU LANGUES ---
            ToolStripMenuItem langItem = new ToolStripMenuItem(GetText("menu_lang"));

            ToolStripMenuItem frItem = new ToolStripMenuItem("Français");
            frItem.Click += (s, e) => ChangeLanguage(Language.French);

            ToolStripMenuItem enItem = new ToolStripMenuItem("English");
            enItem.Click += (s, e) => ChangeLanguage(Language.English);

            ToolStripMenuItem kabItem = new ToolStripMenuItem("ⵜⴰⵎⴰⵣⵉⵖⵜ");
            kabItem.Click += (s, e) => ChangeLanguage(Language.Tamazight);

            ToolStripMenuItem arItem = new ToolStripMenuItem("العربية");
            arItem.Click += (s, e) => ChangeLanguage(Language.Arabic);

            langItem.DropDownItems.Add(frItem);
            langItem.DropDownItems.Add(enItem);
            langItem.DropDownItems.Add(kabItem);
            langItem.DropDownItems.Add(arItem);

            menu.Items.Add(langItem);
            menu.Items.Add("-");
            // -------------------------

            dndMenuItem = new ToolStripMenuItem(GetText("menu_dnd"));
            dndMenuItem.CheckOnClick = true;
            dndMenuItem.Checked = isDoNotDisturb; // Garde l'état
            dndMenuItem.Click += (s, e) => {
                if (dndMenuItem.Checked) ActivateDoNotDisturb();
                else WakeUp();
            };
            menu.Items.Add(dndMenuItem);

            menu.Items.Add("-");

            menu.Items.Add(GetText("menu_feed"), null, (s, e) => {
                if (isDoNotDisturb) WakeUp();
                faim = Math.Min(100, faim + 30);
                StartActivity(State.Eating, 4000, GetText("msg_yum"));
            });

            menu.Items.Add(GetText("menu_drink"), null, (s, e) => {
                if (isDoNotDisturb) WakeUp();
                soif = Math.Min(100, soif + 30);
                StartActivity(State.Drinking, 4000, GetText("msg_slurp"));
            });

            menu.Items.Add(GetText("menu_pet"), null, (s, e) => {
                if (isDoNotDisturb) WakeUp();
                affection = Math.Min(100, affection + 20);
                PlaySound("purr");
                SpawnHearts(5);
                StartActivity(State.Playing, 2000, GetText("msg_purr"));
            });

            menu.Items.Add(GetText("menu_game"), null, (s, e) => {
                if (isDoNotDisturb) WakeUp();
                isPlayingLaser = !isPlayingLaser;
                if (isPlayingLaser)
                {
                    speed = 12;
                    ShowMessage(GetText("msg_where_mouse"));
                    currentState = State.Walking;
                }
                else
                {
                    speed = 5;
                    currentState = State.Idle;
                    ShowMessage(GetText("msg_stop_play"));
                }
            });

            menu.Items.Add("-");
            statsMenuItem = new ToolStripMenuItem(GetText("menu_stats"));
            statsMenuItem.Checked = showStats;
            statsMenuItem.Click += (s, e) => { showStats = !showStats; statsMenuItem.Checked = showStats; this.Invalidate(); };
            menu.Items.Add(statsMenuItem);
            menu.Items.Add("-");
            menu.Items.Add(GetText("menu_quit"), null, (s, e) => Application.Exit());

            this.ContextMenuStrip = menu;
        }

        private void ActivateDoNotDisturb()
        {
            isDoNotDisturb = true;
            if (dndMenuItem != null) dndMenuItem.Checked = true;
            ShowMessage(GetText("msg_sleep"));
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            targetX = screen.Right - this.Width;
            targetY = screen.Bottom - this.Height;
            isFacingRight = true;
            currentState = State.Walking;
            this.Invalidate();
        }

        private void WakeUp()
        {
            isDoNotDisturb = false;
            if (dndMenuItem != null) dndMenuItem.Checked = false;
            currentState = State.Idle;
            PlaySound("meow");
            ShowMessage(GetText("msg_wake"));
            this.Invalidate();
        }

        private void StartActivity(State state, int durationMs, string message)
        {
            currentState = state;
            ShowMessage(message);

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = durationMs;
            t.Tick += (s, e) => {
                if (isDoNotDisturb)
                {
                    Rectangle screen = Screen.PrimaryScreen.WorkingArea;
                    int dist = Math.Abs((screen.Right - this.Width) - Location.X) + Math.Abs((screen.Bottom - this.Height) - Location.Y);
                    if (dist > 20) currentState = State.Walking;
                    else currentState = State.Sleeping;
                }
                else
                {
                    currentState = State.Idle;
                }
                t.Stop();
                t.Dispose();
            };
            t.Start();
        }

        private void UpdateStats(object sender, EventArgs e)
        {
            if (currentState == State.Eating || currentState == State.Drinking) return;

            if (currentState == State.Sleeping)
            {
                energie += 5;
                faim -= 1;
            }
            else
            {
                faim -= 1;
                soif -= 2;
                energie -= 1;
                affection -= 1;
            }

            faim = Math.Min(100, Math.Max(0, faim));
            soif = Math.Min(100, Math.Max(0, soif));
            energie = Math.Min(100, Math.Max(0, energie));
            affection = Math.Min(100, Math.Max(0, affection));

            CheckVitalSigns();
            if (showStats) this.Invalidate();
        }

        private void CheckVitalSigns()
        {
            if (currentState == State.Eating || currentState == State.Drinking || currentState == State.Playing) return;

            if (isDoNotDisturb)
            {
                if (currentState != State.Walking) currentState = State.Sleeping;
                return;
            }

            if (energie < 10) currentState = State.Sleeping;
            else if (currentState == State.Sleeping && energie > 90) { currentState = State.Idle; ShowMessage(GetText("msg_revived")); }
            else if (faim < 20) ShowMessage(GetText("msg_hungry"));
            else if (soif < 20) ShowMessage(GetText("msg_thirsty"));
        }

        private void UpdateAction(object sender, EventArgs e)
        {
            if (hearts.Count > 0)
            {
                for (int i = hearts.Count - 1; i >= 0; i--)
                {
                    HeartParticle h = hearts[i];
                    h.Y -= h.SpeedY;
                    h.X += h.DriftX;
                    h.Size -= 0.5f;
                    if (h.Size <= 0 || h.Y < 0) hearts.RemoveAt(i);
                }
                this.Invalidate();
            }

            if (isDragging) return;

            if (isPlayingLaser)
            {
                Point cursor = Cursor.Position;
                int spriteHeight = this.Height - topMargin;
                targetX = cursor.X - (this.Width / 2);
                targetY = cursor.Y - topMargin - (spriteHeight / 2);

                int catCenterX = Location.X + (this.Width / 2);
                int catCenterY = Location.Y + topMargin + (spriteHeight / 2);
                int distance = (int)Math.Sqrt(Math.Pow(catCenterX - cursor.X, 2) + Math.Pow(catCenterY - cursor.Y, 2));

                if (distance < 30)
                {
                    EndLaserGame(true);
                    return;
                }

                currentState = State.Walking;
                MoveTowardsTarget();
                return;
            }

            if (currentState == State.Eating || currentState == State.Drinking) return;
            if (currentState == State.Sleeping && isDoNotDisturb) return;

            switch (currentState)
            {
                case State.Walking:
                    MoveTowardsTarget();
                    break;
                case State.Idle:
                    if (isDoNotDisturb)
                    {
                        currentState = State.Walking;
                    }
                    else
                    {
                        int rng = random.Next(1000);
                        if (rng < 20)
                        {
                            PickNewTarget();
                            currentState = State.Walking;
                        }
                        else if (affection > 80 && rng > 995)
                        {
                            PlaySound("purr");
                            ShowMessage(GetText("msg_purr"));
                            SpawnHearts(1);
                        }
                    }
                    break;
            }
        }

        private void EndLaserGame(bool win)
        {
            isPlayingLaser = false;
            speed = 5;

            if (win)
            {
                affection = Math.Min(100, affection + 15);
                energie = Math.Min(100, energie + 10);
                faim -= 5;
                PlaySound("meow");
                SpawnHearts(10);
                StartActivity(State.Playing, 3000, GetText("msg_caught"));
            }
        }

        private void PickNewTarget()
        {
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            targetX = random.Next(screen.Left, screen.Right - Width);
            targetY = random.Next(screen.Top, screen.Bottom - Height);
            isFacingRight = (targetX > this.Location.X);
        }

        private void MoveTowardsTarget()
        {
            int dx = targetX - Location.X;
            int dy = targetY - Location.Y;

            if (Math.Abs(dx) <= speed && Math.Abs(dy) <= speed)
            {
                if (isPlayingLaser) return;

                if (isDoNotDisturb)
                {
                    this.Location = new Point(targetX, targetY);
                    currentState = State.Sleeping;
                }
                else
                {
                    currentState = State.Idle;
                }
                return;
            }

            int moveX = 0;
            if (Math.Abs(dx) <= speed) moveX = dx;
            else moveX = dx > 0 ? speed : -speed;

            int moveY = 0;
            if (Math.Abs(dy) <= speed) moveY = dy;
            else moveY = dy > 0 ? speed : -speed;

            this.Location = new Point(Location.X + moveX, Location.Y + moveY);

            if (isDoNotDisturb) isFacingRight = true;
            else isFacingRight = (moveX >= 0);
        }

        private void ShowMessage(string msg)
        {
            currentMessage = msg;
            if (messageTimer == null)
            {
                messageTimer = new System.Windows.Forms.Timer { Interval = 3000 };
                messageTimer.Tick += (s, e) => { currentMessage = ""; messageTimer.Stop(); this.Invalidate(); };
            }
            messageTimer.Stop();
            messageTimer.Start();
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            // 1. Dessin des stats (Texte traduit via GetText)
            if (showStats && !isDoNotDisturb)
            {
                int drawYOffset = (this.Bottom > Screen.PrimaryScreen.WorkingArea.Bottom - 50) ? -100 : 0;
                DrawBar(g, GetText("stat_hunger"), faim, 45 + drawYOffset, Color.Orange);
                DrawBar(g, GetText("stat_thirst"), soif, 60 + drawYOffset, Color.DeepSkyBlue);
                DrawBar(g, GetText("stat_love"), affection, 75 + drawYOffset, Color.HotPink);
                DrawBar(g, GetText("stat_energy"), energie, 90 + drawYOffset, Color.LimeGreen);
            }

            // 2. Dessin du message
            if (!string.IsNullOrEmpty(currentMessage))
            {
                g.FillRectangle(Brushes.White, 10, 110, 150, 30);
                g.DrawRectangle(Pens.Black, 10, 110, 150, 30);

                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;

                // Choix de la police
                string fontName = "Segoe UI"; // Défaut moderne
                if (currentLanguage == Language.Tamazight) fontName = "Ebrima"; // Obligatoire pour Tifinagh

                if (currentLanguage == Language.Arabic)
                {
                    format.FormatFlags = StringFormatFlags.DirectionRightToLeft;
                }

                // On crée la police avec le bon nom
                Font msgFont = new Font(fontName, 9, FontStyle.Bold);

                RectangleF rect = new RectangleF(10, 110, 150, 30);
                g.DrawString(currentMessage, msgFont, Brushes.Black, rect, format);
            }

            // 3. Dessin du Chat
            if (spriteSheet != null)
            {
                int rowIndex = (int)currentState;
                if (currentState == State.Playing) rowIndex = (int)State.Idle;

                int sourceX = currentFrameIndex * frameWidth;
                int sourceY = rowIndex * frameHeight;

                Rectangle sourceRect = new Rectangle(sourceX, sourceY, frameWidth, frameHeight);
                Rectangle destRect = new Rectangle(0, topMargin, (int)(frameWidth * scaleFactor), (int)(frameHeight * scaleFactor));

                GraphicsState state = g.Save();

                if (!isFacingRight && currentState == State.Walking)
                {
                    g.TranslateTransform(destRect.Width, 0);
                    g.ScaleTransform(-1.0f, 1.0f);
                    destRect.X = -destRect.X;
                }

                g.DrawImage(spriteSheet, destRect, sourceRect, GraphicsUnit.Pixel);
                g.Restore(state);
            }

            if (heartImg != null && hearts.Count > 0)
            {
                foreach (HeartParticle h in hearts)
                {
                    if (h.Size > 0)
                    {
                        g.DrawImage(heartImg, new Rectangle((int)h.X, (int)h.Y, (int)h.Size, (int)h.Size));
                    }
                }
            }
        }

        private void DrawBar(Graphics g, string label, int value, int y, Color color)
        {
            // 1. Dessin de la barre (Graphique) - On garde le lissage pour les formes géométriques si on veut
            g.FillRectangle(Brushes.LightGray, 65, y, 60, 10);
            int width = (int)((value / 100.0) * 60);
            Brush fillBrush = (value < 20) ? Brushes.Red : new SolidBrush(color);
            g.FillRectangle(fillBrush, 65, y, width, 10);
            g.DrawRectangle(Pens.Black, 65, y, 60, 10);

            // 2. Préparation du texte
            string fontName = "Tahoma";
            // On augmente légèrement la taille car sans lissage, le texte parait plus petit
            float fontSize = 8f;

            if (currentLanguage == Language.Tamazight)
            {
                fontName = "Ebrima"; // Obligatoire pour Tifinagh
                fontSize = 9f;       // Un peu plus grand pour bien voir les symboles
            }
            else if (currentLanguage == Language.Arabic)
            {
                fontName = "Segoe UI";
                fontSize = 8f;
            }

            Font statFont = new Font(fontName, fontSize, FontStyle.Bold);

            // --- CORRECTION DU GLOW MAGENTA ---
            // On sauvegarde le mode de rendu actuel
            var originalMode = g.TextRenderingHint;

            // On force le mode "Pixel" (sans lissage) pour éviter le mélange avec le magenta
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;

            // --- DESSIN DU TEXTE ---
            StringFormat sf = new StringFormat();
            if (currentLanguage == Language.Arabic)
            {
                sf.FormatFlags = StringFormatFlags.DirectionRightToLeft;
                // Petit ajustement de position
                g.DrawString(label, statFont, Brushes.LightGray, 62, y - 4, sf);
            }
            else
            {
                // Couleur noire (Brushes.Black) passe mieux que le gris sans lissage
                g.DrawString(label, statFont, Brushes.LightGray, 0, y - 4);
            }

            // IMPORTANT : On remet le mode de rendu normal pour le reste (comme les bulles de message)
            g.TextRenderingHint = originalMode;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursorPos = e.Location;

                if (currentState != State.Sleeping)
                {
                    affection = Math.Min(100, affection + 5);
                    StartActivity(State.Playing, 1000, "<3");
                    PlaySound("meow");
                    SpawnHearts(1);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (isDragging)
            {
                this.Location = new Point((this.Location.X - lastCursorPos.X) + e.X, (this.Location.Y - lastCursorPos.Y) + e.Y);
                this.Update();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            isDragging = false;
        }
    }
}