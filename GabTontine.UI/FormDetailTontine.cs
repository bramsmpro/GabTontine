using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormDetailTontine : Form
    {
        private readonly GabTontineContext _context;
        private readonly AuthService _authService;
        private readonly TontineService _tontineService;
        private readonly MembreService _membreService;
        private readonly CotisationService _cotisationService;
        private readonly TourService _tourService;
        private Tontine _tontine;
        private Panel _panelOnglet = new Panel();
        private Button? _btnOngletActif = null;

        public FormDetailTontine(GabTontineContext context, Tontine tontine, AuthService authService)
        {
            InitializeComponent();
            _context = context;
            _tontine = tontine;
            _authService = authService;
            _tontineService = new TontineService(context);
            _membreService = new MembreService(context);
            _cotisationService = new CotisationService(context);
            _tourService = new TourService(context);
            ConfigurerUI();
            ChargerMembres();
        }

        private void ConfigurerUI()
        {
            this.Text = $"GabTontine – {_tontine.Nom}";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(244, 246, 250);
            this.MinimumSize = new Size(1100, 750);

            // ── Header ──
            var header = new Panel
            {
                Size = new Size(1100, 100),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 58, 107)
            };
            this.Controls.Add(header);

            var btnRetour = new Button
            {
                Text = "← Retour",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 15),
                Size = new Size(90, 28),
                Cursor = Cursors.Hand
            };
            btnRetour.FlatAppearance.BorderSize = 0;
            btnRetour.Click += (s, e) => this.Close();
            header.Controls.Add(btnRetour);

            var lblNom = new Label
            {
                Text = _tontine.Nom,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 45),
                Size = new Size(600, 35)
            };
            header.Controls.Add(lblNom);

            var lblInfos = new Label
            {
                Text = $"💰 {_tontine.Montant:N0} XAF/mois  •  📅 {_tontine.Frequence}  •  🗓 {_tontine.DateDebut:dd/MM/yyyy} → {_tontine.DateFin:dd/MM/yyyy}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(180, 210, 240),
                Location = new Point(15, 78),
                Size = new Size(700, 18)
            };
            header.Controls.Add(lblInfos);

            var lblStatut = new Label
            {
                Text = $"  {_tontine.Statut}  ",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = _tontine.Statut == "En cours"
                    ? Color.FromArgb(39, 174, 96)
                    : Color.FromArgb(243, 156, 18),
                Location = new Point(900, 20),
                Size = new Size(100, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblStatut);

            var btnModifier = new Button
            {
                Text = "✏️ Modifier",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(46, 95, 163),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(900, 55),
                Size = new Size(100, 28),
                Cursor = Cursors.Hand
            };
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.Click += (s, e) =>
            {
                var form = new FormTontine(_context, _tontine);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _tontine = _tontineService.GetTontine(_tontine.Id)!;
                    lblNom.Text = _tontine.Nom;
                    this.Text = $"GabTontine – {_tontine.Nom}";
                }
            };
            header.Controls.Add(btnModifier);
            // Bouton supprimer
            var btnSupprimer = new Button
            {
                Text = "🗑️ Supprimer",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(1010, 55),
                Size = new Size(100, 28),
                Cursor = Cursors.Hand
            };
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Click += (s, e) =>
            {
                var suppressionService = new SuppressionService(_context);

                // Vérifier si une demande existe déjà
                var demandeExistante = suppressionService.GetDemandeActive(_tontine.Id);
                if (demandeExistante != null)
                {
                    MessageBox.Show(
                        $"Une demande de suppression est déjà en cours.\n" +
                        $"Validations reçues : {demandeExistante.NombreValidations}/{demandeExistante.NombreMembres}",
                        "Demande en cours",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                if (MessageBox.Show(
                    $"Demander la suppression de \"{_tontine.Nom}\" ?\n\n" +
                    $"Tous les membres devront valider cette demande.\n" +
                    $"La tontine ne sera supprimée que si tout le monde accepte.",
                    "Demande de suppression",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                try
                {
                    var organisateurId = _authService.UtilisateurConnecte?.Id ?? 1;
                    suppressionService.CreerDemande(_tontine.Id, organisateurId);

                    MessageBox.Show(
                        "✅ Demande de suppression envoyée !\n\n" +
                        "Tous les membres ont été notifiés.\n" +
                        "La suppression sera effective quand tous auront validé.",
                        "Demande envoyée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Erreur : {ex.Message}",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            header.Controls.Add(btnSupprimer);

            // ── Onglets ──
            var pnlOnglets = new Panel
            {
                Size = new Size(1100, 45),
                Location = new Point(0, 100),
                BackColor = Color.White
            };
            this.Controls.Add(pnlOnglets);

            var onglets = new (string Texte, Action Action)[]
            {
                ("👥 Membres",     ChargerMembres),
                ("📋 Cotisations", ChargerCotisations),
                ("🔄 Tours",       ChargerTours),
                ("📅 Calendrier",  ChargerCalendrier),
                ("📋 Historique",  ChargerHistorique),
            };

            for (int i = 0; i < onglets.Length; i++)
            {
                var o = onglets[i];
                var btn = new Button
                {
                    Text = o.Texte,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.FromArgb(122, 136, 153),
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(i * 150, 0),
                    Size = new Size(150, 45),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 245, 255);
                var action = o.Action;
                btn.Click += (s, e) =>
                {
                    SetOngletActif(btn);
                    _panelOnglet.Controls.Clear();
                    action();
                };
                pnlOnglets.Controls.Add(btn);
                if (i == 0) SetOngletActif(btn);
            }

            // ── Panel contenu ──
            _panelOnglet = new Panel
            {
                Location = new Point(0, 145),
                Size = new Size(1100, 605),
                BackColor = Color.FromArgb(244, 246, 250),
                AutoScroll = true
            };
            this.Controls.Add(_panelOnglet);
            _panelOnglet.BringToFront();
        }

        private void SetOngletActif(Button btn)
        {
            if (_btnOngletActif != null)
            {
                _btnOngletActif.ForeColor = Color.FromArgb(122, 136, 153);
                _btnOngletActif.BackColor = Color.White;
                _btnOngletActif.Font = new Font("Segoe UI", 10);
            }
            btn.ForeColor = Color.FromArgb(46, 95, 163);
            btn.BackColor = Color.FromArgb(240, 245, 255);
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            _btnOngletActif = btn;
        }

        // ══════ MEMBRES ══════
        private void ChargerMembres()
        {
            _tontine = _tontineService.GetTontine(_tontine.Id)!;
            var membres = _membreService.GetMembresTontine(_tontine.Id);

            var btnInviter = CreerBouton("✉️ Inviter un membre",
                Color.FromArgb(46, 95, 163), new Point(20, 20), new Size(170, 32));
            btnInviter.Click += (s, e) =>
            {
                var organisateurId = _authService.UtilisateurConnecte?.Id ?? 1;
                var form = new FormInvitation(_context, _tontine.Id, organisateurId, _tontine.Nom);
                form.ShowDialog();
                _panelOnglet.Controls.Clear();
                ChargerMembres();
            };
            _panelOnglet.Controls.Add(btnInviter);

            var lblInfo = new Label
            {
                Text = $"👥 {membres.Count} membre(s)  •  💡 Double-clic pour modifier",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(205, 28),
                Size = new Size(600, 18)
            };
            _panelOnglet.Controls.Add(lblInfo);

            var listView = CreerListView(new Point(20, 65), new Size(1040, 480));
            listView.Columns.Add("Nom", 130);
            listView.Columns.Add("Prénom", 130);
            listView.Columns.Add("Téléphone", 120);
            listView.Columns.Add("Email", 170);
            listView.Columns.Add("Statut", 90);
            listView.Columns.Add("Date adhésion", 110);
            listView.Columns.Add("Cotisations payées", 130);
            listView.Columns.Add("Retards", 80);

            foreach (var m in membres)
            {
                var cotisations = _cotisationService.GetCotisationsMembre(m.Id);
                var payees = cotisations.Count(c => c.Statut == "Payé");
                var retards = cotisations.Count(c => c.Statut == "En retard");

                var item = new ListViewItem(m.Nom);
                item.SubItems.Add(m.Prenom);
                item.SubItems.Add(m.Telephone);
                item.SubItems.Add(m.Email);
                item.SubItems.Add(m.Statut);
                item.SubItems.Add(m.DateAdhesion.ToShortDateString());
                item.SubItems.Add($"{payees}/{cotisations.Count}");
                item.SubItems.Add(retards > 0 ? $"⚠️ {retards}" : "✅ 0");
                item.Tag = m;

                if (m.Statut == "Suspendu")
                    item.ForeColor = Color.FromArgb(231, 76, 60);
                else if (retards > 0)
                    item.ForeColor = Color.FromArgb(230, 100, 30);

                listView.Items.Add(item);
            }

            listView.DoubleClick += (s, e) =>
            {
                if (listView.SelectedItems.Count > 0)
                {
                    var m = listView.SelectedItems[0].Tag as Membre;
                    var form = new FormMembre(_context, m, _tontine.Id);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _panelOnglet.Controls.Clear();
                        ChargerMembres();
                    }
                }
            };
            _panelOnglet.Controls.Add(listView);
        }

        // ══════ COTISATIONS ══════
        private void ChargerCotisations()
        {
            var cotisations = _cotisationService.GetCotisationsTontine(_tontine.Id);
            var membres = _membreService.GetMembresTontine(_tontine.Id);

            var btnGenerer = CreerBouton("⚡ Générer cotisations",
                Color.FromArgb(39, 174, 96), new Point(20, 20), new Size(180, 32));
            btnGenerer.Click += (s, e) =>
            {
                if (membres.Count == 0)
                {
                    MessageBox.Show("Aucun membre dans cette tontine.",
                        "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Générer les cotisations pour tous les membres ?",
                    "Confirmation", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _cotisationService.GenererCotisations(_tontine.Id);
                    _panelOnglet.Controls.Clear();
                    ChargerCotisations();
                }
            };
            _panelOnglet.Controls.Add(btnGenerer);

            var btnPenalites = CreerBouton("⚠️ Appliquer pénalités",
                Color.FromArgb(231, 76, 60), new Point(215, 20), new Size(180, 32));
            btnPenalites.Click += (s, e) =>
            {
                if (MessageBox.Show("Appliquer les pénalités aux cotisations en retard ?",
                    "Confirmation", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _cotisationService.AppliquerPenalites(_tontine.Id, 5);
                    _panelOnglet.Controls.Clear();
                    ChargerCotisations();
                    MessageBox.Show("✅ Pénalités appliquées !",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            _panelOnglet.Controls.Add(btnPenalites);

            var payees = cotisations.Count(c => c.Statut == "Payé");
            var retards = cotisations.Count(c => c.Statut == "En retard");
            var attente = cotisations.Count(c => c.Statut == "En attente");
            var totalCollecte = cotisations.Where(c => c.Statut == "Payé").Sum(c => c.Montant);

            AjouterMiniCard("✅ Payées", payees.ToString(),
                Color.FromArgb(39, 174, 96), new Point(20, 65));
            AjouterMiniCard("⚠️ En retard", retards.ToString(),
                Color.FromArgb(231, 76, 60), new Point(185, 65));
            AjouterMiniCard("🕐 En attente", attente.ToString(),
                Color.FromArgb(243, 156, 18), new Point(350, 65));
            AjouterMiniCard("💰 Collecté", $"{totalCollecte:N0} XAF",
                Color.FromArgb(46, 95, 163), new Point(515, 65));

            var lblFiltre = new Label
            {
                Text = "Filtrer :",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 148),
                Size = new Size(55, 22)
            };
            _panelOnglet.Controls.Add(lblFiltre);

            var cboFiltre = new ComboBox
            {
                Location = new Point(78, 146),
                Size = new Size(150, 26),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboFiltre.Items.AddRange(new[] { "Tous", "Payé", "En attente", "En retard" });
            cboFiltre.SelectedIndex = 0;
            _panelOnglet.Controls.Add(cboFiltre);

            var listView = CreerListView(new Point(20, 180), new Size(1040, 360));
            listView.Columns.Add("Membre", 170);
            listView.Columns.Add("Montant dû (XAF)", 130);
            listView.Columns.Add("Date prévue", 110);
            listView.Columns.Add("Date paiement", 110);
            listView.Columns.Add("Mode paiement", 120);
            listView.Columns.Add("Statut", 100);
            listView.Columns.Add("Pénalité (XAF)", 110);
            _panelOnglet.Controls.Add(listView);

            void RemplirListe(string filtre)
            {
                listView.Items.Clear();
                var liste = filtre == "Tous"
                    ? cotisations
                    : cotisations.Where(c => c.Statut == filtre).ToList();

                foreach (var c in liste.OrderBy(c => c.DatePrevue))
                {
                    var item = new ListViewItem($"{c.Membre?.Nom} {c.Membre?.Prenom}");
                    item.SubItems.Add(c.Montant.ToString("N0"));
                    item.SubItems.Add(c.DatePrevue.ToShortDateString());
                    item.SubItems.Add(c.DatePaiement?.ToShortDateString() ?? "—");
                    item.SubItems.Add(c.ModePaiement == "" ? "—" : c.ModePaiement);
                    item.SubItems.Add(c.Statut);
                    item.SubItems.Add(c.Penalite > 0 ? c.Penalite.ToString("N0") : "—");
                    item.Tag = c;

                    if (c.Statut == "Payé")
                        item.ForeColor = Color.FromArgb(39, 174, 96);
                    else if (c.Statut == "En retard")
                        item.ForeColor = Color.FromArgb(231, 76, 60);
                    else
                        item.ForeColor = Color.FromArgb(243, 156, 18);

                    listView.Items.Add(item);
                }
            }

            RemplirListe("Tous");

            cboFiltre.SelectedIndexChanged += (s, e) =>
                RemplirListe(cboFiltre.SelectedItem?.ToString() ?? "Tous");

            listView.DoubleClick += (s, e) =>
            {
                if (listView.SelectedItems.Count > 0)
                {
                    var c = listView.SelectedItems[0].Tag as Cotisation;
                    if (c?.Statut == "Payé")
                    {
                        MessageBox.Show("✅ Cette cotisation est déjà payée.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    var form = new FormPaiement(_context, c!);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _panelOnglet.Controls.Clear();
                        ChargerCotisations();
                    }
                }
            };

            _panelOnglet.Controls.Add(new Label
            {
                Text = "💡 Double-cliquez sur une cotisation pour enregistrer un paiement",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(20, 548),
                Size = new Size(700, 18)
            });
        }

        private void AjouterMiniCard(string label, string valeur, Color couleur, Point location)
        {
            var card = new Panel
            {
                Size = new Size(155, 65),
                Location = location,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            card.Controls.Add(new Label
            {
                Text = valeur,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = couleur,
                Location = new Point(10, 8),
                Size = new Size(135, 30)
            });

            card.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(10, 38),
                Size = new Size(135, 18)
            });

            _panelOnglet.Controls.Add(card);
        }

        // ══════ TOURS ══════
        private void ChargerTours()
        {
            var tours = _tourService.GetToursTontine(_tontine.Id);
            var membres = _membreService.GetMembresTontine(_tontine.Id);

            var btnTirage = CreerBouton("🎲 Tirage au sort",
                Color.FromArgb(46, 95, 163), new Point(20, 20), new Size(150, 32));
            btnTirage.Click += (s, e) =>
            {
                if (membres.Count == 0)
                {
                    MessageBox.Show("Aucun membre dans cette tontine.",
                        "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (tours.Count > 0)
                {
                    if (MessageBox.Show(
                        "Des tours existent déjà. Voulez-vous recommencer le tirage ?",
                        "Confirmation", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning) != DialogResult.Yes) return;

                    foreach (var t in tours)
                        _context.Tours.Remove(t);
                    _context.SaveChanges();
                }
                _tourService.GenererToursAleatoires(_tontine.Id);
                _panelOnglet.Controls.Clear();
                ChargerTours();
            };
            _panelOnglet.Controls.Add(btnTirage);

            var btnEchanger = CreerBouton("🔄 Échanger deux tours",
                Color.FromArgb(243, 156, 18), new Point(185, 20), new Size(180, 32));
            btnEchanger.Click += (s, e) =>
            {
                if (tours.Count < 2)
                {
                    MessageBox.Show("Il faut au moins 2 tours pour effectuer un échange.",
                        "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var form = new FormEchangeTour(_context, _tontine.Id, tours);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _panelOnglet.Controls.Clear();
                    ChargerTours();
                }
            };
            _panelOnglet.Controls.Add(btnEchanger);

            var recus = tours.Count(t => t.Statut == "Reçu");
            var attente = tours.Count(t => t.Statut == "En attente");
            var montantTotal = _tontine.Montant * membres.Count;

            AjouterMiniCard("✅ Reçus", recus.ToString(),
                Color.FromArgb(39, 174, 96), new Point(20, 65));
            AjouterMiniCard("🕐 En attente", attente.ToString(),
                Color.FromArgb(46, 95, 163), new Point(185, 65));
            AjouterMiniCard("💰 Cagnotte", $"{montantTotal:N0} XAF",
                Color.FromArgb(243, 156, 18), new Point(350, 65));

            var prochain = _tourService.GetProchainTour(_tontine.Id);
            if (prochain != null)
            {
                var pnlProchain = new Panel
                {
                    Size = new Size(580, 50),
                    Location = new Point(515, 65),
                    BackColor = Color.FromArgb(232, 238, 248),
                    BorderStyle = BorderStyle.FixedSingle
                };
                pnlProchain.Controls.Add(new Label
                {
                    Text = $"🔜 Prochain : {prochain.Membre?.Nom} {prochain.Membre?.Prenom}  •  {prochain.DateAttributionPrevue:dd/MM/yyyy}  •  {montantTotal:N0} XAF",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 95, 163),
                    Location = new Point(10, 15),
                    Size = new Size(560, 22)
                });
                _panelOnglet.Controls.Add(pnlProchain);
            }

            var listView = CreerListView(new Point(20, 130), new Size(1040, 410));
            listView.Columns.Add("Rang", 55);
            listView.Columns.Add("Membre", 200);
            listView.Columns.Add("Date prévue", 120);
            listView.Columns.Add("Cagnotte (XAF)", 130);
            listView.Columns.Add("Date réception", 120);
            listView.Columns.Add("Statut", 100);
            _panelOnglet.Controls.Add(listView);

            foreach (var t in tours.OrderBy(t => t.Rang))
            {
                var item = new ListViewItem(t.Rang.ToString());
                item.SubItems.Add($"{t.Membre?.Nom} {t.Membre?.Prenom}");
                item.SubItems.Add(t.DateAttributionPrevue.ToShortDateString());
                item.SubItems.Add(montantTotal.ToString("N0"));
                item.SubItems.Add(t.DateReception?.ToShortDateString() ?? "—");
                item.SubItems.Add(t.Statut);
                item.Tag = t;

                if (t.Statut == "Reçu")
                    item.ForeColor = Color.FromArgb(39, 174, 96);
                else if (prochain != null && t.Id == prochain.Id)
                {
                    item.ForeColor = Color.FromArgb(46, 95, 163);
                    item.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }

                listView.Items.Add(item);
            }

            listView.DoubleClick += (s, e) =>
            {
                if (listView.SelectedItems.Count > 0)
                {
                    var tour = listView.SelectedItems[0].Tag as Tour;
                    if (tour?.Statut == "Reçu")
                    {
                        MessageBox.Show("✅ Ce membre a déjà reçu sa cagnotte.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (MessageBox.Show(
                        $"Confirmer la réception de {montantTotal:N0} XAF par {tour?.Membre?.Nom} {tour?.Membre?.Prenom} ?",
                        "Confirmation", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _tourService.ValiderReception(tour!.Id, montantTotal);
                        _panelOnglet.Controls.Clear();
                        ChargerTours();
                    }
                }
            };

            _panelOnglet.Controls.Add(new Label
            {
                Text = "💡 Double-cliquez sur un tour pour valider la réception de la cagnotte",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(20, 548),
                Size = new Size(700, 18)
            });
        }

        // ══════ CALENDRIER ══════
        private void ChargerCalendrier()
        {
            _panelOnglet.Controls.Add(new Label
            {
                Text = "📅 Calendrier des cotisations",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 20),
                Size = new Size(500, 28)
            });

            var cotisations = _cotisationService.GetCotisationsTontine(_tontine.Id);
            var moisGroupes = cotisations
                .GroupBy(c => new { c.DatePrevue.Year, c.DatePrevue.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);

            int y = 60;
            foreach (var groupe in moisGroupes)
            {
                _panelOnglet.Controls.Add(new Label
                {
                    Text = $"📆 {new DateTime(groupe.Key.Year, groupe.Key.Month, 1):MMMM yyyy}",
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 95, 163),
                    Location = new Point(20, y),
                    Size = new Size(400, 24)
                });
                y += 30;

                foreach (var c in groupe)
                {
                    var couleur = c.Statut == "Payé"
                        ? Color.FromArgb(39, 174, 96)
                        : c.Statut == "En retard"
                            ? Color.FromArgb(231, 76, 60)
                            : Color.FromArgb(243, 156, 18);

                    var pnl = new Panel
                    {
                        Size = new Size(1000, 32),
                        Location = new Point(20, y),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    pnl.Controls.Add(new Panel
                    {
                        Size = new Size(6, 32),
                        Location = new Point(0, 0),
                        BackColor = couleur
                    });

                    pnl.Controls.Add(new Label
                    {
                        Text = $"{c.Membre?.Nom} {c.Membre?.Prenom}",
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Location = new Point(15, 8),
                        Size = new Size(200, 18)
                    });

                    pnl.Controls.Add(new Label
                    {
                        Text = $"{c.Montant:N0} XAF",
                        Font = new Font("Segoe UI", 9),
                        Location = new Point(220, 8),
                        Size = new Size(120, 18)
                    });

                    pnl.Controls.Add(new Label
                    {
                        Text = c.Statut,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = couleur,
                        Location = new Point(350, 8),
                        Size = new Size(100, 18)
                    });

                    _panelOnglet.Controls.Add(pnl);
                    y += 36;
                }
                y += 15;
            }

            if (!cotisations.Any())
            {
                _panelOnglet.Controls.Add(new Label
                {
                    Text = "Aucune cotisation générée pour cette tontine.",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.FromArgb(122, 136, 153),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(20, 200),
                    Size = new Size(1000, 30)
                });
            }
        }

        // ══════ HISTORIQUE ══════
        private void ChargerHistorique()
        {
            var historiques = _context.Historiques
                .Where(h => h.EntiteId == _tontine.Id)
                .OrderByDescending(h => h.DateAction)
                .ToList();

            var listView = CreerListView(new Point(20, 20), new Size(1040, 540));
            listView.Columns.Add("Date", 130);
            listView.Columns.Add("Action", 120);
            listView.Columns.Add("Détail", 450);
            listView.Columns.Add("Utilisateur", 150);

            foreach (var h in historiques)
            {
                var item = new ListViewItem(h.DateAction.ToString("dd/MM/yyyy HH:mm"));
                item.SubItems.Add(h.Action);
                item.SubItems.Add(h.NouvelleValeur);
                item.SubItems.Add($"User #{h.UserId}");
                listView.Items.Add(item);
            }
            _panelOnglet.Controls.Add(listView);

            if (historiques.Count == 0)
            {
                _panelOnglet.Controls.Add(new Label
                {
                    Text = "Aucun historique pour cette tontine.",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.FromArgb(122, 136, 153),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(20, 200),
                    Size = new Size(1000, 30)
                });
            }
        }

        // ══════ HELPERS ══════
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