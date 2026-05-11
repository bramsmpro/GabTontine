using GabTontine.BLL;
using GabTontine.DAL;

namespace GabTontine.UI
{
    public partial class FormLogin : Form
    {
        private readonly GabTontineContext _context;
        private readonly AuthService _authService;
        private TextBox txtLogin = new();
        private TextBox txtMdp = new();
        private Label lblErreur = new();

        public FormLogin()
        {
            InitializeComponent();
            _context = new GabTontineContext();
            DatabaseInitializer.Initialize(_context);
            _authService = new AuthService(_context);
            ConfigurerUI();
        }

        private void ConfigurerUI()
        {
            this.Text = "GabTontine";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // ── Panneau gauche (visuel) ──
            var pnlGauche = new Panel
            {
                Size = new Size(420, 600),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 58, 107)
            };
            this.Controls.Add(pnlGauche);

            // Cercles décoratifs
            var cercle1 = new Panel
            {
                Size = new Size(300, 300),
                Location = new Point(-80, -80),
                BackColor = Color.FromArgb(40, 255, 255, 255)
            };
            cercle1.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(30, 255, 255, 255)),
                    0, 0, 300, 300);
            };
            pnlGauche.Controls.Add(cercle1);

            var cercle2 = new Panel
            {
                Size = new Size(200, 200),
                Location = new Point(250, 400),
                BackColor = Color.Transparent
            };
            cercle2.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(20, 255, 255, 255)),
                    0, 0, 200, 200);
            };
            pnlGauche.Controls.Add(cercle2);

            // Logo
            var lblEmoji = new Label
            {
                Text = "🇬🇦",
                Font = new Font("Segoe UI Emoji", 52),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 130),
                Size = new Size(420, 90)
            };
            pnlGauche.Controls.Add(lblEmoji);

            var lblAppName = new Label
            {
                Text = "GabTontine",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 225),
                Size = new Size(420, 50)
            };
            pnlGauche.Controls.Add(lblAppName);

            var lblTagline = new Label
            {
                Text = "Gérez vos tontines\nen toute simplicité",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(180, 210, 240),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 280),
                Size = new Size(420, 55)
            };
            pnlGauche.Controls.Add(lblTagline);

            var lblVersion = new Label
            {
                Text = "Version 1.0 · Gabon",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 180, 220),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 555),
                Size = new Size(420, 22)
            };
            pnlGauche.Controls.Add(lblVersion);

            // ── Panneau droit (formulaire) ──
            var pnlDroit = new Panel
            {
                Size = new Size(480, 600),
                Location = new Point(420, 0),
                BackColor = Color.White
            };
            this.Controls.Add(pnlDroit);

            var lblBienvenue = new Label
            {
                Text = "Bienvenue !",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 107),
                Location = new Point(50, 80),
                Size = new Size(380, 42)
            };
            pnlDroit.Controls.Add(lblBienvenue);

            var lblSub = new Label
            {
                Text = "Connectez-vous à votre compte",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(50, 125),
                Size = new Size(380, 24)
            };
            pnlDroit.Controls.Add(lblSub);

            // Séparateur
            pnlDroit.Controls.Add(new Panel
            {
                Size = new Size(380, 1),
                Location = new Point(50, 162),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            // Identifiant
            pnlDroit.Controls.Add(new Label
            {
                Text = "Identifiant",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(50, 180),
                Size = new Size(380, 20)
            });

            txtLogin = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(50, 205),
                Size = new Size(380, 32),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"
            };
            pnlDroit.Controls.Add(txtLogin);

            // Mot de passe
            pnlDroit.Controls.Add(new Label
            {
                Text = "Mot de passe",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(50, 255),
                Size = new Size(380, 20)
            });

            txtMdp = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(50, 280),
                Size = new Size(380, 32),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                Text = "admin123"
            };
            pnlDroit.Controls.Add(txtMdp);

            // Erreur
            lblErreur = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(50, 322),
                Size = new Size(380, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlDroit.Controls.Add(lblErreur);

            // Bouton connexion
            var btnConnecter = new Button
            {
                Text = "Se connecter →",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(26, 58, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(50, 350),
                Size = new Size(380, 45),
                Cursor = Cursors.Hand
            };
            btnConnecter.FlatAppearance.BorderSize = 0;
            btnConnecter.Click += Connecter;
            pnlDroit.Controls.Add(btnConnecter);

            // Séparateur "ou"
            var pnlOu = new Panel
            {
                Location = new Point(50, 410),
                Size = new Size(380, 20)
            };
            pnlDroit.Controls.Add(pnlOu);

            pnlOu.Controls.Add(new Panel
            {
                Size = new Size(155, 1),
                Location = new Point(0, 10),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            pnlOu.Controls.Add(new Label
            {
                Text = "ou",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(165, 0),
                Size = new Size(30, 20),
                TextAlign = ContentAlignment.MiddleCenter
            });

            pnlOu.Controls.Add(new Panel
            {
                Size = new Size(155, 1),
                Location = new Point(205, 10),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            // Bouton inscription
            var btnInscrire = new Button
            {
                Text = "Créer un compte",
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(26, 58, 107),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(50, 440),
                Size = new Size(380, 45),
                Cursor = Cursors.Hand
            };
            btnInscrire.FlatAppearance.BorderSize = 1;
            btnInscrire.FlatAppearance.BorderColor = Color.FromArgb(26, 58, 107);
            btnInscrire.Click += (s, e) =>
            {
                var form = new FormInscription(_context, _authService);
                form.ShowDialog();
            };
            pnlDroit.Controls.Add(btnInscrire);

            // Enter pour connecter
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) Connecter(s, e);
            };
        }

        private void Connecter(object? sender, EventArgs e)
        {
            lblErreur.Text = "";
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtMdp.Text))
            {
                lblErreur.Text = "❌ Veuillez remplir tous les champs.";
                return;
            }

            if (_authService.Connecter(txtLogin.Text.Trim(), txtMdp.Text))
            {
                var dashboard = new FormDashboard(_context, _authService);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                lblErreur.Text = "❌ Identifiant ou mot de passe incorrect.";
                txtMdp.Clear();
                txtMdp.Focus();
            }
        }
    }
}