using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormInscription : Form
    {
        private readonly GabTontineContext _context;
        private readonly AuthService _authService;

        private TextBox txtLogin = new();
        private TextBox txtMotDePasse = new();
        private TextBox txtConfirmer = new();
        private TextBox txtNom = new();
        private TextBox txtPrenom = new();
        private TextBox txtTelephone = new();
        private TextBox txtEmail = new();
        private ComboBox cboRole = new();
        private Label lblErreur = new();

        public FormInscription(GabTontineContext context, AuthService authService)
        {
            InitializeComponent();
            _context = context;
            _authService = authService;
            ConfigurerUI();
        }

        private void ConfigurerUI()
        {
            this.Text = "GabTontine – Créer un compte";
            this.Size = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // ── Panneau gauche ──
            var pnlGauche = new Panel
            {
                Size = new Size(380, 620),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(39, 174, 96)
            };
            this.Controls.Add(pnlGauche);

            pnlGauche.Controls.Add(new Label
            {
                Text = "🇬🇦",
                Font = new Font("Segoe UI Emoji", 52),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 100),
                Size = new Size(380, 90)
            });

            pnlGauche.Controls.Add(new Label
            {
                Text = "Rejoignez GabTontine",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 200),
                Size = new Size(380, 40)
            });

            pnlGauche.Controls.Add(new Label
            {
                Text = "Créez votre compte\nlibremenent et rejoignez\nune tontine via invitation",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(200, 240, 210),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 255),
                Size = new Size(380, 75)
            });

            // ── Panneau droit ──
            var pnlDroit = new Panel
            {
                Size = new Size(520, 620),
                Location = new Point(380, 0),
                BackColor = Color.White
            };
            this.Controls.Add(pnlDroit);

            pnlDroit.Controls.Add(new Label
            {
                Text = "Créer un compte",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 107),
                Location = new Point(40, 30),
                Size = new Size(440, 38)
            });

            pnlDroit.Controls.Add(new Label
            {
                Text = "Renseignez vos informations personnelles",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(40, 70),
                Size = new Size(440, 20)
            });

            pnlDroit.Controls.Add(new Panel
            {
                Size = new Size(440, 1),
                Location = new Point(40, 98),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            // Nom & Prénom
            AjouterLabel(pnlDroit, "Nom *", 40, 112);
            txtNom = AjouterTextBox(pnlDroit, 40, 132, 200);

            AjouterLabel(pnlDroit, "Prénom *", 255, 112);
            txtPrenom = AjouterTextBox(pnlDroit, 255, 132, 225);

            // Téléphone & Email
            AjouterLabel(pnlDroit, "Téléphone *", 40, 172);
            txtTelephone = AjouterTextBox(pnlDroit, 40, 192, 200);
            txtTelephone.Text = "+241 ";

            AjouterLabel(pnlDroit, "Email", 255, 172);
            txtEmail = AjouterTextBox(pnlDroit, 255, 192, 225);

            // Rôle
            AjouterLabel(pnlDroit, "Rôle *", 40, 232);
            cboRole = new ComboBox
            {
                Location = new Point(40, 252),
                Size = new Size(440, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboRole.Items.AddRange(new[] { "Membre", "Organisateur" });
            cboRole.SelectedIndex = 0;
            pnlDroit.Controls.Add(cboRole);

            pnlDroit.Controls.Add(new Panel
            {
                Size = new Size(440, 1),
                Location = new Point(40, 292),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            pnlDroit.Controls.Add(new Label
            {
                Text = "Informations de connexion",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(40, 302),
                Size = new Size(440, 20)
            });

            // Login
            AjouterLabel(pnlDroit, "Identifiant *", 40, 330);
            txtLogin = AjouterTextBox(pnlDroit, 40, 350, 440);

            // Mot de passe
            AjouterLabel(pnlDroit, "Mot de passe * (min. 6 caractères)", 40, 388);
            txtMotDePasse = AjouterTextBox(pnlDroit, 40, 408, 440);
            txtMotDePasse.PasswordChar = '●';

            // Confirmer
            AjouterLabel(pnlDroit, "Confirmer le mot de passe *", 40, 446);
            txtConfirmer = AjouterTextBox(pnlDroit, 40, 466, 440);
            txtConfirmer.PasswordChar = '●';

            // Erreur
            lblErreur = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(40, 506),
                Size = new Size(440, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlDroit.Controls.Add(lblErreur);

            // Boutons
            var btnAnnuler = new Button
            {
                Text = "← Retour",
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(26, 58, 107),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(40, 532),
                Size = new Size(130, 42),
                Cursor = Cursors.Hand
            };
            btnAnnuler.FlatAppearance.BorderColor = Color.FromArgb(26, 58, 107);
            btnAnnuler.FlatAppearance.BorderSize = 1;
            btnAnnuler.Click += (s, e) => this.Close();
            pnlDroit.Controls.Add(btnAnnuler);

            var btnInscrire = new Button
            {
                Text = "Créer mon compte →",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(26, 58, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(185, 532),
                Size = new Size(295, 42),
                Cursor = Cursors.Hand
            };
            btnInscrire.FlatAppearance.BorderSize = 0;
            btnInscrire.Click += Inscrire;
            pnlDroit.Controls.Add(btnInscrire);
        }

        private void Inscrire(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                lblErreur.Text = "❌ Veuillez remplir tous les champs obligatoires.";
                return;
            }

            if (txtMotDePasse.Text != txtConfirmer.Text)
            {
                lblErreur.Text = "❌ Les mots de passe ne correspondent pas.";
                return;
            }

            if (txtMotDePasse.Text.Length < 6)
            {
                lblErreur.Text = "❌ Le mot de passe doit contenir au moins 6 caractères.";
                return;
            }

            if (_context.Utilisateurs.Any(u => u.Login == txtLogin.Text.Trim()))
            {
                lblErreur.Text = "❌ Cet identifiant est déjà utilisé.";
                return;
            }

            try
            {
                var utilisateur = new Utilisateur
                {
                    Login = txtLogin.Text.Trim(),
                    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(txtMotDePasse.Text),
                    Role = cboRole.SelectedItem?.ToString() ?? "Membre",
                    Actif = true,
                    NomComplet = $"{txtNom.Text.Trim()} {txtPrenom.Text.Trim()}",
                    Telephone = txtTelephone.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };
                _context.Utilisateurs.Add(utilisateur);
                _context.SaveChanges();

                MessageBox.Show(
                    $"✅ Compte créé avec succès !\n\n" +
                    $"Bienvenue {txtPrenom.Text} {txtNom.Text} !\n" +
                    $"Identifiant : {txtLogin.Text}\n\n" +
                    $"Vous pouvez maintenant vous connecter.\n" +
                    $"Pour rejoindre une tontine, demandez une invitation à l'organisateur.",
                    "Inscription réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblErreur.Text = $"❌ Erreur : {ex.Message}";
            }
        }

        private void AjouterLabel(Panel panel, string texte, int x, int y)
        {
            panel.Controls.Add(new Label
            {
                Text = texte,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(x, y),
                Size = new Size(200, 18)
            });
        }

        private TextBox AjouterTextBox(Panel panel, int x, int y, int width)
        {
            var txt = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(x, y),
                Size = new Size(width, 28),
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(txt);
            return txt;
        }
    }
}