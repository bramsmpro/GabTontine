using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;
using System.Diagnostics;

namespace GabTontine.UI
{
    public partial class FormInvitation : Form
    {
        private readonly GabTontineContext _context;
        private readonly InvitationService _invitationService;
        private readonly int _tontineId;
        private readonly int _organisateurId;
        private readonly string _nomTontine;

        private TextBox txtRecherche = new();
        private ListView listUtilisateurs = new();
        private ListView listInvitations = new();
        private Label lblErreur = new();

        public FormInvitation(GabTontineContext context, int tontineId,
            int organisateurId, string nomTontine = "")
        {
            InitializeComponent();
            _context = context;
            _tontineId = tontineId;
            _organisateurId = organisateurId;
            _nomTontine = nomTontine;
            _invitationService = new InvitationService(context);
            ConfigurerUI();
            ChargerUtilisateurs("");
            ChargerInvitations();
        }

        private void ConfigurerUI()
        {
            this.Text = "GabTontine – Inviter un membre";
            this.Size = new Size(950, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 246, 250);

            // ── Header ──
            var header = new Panel
            {
                Size = new Size(950, 65),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 58, 107)
            };
            this.Controls.Add(header);

            header.Controls.Add(new Label
            {
                Text = "✉️ Inviter un utilisateur",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 12),
                Size = new Size(500, 30)
            });

            header.Controls.Add(new Label
            {
                Text = $"Tontine : {_nomTontine}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(180, 210, 240),
                Location = new Point(20, 44),
                Size = new Size(400, 16)
            });

            // Bouton fermer
            var btnFermer = new Button
            {
                Text = "✕ Fermer",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(180, 30, 30),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(820, 17),
                Size = new Size(110, 32),
                Cursor = Cursors.Hand
            };
            btnFermer.FlatAppearance.BorderSize = 0;
            btnFermer.Click += (s, e) => this.Close();
            header.Controls.Add(btnFermer);

            // ── Recherche utilisateurs ──
            var pnlRecherche = new Panel
            {
                Size = new Size(910, 280),
                Location = new Point(20, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlRecherche);

            pnlRecherche.Controls.Add(new Label
            {
                Text = "👤 Rechercher un utilisateur à inviter",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 107),
                Location = new Point(15, 12),
                Size = new Size(500, 22)
            });

            pnlRecherche.Controls.Add(new Label
            {
                Text = "Seuls les utilisateurs ayant un compte GabTontine peuvent être invités",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(15, 36),
                Size = new Size(600, 16)
            });

            // Barre de recherche
            txtRecherche = new TextBox
            {
                Location = new Point(15, 60),
                Size = new Size(700, 28),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Rechercher par nom ou login..."
            };
            txtRecherche.TextChanged += (s, e) => ChargerUtilisateurs(txtRecherche.Text);
            pnlRecherche.Controls.Add(txtRecherche);

            var btnRechercher = new Button
            {
                Text = "🔍 Rechercher",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(725, 60),
                Size = new Size(165, 28),
                Cursor = Cursors.Hand
            };
            btnRechercher.FlatAppearance.BorderSize = 0;
            btnRechercher.Click += (s, e) => ChargerUtilisateurs(txtRecherche.Text);
            pnlRecherche.Controls.Add(btnRechercher);

            // Liste utilisateurs
            listUtilisateurs = new ListView
            {
                Location = new Point(15, 100),
                Size = new Size(875, 155),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false
            };
            listUtilisateurs.Columns.Add("Login", 130);
            listUtilisateurs.Columns.Add("Nom complet", 180);
            listUtilisateurs.Columns.Add("Téléphone", 130);
            listUtilisateurs.Columns.Add("Email", 180);
            listUtilisateurs.Columns.Add("Rôle", 100);
            listUtilisateurs.Columns.Add("Statut", 120);
            pnlRecherche.Controls.Add(listUtilisateurs);

