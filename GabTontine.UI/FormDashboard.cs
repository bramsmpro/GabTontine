using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormDashboard : Form
    {
        private readonly GabTontineContext _context;
        private readonly AuthService _authService;
        private readonly TontineService _tontineService;
        private readonly CotisationService _cotisationService;
        private readonly MembreService _membreService;
        private Panel _panelContenu = new Panel();
        private Button? _btnActif = null;

        public FormDashboard(GabTontineContext context, AuthService authService)
        {
            InitializeComponent();
            _context = context;
            _authService = authService;
            _tontineService = new TontineService(context);
            _cotisationService = new CotisationService(context);
            _membreService = new MembreService(context);
            ConfigurerUI();
            ChargerTableauDeBord();
        }

        private void ConfigurerUI()
        {
            this.Text = "GabTontine";
            this.Size = new Size(1366, 768);
            this.MinimumSize = new Size(1366, 768);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 246, 250);

            // ── Sidebar ──
            var sidebar = new Panel
            {
                Size = new Size(230, 800),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 58, 107)
            };
            this.Controls.Add(sidebar);

            // Logo
            var pnlLogo = new Panel
            {
                Size = new Size(230, 75),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(20, 48, 90)
            };
            sidebar.Controls.Add(pnlLogo);

            var lblLogo = new Label
            {
                Text = "🇬🇦 GabTontine",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                Size = new Size(200, 28)
            };
            pnlLogo.Controls.Add(lblLogo);

            var lblSub = new Label
            {
                Text = "Gestion des Tontines",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(180, 200, 230),
                Location = new Point(15, 45),
                Size = new Size(200, 18)
            };
            pnlLogo.Controls.Add(lblSub);

            // Menu
            var menus = new (string Icone, string Texte, Action Action)[]
            {
                ("📊", "Tableau de bord", ChargerTableauDeBord),
                ("💰", "Mes Tontines",    ChargerTontines),
                ("📋", "Cotisations",     ChargerCotisations),
                ("📈", "Rapports",        ChargerRapports),
                ("⚙️", "Paramètres",     ChargerParametres),
            };

            for (int i = 0; i < menus.Length; i++)
            {
                var m = menus[i];
                var btn = new Button
                {
                    Text = $"  {m.Icone}  {m.Texte}",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.FromArgb(200, 216, 240),
                    BackColor = Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Location = new Point(0, 85 + i * 48),
                    Size = new Size(230, 44),
                    Cursor = Cursors.Hand,
                    Name = $"btnMenu{i}"
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 95, 163);
                var action = m.Action;
                btn.Click += (s, e) =>
                {
                    SetMenuActif(btn);
                    _panelContenu.Controls.Clear();
                    action();
                };
                sidebar.Controls.Add(btn);

                // Activer le premier bouton par défaut
                if (i == 0) SetMenuActif(btn);
            }

            // User card
            var pnlUser = new Panel
            {
                Size = new Size(230, 120),
                Location = new Point(0, 680),
                BackColor = Color.FromArgb(20, 48, 90)
            };
            sidebar.Controls.Add(pnlUser);

            var lblUser = new Label
            {
                Text = $"👤  {_authService.UtilisateurConnecte?.Login ?? "Admin"}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 10),
                Size = new Size(200, 22)
            };
            pnlUser.Controls.Add(lblUser);

            var lblRole = new Label
            {
                Text = _authService.UtilisateurConnecte?.Role ?? "Organisateur",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(180, 200, 230),
                Location = new Point(15, 32),
                Size = new Size(200, 18)
            };
            pnlUser.Controls.Add(lblRole);

            var btnDeco = new Button
            {
                Text = "🚪 Déconnexion",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                BackColor = Color.FromArgb(180, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 55),
                Size = new Size(195, 26),
                Cursor = Cursors.Hand
            };
            btnDeco.FlatAppearance.BorderSize = 0;
            btnDeco.Click += (s, e) =>
            {
                if (MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _authService.Deconnecter();
                    new FormLogin().Show();
                    this.Close();
                }
            };
            pnlUser.Controls.Add(btnDeco);

            // ── Topbar ──
            var topbar = new Panel
            {
                Size = new Size(1050, 58),
                Location = new Point(230, 0),
                BackColor = Color.White
            };
            this.Controls.Add(topbar);

            // Séparateur bas topbar
            var sepTop = new Panel
            {
                Size = new Size(1050, 1),
                Location = new Point(0, 57),
                BackColor = Color.FromArgb(217, 226, 240)
            };
            topbar.Controls.Add(sepTop);

            var lblTopTitle = new Label
            {
                Name = "lblTopTitle",
                Text = "Tableau de bord",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(24, 15),
                Size = new Size(700, 30)
            };
            topbar.Controls.Add(lblTopTitle);

            // ── Panel contenu ──
            _panelContenu = new Panel
            {
                Location = new Point(230, 58),
                Size = new Size(1050, 742),
                BackColor = Color.FromArgb(244, 246, 250),
                AutoScroll = true
            };
            this.Controls.Add(_panelContenu);
            _panelContenu.BringToFront();
        }

        private void SetMenuActif(Button btn)
        {
            if (_btnActif != null)
            {
                _btnActif.BackColor = Color.Transparent;
                _btnActif.ForeColor = Color.FromArgb(200, 216, 240);
            }
            btn.BackColor = Color.FromArgb(46, 95, 163);
            btn.ForeColor = Color.White;
            _btnActif = btn;

            // Mettre à jour le titre
            var topbar = this.Controls.OfType<Panel>()
                .FirstOrDefault(p => p.Location.X == 230 && p.Location.Y == 0);
            var lblTitle = topbar?.Controls["lblTopTitle"] as Label;
            if (lblTitle != null)
                lblTitle.Text = btn.Text.Trim().Substring(btn.Text.Trim().IndexOf(' ') + 1).Trim();
        }

        // ══════ DASHBOARD ══════
        private void ChargerTableauDeBord()
        {
            var tontines = _tontineService.GetToutesLesTontines();
            var retards = _cotisationService.GetCotisationsEnRetard();
            var membres = _membreService.GetTousLesMembres();

            // Stats
            AjouterStatCard("💰", "Tontines actives",
                tontines.Count.ToString(),
                Color.FromArgb(46, 95, 163), 20, 20);
            AjouterStatCard("👥", "Total membres",
                membres.Count.ToString(),
                Color.FromArgb(39, 174, 96), 255, 20);
            AjouterStatCard("⚠️", "Impayés en retard",
                retards.Count.ToString(),
                Color.FromArgb(231, 76, 60), 490, 20);
            AjouterStatCard("📋", "Total tontines",
                tontines.Count.ToString(),
                Color.FromArgb(243, 156, 18), 725, 20);

            // ── Invitations en attente ──
            var utilisateur = _authService.UtilisateurConnecte;
            if (utilisateur != null)
            {
                var invitations = _context.Invitations
                    .Where(i => i.EmailInvite == utilisateur.Email
                        && i.Statut == "En attente")
                    .ToList();

                if (invitations.Count > 0)
                {
                    var pnlInvit = new Panel
                    {
                        Size = new Size(1000, 80),
                        Location = new Point(20, 130),
                        BackColor = Color.FromArgb(255, 248, 230),
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    _panelContenu.Controls.Add(pnlInvit);

                    pnlInvit.Controls.Add(new Label
                    {
                        Text = $"📨 Vous avez {invitations.Count} invitation(s) en attente !",
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        ForeColor = Color.FromArgb(180, 100, 0),
                        Location = new Point(15, 10),
                        Size = new Size(600, 22)
                    });

                    pnlInvit.Controls.Add(new Label
                    {
                        Text = "Allez dans Paramètres pour voir et accepter vos invitations.",
                        Font = new Font("Segoe UI", 9),
                        ForeColor = Color.FromArgb(180, 100, 0),
                        Location = new Point(15, 35),
                        Size = new Size(600, 18)
                    });

                    var btnVoirInvit = new Button
                    {
                        Text = "Voir mes invitations →",
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        BackColor = Color.FromArgb(243, 156, 18),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Location = new Point(780, 22),
                        Size = new Size(190, 36),
                        Cursor = Cursors.Hand
                    };
                    btnVoirInvit.FlatAppearance.BorderSize = 0;
                    btnVoirInvit.Click += (s, e) =>
                    {
                        _panelContenu.Controls.Clear();
                        ChargerParametres();
                    };
                    pnlInvit.Controls.Add(btnVoirInvit);
                }
            }

            // ── Tontines ──
            int yTontines = utilisateur != null &&
                _context.Invitations.Any(i => i.EmailInvite == utilisateur.Email
                    && i.Statut == "En attente") ? 230 : 130;

            AjouterSectionTitre("Mes Tontines", 20, yTontines);

            var listTontines = CreerListView(new Point(20, yTontines + 30), new Size(1000, 180));
            listTontines.Columns.Add("Nom de la tontine", 250);
            listTontines.Columns.Add("Montant/membre (XAF)", 160);
            listTontines.Columns.Add("Membres", 80);
            listTontines.Columns.Add("Statut", 100);
            listTontines.Columns.Add("Fréquence", 100);
            listTontines.Columns.Add("Date début", 110);

            foreach (var t in tontines)
            {
                var item = new ListViewItem(t.Nom);
                item.SubItems.Add(t.Montant.ToString("N0"));
                item.SubItems.Add(t.Membres.Count.ToString());
                item.SubItems.Add(t.Statut);
                item.SubItems.Add(t.Frequence);
                item.SubItems.Add(t.DateDebut.ToShortDateString());
                item.Tag = t;

                if (t.Statut == "En cours")
                    item.ForeColor = Color.FromArgb(39, 174, 96);

                listTontines.Items.Add(item);
            }

            listTontines.DoubleClick += (s, e) =>
            {
                if (listTontines.SelectedItems.Count > 0)
                {
                    var t = listTontines.SelectedItems[0].Tag as Tontine;
                    OuvrirDetailTontine(t!);
                }
            };
            _panelContenu.Controls.Add(listTontines);

            // ── Retards ──
            int yRetards = yTontines + 230;
            AjouterSectionTitre("⚠️ Cotisations en retard", 20, yRetards);

            var listRetards = CreerListView(new Point(20, yRetards + 30), new Size(1000, 200));
            listRetards.Columns.Add("Membre", 200);
            listRetards.Columns.Add("Tontine", 200);
            listRetards.Columns.Add("Montant dû (XAF)", 140);
            listRetards.Columns.Add("Date prévue", 120);
            listRetards.Columns.Add("Pénalité (XAF)", 120);

            foreach (var c in retards)
            {
                var item = new ListViewItem($"{c.Membre?.Nom} {c.Membre?.Prenom}");
                item.SubItems.Add(c.Tontine?.Nom ?? "");
                item.SubItems.Add(c.Montant.ToString("N0"));
                item.SubItems.Add(c.DatePrevue.ToShortDateString());
                item.SubItems.Add(c.Penalite.ToString("N0"));
                item.ForeColor = Color.FromArgb(180, 30, 30);
                listRetards.Items.Add(item);
            }
            _panelContenu.Controls.Add(listRetards);
        }

        // ══════ TONTINES ══════
        private void ChargerTontines()
        {
            var tontines = _tontineService.GetToutesLesTontines();

            // Bouton nouvelle tontine
            var btnNouvelle = CreerBouton("+ Nouvelle tontine",
                Color.FromArgb(46, 95, 163), new Point(20, 20), new Size(165, 34));
            btnNouvelle.Click += (s, e) =>
            {
                var form = new FormTontine(_context);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _panelContenu.Controls.Clear();
                    ChargerTontines();
                }
            };
            _panelContenu.Controls.Add(btnNouvelle);

            // Info
            var lblInfo = new Label
            {
                Text = "💡 Double-cliquez sur une tontine pour voir ses détails",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(200, 27),
                Size = new Size(500, 18)
            };
            _panelContenu.Controls.Add(lblInfo);

            // Liste tontines
            var listView = CreerListView(new Point(20, 65), new Size(1000, 550));
            listView.Columns.Add("Nom de la tontine", 240);
            listView.Columns.Add("Montant/mois (XAF)", 150);
            listView.Columns.Add("Fréquence", 100);
            listView.Columns.Add("Membres", 80);
            listView.Columns.Add("Statut", 110);
            listView.Columns.Add("Date début", 100);
            listView.Columns.Add("Date fin", 100);

            foreach (var t in tontines)
            {
                var item = new ListViewItem(t.Nom);
                item.SubItems.Add(t.Montant.ToString("N0"));
                item.SubItems.Add(t.Frequence);
                item.SubItems.Add(t.Membres.Count.ToString());
                item.SubItems.Add(t.Statut);
                item.SubItems.Add(t.DateDebut.ToShortDateString());
                item.SubItems.Add(t.DateFin.ToShortDateString());
                item.Tag = t;

                if (t.Statut == "En cours")
                    item.ForeColor = Color.FromArgb(39, 174, 96);
                else if (t.Statut == "Terminée")
                    item.ForeColor = Color.FromArgb(122, 136, 153);

                listView.Items.Add(item);
            }

            listView.DoubleClick += (s, e) =>
            {
                if (listView.SelectedItems.Count > 0)
                {
                    var t = listView.SelectedItems[0].Tag as Tontine;
                    OuvrirDetailTontine(t!);
                }
            };
            _panelContenu.Controls.Add(listView);
        }

        // ══════ DETAIL TONTINE ══════
        private void OuvrirDetailTontine(Tontine tontine)
        {
            var form = new FormDetailTontine(_context, tontine, _authService);
            form.ShowDialog();
            _panelContenu.Controls.Clear();
            ChargerTontines();
        }

        // ══════ COTISATIONS ══════
        private void ChargerCotisations()
        {
            var retards = _cotisationService.GetCotisationsEnRetard();

            AjouterSectionTitre($"⚠️ {retards.Count} cotisation(s) en retard", 20, 20);

            var listView = CreerListView(new Point(20, 55), new Size(1000, 500));
            listView.Columns.Add("Membre", 180);
            listView.Columns.Add("Tontine", 180);
            listView.Columns.Add("Montant dû (XAF)", 140);
            listView.Columns.Add("Date prévue", 120);
            listView.Columns.Add("Statut", 100);
            listView.Columns.Add("Pénalité (XAF)", 120);

            foreach (var c in retards)
            {
                var item = new ListViewItem($"{c.Membre?.Nom} {c.Membre?.Prenom}");
                item.SubItems.Add(c.Tontine?.Nom ?? "");
                item.SubItems.Add(c.Montant.ToString("N0"));
                item.SubItems.Add(c.DatePrevue.ToShortDateString());
                item.SubItems.Add(c.Statut);
                item.SubItems.Add(c.Penalite.ToString("N0"));
                item.ForeColor = Color.FromArgb(180, 30, 30);
                listView.Items.Add(item);
            }
            _panelContenu.Controls.Add(listView);
        }

        // ══════ RAPPORTS ══════
        private void ChargerRapports()
        {
            var lbl = new Label
            {
                Text = "📈 Rapports – Bientôt disponible",
                Font = new Font("Segoe UI", 16),
                ForeColor = Color.FromArgb(122, 136, 153),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(1000, 400),
                Location = new Point(20, 100)
            };
            _panelContenu.Controls.Add(lbl);
        }

        // ══════ PARAMETRES ══════
        private void ChargerParametres()
        {
            AjouterSectionTitre("⚙️ Paramètres", 20, 20);

            // ── Gestion utilisateurs (organisateur seulement) ──
            if (_authService.EstOrganisateur())
            {
                var btnAjouterUser = CreerBouton("+ Nouvel utilisateur",
                    Color.FromArgb(46, 95, 163), new Point(20, 60), new Size(180, 34));
                btnAjouterUser.Click += (s, e) =>
                {
                    var form = new FormInscription(_context, _authService);
                    form.ShowDialog();
                    _panelContenu.Controls.Clear();
                    ChargerParametres();
                };
                _panelContenu.Controls.Add(btnAjouterUser);

                AjouterSectionTitre("Utilisateurs du système", 20, 110);

                var users = _context.Utilisateurs.ToList();
                var listUsers = CreerListView(new Point(20, 140), new Size(700, 200));
                listUsers.Columns.Add("Login", 150);
                listUsers.Columns.Add("Nom complet", 180);
                listUsers.Columns.Add("Rôle", 100);
                listUsers.Columns.Add("Statut", 100);
                listUsers.Columns.Add("Dernière connexion", 160);

                foreach (var u in users)
                {
                    var item = new ListViewItem(u.Login);
                    item.SubItems.Add(u.NomComplet);
                    item.SubItems.Add(u.Role);
                    item.SubItems.Add(u.Actif ? "Actif" : "Inactif");
                    item.SubItems.Add(u.DerniereConnexion?.ToShortDateString() ?? "Jamais");
                    listUsers.Items.Add(item);
                }
                _panelContenu.Controls.Add(listUsers);
            }

            // ── Invitations reçues ──
            var utilisateur = _authService.UtilisateurConnecte;
            if (utilisateur != null)
            {
                int yInvit = _authService.EstOrganisateur() ? 360 : 60;

                var invitations = _context.Invitations
                    .Where(i => i.EmailInvite == utilisateur.Email
                        && i.Statut == "En attente")
                    .ToList();

                AjouterSectionTitre(
                    $"📨 Mes invitations ({invitations.Count} en attente)",
                    20, yInvit);

                if (invitations.Count == 0)
                {
                    _panelContenu.Controls.Add(new Label
                    {
                        Text = "Aucune invitation en attente.",
                        Font = new Font("Segoe UI", 10),
                        ForeColor = Color.FromArgb(122, 136, 153),
                        Location = new Point(20, yInvit + 35),
                        Size = new Size(500, 22)
                    });
                }
                else
                {
                    var listInvit = CreerListView(
                        new Point(20, yInvit + 35),
                        new Size(1000, 200));
                    listInvit.Columns.Add("Tontine", 200);
                    listInvit.Columns.Add("Code", 100);
                    listInvit.Columns.Add("Envoyée le", 110);
                    listInvit.Columns.Add("Expire le", 110);
                    listInvit.Columns.Add("Statut", 100);
                    _panelContenu.Controls.Add(listInvit);

                    foreach (var inv in invitations)
                    {
                        var tontine = _context.Tontines.Find(inv.TontineId);
                        var item = new ListViewItem(tontine?.Nom ?? inv.TontineId.ToString());
                        item.SubItems.Add(inv.Code);
                        item.SubItems.Add(inv.DateEnvoi.ToShortDateString());
                        item.SubItems.Add(inv.DateExpiration.ToShortDateString());
                        item.SubItems.Add(inv.Statut);
                        item.Tag = inv;
                        item.ForeColor = Color.FromArgb(243, 156, 18);
                        listInvit.Items.Add(item);
                    }

                    // Boutons accepter/refuser
                    var btnAccepter = CreerBouton("✅ Accepter l'invitation",
                        Color.FromArgb(39, 174, 96),
                        new Point(20, yInvit + 245),
                        new Size(200, 34));
                    btnAccepter.Click += (s, e) =>
                    {
                        if (listInvit.SelectedItems.Count == 0)
                        {
                            MessageBox.Show("Sélectionnez une invitation.",
                                "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var inv = listInvit.SelectedItems[0].Tag as Invitation;
                        if (inv == null) return;

                        try
                        {
                            // Créer le membre dans la tontine
                            var nomParts = utilisateur.NomComplet.Split(' ');
                            var membre = new Membre
                            {
                                Nom = nomParts.Length > 0 ? nomParts[0] : utilisateur.Login,
                                Prenom = nomParts.Length > 1
                                    ? string.Join(" ", nomParts.Skip(1)) : "",
                                Telephone = utilisateur.Telephone,
                                Email = utilisateur.Email,
                                TontineId = inv.TontineId,
                                Statut = "Actif",
                                DateAdhesion = DateTime.Now
                            };
                            _context.Membres.Add(membre);

                            // Lier le membre à l'utilisateur
                            utilisateur.MembreId = membre.Id;
                            _context.SaveChanges();

                            // Accepter l'invitation
                            var invitationService = new InvitationService(_context);
                            invitationService.AccepterInvitation(inv.Code);

                            MessageBox.Show(
                                $"✅ Vous avez rejoint la tontine !\n\n" +
                                $"Tontine : {_context.Tontines.Find(inv.TontineId)?.Nom}\n" +
                                $"Bienvenue {utilisateur.NomComplet} !",
                                "Invitation acceptée",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            _panelContenu.Controls.Clear();
                            ChargerParametres();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"❌ Erreur : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    };
                    _panelContenu.Controls.Add(btnAccepter);

                    var btnRefuser = CreerBouton("❌ Refuser",
                        Color.FromArgb(231, 76, 60),
                        new Point(230, yInvit + 245),
                        new Size(130, 34));
                    btnRefuser.Click += (s, e) =>
                    {
                        if (listInvit.SelectedItems.Count == 0)
                        {
                            MessageBox.Show("Sélectionnez une invitation.",
                                "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        var inv = listInvit.SelectedItems[0].Tag as Invitation;
                        if (inv == null) return;

                        if (MessageBox.Show("Refuser cette invitation ?",
                            "Confirmation", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            var invitationService = new InvitationService(_context);
                            invitationService.AnnulerInvitation(inv.Id);
                            _panelContenu.Controls.Clear();
                            ChargerParametres();
                        }
                    };
                    _panelContenu.Controls.Add(btnRefuser);
                }

                // ── Demandes de suppression ──
                var suppressionService = new SuppressionService(_context);
                if (utilisateur.MembreId != null)
                {
                    var demandes = suppressionService
                        .GetDemandesMembre(utilisateur.MembreId.Value);

                    if (demandes.Count > 0)
                    {
                        int ySupp = _authService.EstOrganisateur() ? 620 : 320;
                        AjouterSectionTitre("🗑️ Demandes de suppression en attente",
                            20, ySupp);

                        var listDemandes = CreerListView(
                            new Point(20, ySupp + 35),
                            new Size(700, 150));
                        listDemandes.Columns.Add("Tontine", 200);
                        listDemandes.Columns.Add("Date demande", 130);
                        listDemandes.Columns.Add("Validations", 100);
                        listDemandes.Columns.Add("Mon statut", 150);

                        foreach (var d in demandes)
                        {
                            var dejaValide = suppressionService
                                .ADejaValide(d.Id, utilisateur.MembreId.Value);
                            var item = new ListViewItem(d.NomTontine);
                            item.SubItems.Add(d.DateDemande.ToShortDateString());
                            item.SubItems.Add($"{d.NombreValidations}/{d.NombreMembres}");
                            item.SubItems.Add(dejaValide ? "✅ Répondu" : "⏳ En attente");
                            item.Tag = d;
                            item.ForeColor = dejaValide
                                ? Color.FromArgb(39, 174, 96)
                                : Color.FromArgb(231, 76, 60);
                            listDemandes.Items.Add(item);
                        }

                        listDemandes.DoubleClick += (s, e) =>
                        {
                            if (listDemandes.SelectedItems.Count > 0)
                            {
                                var demande = listDemandes.SelectedItems[0].Tag
                                    as DemandeSuppression;
                                var dejaValide = suppressionService
                                    .ADejaValide(demande!.Id, utilisateur.MembreId.Value);

                                if (dejaValide)
                                {
                                    MessageBox.Show("✅ Vous avez déjà répondu.",
                                        "Info", MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                                    return;
                                }

                                var form = new FormValidationSuppression(
                                    _context, demande, utilisateur.MembreId.Value);
                                if (form.ShowDialog() == DialogResult.OK)
                                {
                                    _panelContenu.Controls.Clear();
                                    ChargerParametres();
                                }
                            }
                        };
                        _panelContenu.Controls.Add(listDemandes);
                    }
                }
            }
        }

        // ══════ HELPERS ══════
        private void AjouterStatCard(string emoji, string label, string valeur, Color couleur, int x, int y)
        {
            var card = new Panel
            {
                Size = new Size(220, 95),
                Location = new Point(x, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblEmoji = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI Emoji", 24),
                Location = new Point(10, 18),
                Size = new Size(50, 55)
            };

            var lblValeur = new Label
            {
                Text = valeur,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = couleur,
                Location = new Point(68, 10),
                Size = new Size(145, 40)
            };

            var lblLabel = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(68, 52),
                Size = new Size(145, 22)
            };

            card.Controls.AddRange(new Control[] { lblEmoji, lblValeur, lblLabel });
            _panelContenu.Controls.Add(card);
        }

        private void AjouterSectionTitre(string texte, int x, int y)
        {
            _panelContenu.Controls.Add(new Label
            {
                Text = texte,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(x, y),
                Size = new Size(800, 26)
            });
        }

        private ListView CreerListView(Point location, Size size)
        {
            return new ListView
            {
                Location = location,
                Size = size,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false
            };
        }

        private Button CreerBouton(string texte, Color couleur, Point location, Size size)
        {
            var btn = new Button
            {
                Text = texte,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = couleur,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = location,
                Size = size,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}