            // Bouton inviter
            lblErreur = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(15, 260),
                Size = new Size(600, 18)
            };
            pnlRecherche.Controls.Add(lblErreur);

            var btnInviter = new Button
            {
                Text = "✉️ Inviter l'utilisateur sélectionné",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(625, 253),
                Size = new Size(265, 32),
                Cursor = Cursors.Hand
            };
            btnInviter.FlatAppearance.BorderSize = 0;
            btnInviter.Click += EnvoyerInvitation;
            pnlRecherche.Controls.Add(btnInviter);

            // ── Liste invitations ──
            var pnlInvitations = new Panel
            {
                Location = new Point(20, 375),
                Size = new Size(910, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlInvitations);

            pnlInvitations.Controls.Add(new Label
            {
                Text = "📋 Invitations envoyées",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 107),
                Location = new Point(15, 12),
                Size = new Size(400, 22)
            });

            listInvitations = new ListView
            {
                Location = new Point(15, 42),
                Size = new Size(875, 175),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false
            };
            listInvitations.Columns.Add("Utilisateur invité", 180);
            listInvitations.Columns.Add("Code", 90);
            listInvitations.Columns.Add("Date envoi", 100);
            listInvitations.Columns.Add("Expire le", 100);
            listInvitations.Columns.Add("Statut", 90);
            listInvitations.Columns.Add("Actions", 220);
            pnlInvitations.Controls.Add(listInvitations);

            // Boutons actions
            var btnCopier = new Button
            {
                Text = "📋 Copier le code",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 228),
                Size = new Size(150, 32),
                Cursor = Cursors.Hand
            };
            btnCopier.FlatAppearance.BorderSize = 0;
            btnCopier.Click += (s, e) =>
            {
                if (listInvitations.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Sélectionnez une invitation.",
                        "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var inv = listInvitations.SelectedItems[0].Tag as Invitation;
                if (inv != null)
                {
                    Clipboard.SetText(inv.Code);
                    MessageBox.Show($"✅ Code copié : {inv.Code}",
                        "Copié !", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            pnlInvitations.Controls.Add(btnCopier);

            var btnWhatsApp = new Button
            {
                Text = "💬 WhatsApp",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(37, 211, 102),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(175, 228),
                Size = new Size(120, 32),
                Cursor = Cursors.Hand
            };
            btnWhatsApp.FlatAppearance.BorderSize = 0;
            btnWhatsApp.Click += (s, e) => PartagerWhatsApp();
            pnlInvitations.Controls.Add(btnWhatsApp);

            var btnEmail = new Button
            {
                Text = "📧 Email",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(305, 228),
                Size = new Size(100, 32),
                Cursor = Cursors.Hand
            };
            btnEmail.FlatAppearance.BorderSize = 0;
            btnEmail.Click += (s, e) => PartagerEmail();
            pnlInvitations.Controls.Add(btnEmail);

            var btnAnnuler = new Button
            {
                Text = "🚫 Annuler",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(415, 228),
                Size = new Size(100, 32),
                Cursor = Cursors.Hand
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;
            btnAnnuler.Click += AnnulerInvitation;
            pnlInvitations.Controls.Add(btnAnnuler);
        }

        private void ChargerUtilisateurs(string recherche)
        {
            listUtilisateurs.Items.Clear();

            // Récupérer les membres déjà dans la tontine
            var membresExistants = _context.Membres
                .Where(m => m.TontineId == _tontineId)
                .Select(m => m.Id)
                .ToList();

            // Récupérer les utilisateurs déjà invités
            var dejàInvités = _context.Invitations
                .Where(i => i.TontineId == _tontineId && i.Statut == "En attente")
                .Select(i => i.EmailInvite)
                .ToList();

            var utilisateurs = _context.Utilisateurs
                .Where(u => u.Actif && u.Id != _organisateurId)
                .ToList();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                utilisateurs = utilisateurs.Where(u =>
                    u.Login.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                    u.NomComplet.Contains(recherche, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            foreach (var u in utilisateurs)
            {
                var estMembre = u.MembreId.HasValue && membresExistants.Contains(u.MembreId.Value);
                var estInvite = dejàInvités.Contains(u.Email);

                var item = new ListViewItem(u.Login);
                item.SubItems.Add(u.NomComplet);
                item.SubItems.Add(u.Telephone);
                item.SubItems.Add(u.Email);
                item.SubItems.Add(u.Role);
                item.SubItems.Add(estMembre ? "✅ Déjà membre" : estInvite ? "📨 Invité" : "Disponible");
                item.Tag = u;

                if (estMembre)
                    item.ForeColor = Color.FromArgb(122, 136, 153);
                else if (estInvite)
                    item.ForeColor = Color.FromArgb(243, 156, 18);
                else
                    item.ForeColor = Color.FromArgb(28, 42, 58);
                listUtilisateurs.Items.Add(item);
            }
        }

        private void EnvoyerInvitation(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            if (listUtilisateurs.SelectedItems.Count == 0)
            {
                lblErreur.Text = "❌ Sélectionnez un utilisateur à inviter.";
                return;
            }

            var utilisateur = listUtilisateurs.SelectedItems[0].Tag as Utilisateur;
            if (utilisateur == null) return;

            var statut = listUtilisateurs.SelectedItems[0].SubItems[5].Text;
            if (statut == "✅ Déjà membre")
            {
                lblErreur.Text = "❌ Cet utilisateur est déjà membre de cette tontine.";
                return;
            }
            if (statut == "📨 Invité")
            {
                lblErreur.Text = "❌ Cet utilisateur a déjà une invitation en attente.";
                return;
            }

            try
            {
                var nomParts = utilisateur.NomComplet.Split(' ');
                var nom = nomParts.Length > 0 ? nomParts[0] : utilisateur.Login;
                var prenom = nomParts.Length > 1 ? string.Join(" ", nomParts.Skip(1)) : "";

                var invitation = _invitationService.CreerInvitation(
                    _tontineId, nom, prenom,
                    utilisateur.Telephone,
                    utilisateur.Email,
                    _organisateurId
                );

                var result = MessageBox.Show(
                    $"✅ Invitation créée pour {utilisateur.NomComplet} !\n\n" +
                    $"Code : {invitation.Code}\n" +
                    $"Expire le : {invitation.DateExpiration:dd/MM/yyyy}\n\n" +
                    $"Voulez-vous copier le code ?",
                    "Invitation créée",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (result == DialogResult.Yes)
                    Clipboard.SetText(invitation.Code);

                ChargerUtilisateurs(txtRecherche.Text);
                ChargerInvitations();
            }
            catch (Exception ex)
            {
                lblErreur.Text = $"❌ Erreur : {ex.Message}";
            }
        }

        private void ChargerInvitations()
        {
            listInvitations.Items.Clear();
            var invitations = _invitationService
                .GetInvitationsTontine(_tontineId)
                .OrderByDescending(i => i.DateEnvoi);

            foreach (var inv in invitations)
            {
                var nomComplet = $"{inv.NomInvite} {inv.PrenomInvite}".Trim();
                var item = new ListViewItem(nomComplet);
                item.SubItems.Add(inv.Code);
                item.SubItems.Add(inv.DateEnvoi.ToShortDateString());
                item.SubItems.Add(inv.DateExpiration.ToShortDateString());
                item.SubItems.Add(inv.Statut);
                item.SubItems.Add("📋 Copier | 💬 WhatsApp | 📧 Email");
                item.Tag = inv;

                item.ForeColor = inv.Statut switch
                {
                    "Acceptée" => Color.FromArgb(39, 174, 96),
                    "Expirée" or "Annulée" => Color.FromArgb(189, 195, 199),
                    _ => Color.FromArgb(243, 156, 18)
                };

                listInvitations.Items.Add(item);
            }
        }

        private void PartagerWhatsApp()
        {
            if (listInvitations.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez une invitation.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var inv = listInvitations.SelectedItems[0].Tag as Invitation;
            if (inv == null) return;

            var message = Uri.EscapeDataString(
                $"Bonjour {inv.NomInvite} {inv.PrenomInvite},\n\n" +
                $"Vous êtes invité(e) à rejoindre la tontine \"{_nomTontine}\" sur GabTontine.\n\n" +
                $"Votre code d'invitation : *{inv.Code}*\n" +
                $"Expire le : {inv.DateExpiration:dd/MM/yyyy}\n\n" +
                $"Connectez-vous à GabTontine et utilisez ce code pour rejoindre la tontine !");
            Process.Start(new ProcessStartInfo
            {
                FileName = $"https://wa.me/?text={message}",
                UseShellExecute = true
            });
        }

        private void PartagerEmail()
        {
            if (listInvitations.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez une invitation.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var inv = listInvitations.SelectedItems[0].Tag as Invitation;
            if (inv == null) return;

            var sujet = Uri.EscapeDataString($"Invitation GabTontine – {_nomTontine}");
            var corps = Uri.EscapeDataString(
                $"Bonjour {inv.NomInvite} {inv.PrenomInvite},\n\n" +
                $"Vous êtes invité(e) à rejoindre la tontine \"{_nomTontine}\".\n\n" +
                $"Code d'invitation : {inv.Code}\n" +
                $"Expire le : {inv.DateExpiration:dd/MM/yyyy}\n\n" +
                $"Connectez-vous à GabTontine et utilisez ce code.");
            Process.Start(new ProcessStartInfo
            {
                FileName = $"mailto:{inv.EmailInvite}?subject={sujet}&body={corps}",
                UseShellExecute = true
            });
        }

        private void AnnulerInvitation(object? sender, EventArgs e)
        {
            if (listInvitations.SelectedItems.Count == 0)
            {
                MessageBox.Show("Sélectionnez une invitation.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var inv = listInvitations.SelectedItems[0].Tag as Invitation;
            if (inv?.Statut != "En attente")
            {
                MessageBox.Show("Seules les invitations en attente peuvent être annulées.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Annuler cette invitation ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _invitationService.AnnulerInvitation(inv.Id);
                ChargerUtilisateurs(txtRecherche.Text);
                ChargerInvitations();
            }
        }
    }
}