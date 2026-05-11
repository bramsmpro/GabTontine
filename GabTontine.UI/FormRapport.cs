using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;
using System.Drawing.Printing;

namespace GabTontine.UI
{
    public partial class FormRapport : Form
    {
        private readonly GabTontineContext _context;
        private readonly TontineService _tontineService;
        private readonly CotisationService _cotisationService;
        private readonly MembreService _membreService;
        private List<Tontine> _tontines = new();
        private Tontine? _tontineSelectionnee = null;
        private List<string> _lignesRapport = new();
        private int _pageCourante = 0;

        public FormRapport(GabTontineContext context)
        {
            InitializeComponent();
            _context = context;
            _tontineService = new TontineService(context);
            _cotisationService = new CotisationService(context);
            _membreService = new MembreService(context);
            _tontines = _tontineService.GetToutesLesTontines();
            ConfigurerUI();
        }

        private void ConfigurerUI()
        {
            this.Text = "GabTontine – Rapports";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(244, 246, 250);
            this.MinimumSize = new Size(1000, 700);

            // ── Header ──
            var header = new Panel
            {
                Size = new Size(1000, 60),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 58, 107)
            };
            this.Controls.Add(header);

            header.Controls.Add(new Label
            {
                Text = "📈 Rapports & Statistiques",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                Size = new Size(500, 32)
            });

            // ── Panneau gauche (sélection) ──
            var pnlGauche = new Panel
            {
                Size = new Size(260, 620),
                Location = new Point(0, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlGauche);

            pnlGauche.Controls.Add(new Label
            {
                Text = "Sélectionner une tontine",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(15, 15),
                Size = new Size(230, 20)
            });

            var listTontines = new ListBox
            {
                Location = new Point(15, 45),
                Size = new Size(230, 200),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            foreach (var t in _tontines)
                listTontines.Items.Add(t.Nom);

            pnlGauche.Controls.Add(listTontines);

            pnlGauche.Controls.Add(new Label
            {
                Text = "Type de rapport",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(15, 260),
                Size = new Size(230, 20)
            });

            var cboType = new ComboBox
            {
                Location = new Point(15, 285),
                Size = new Size(230, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboType.Items.AddRange(new[]
            {
                "Résumé général",
                "Rapport des cotisations",
                "Rapport des membres",
                "Rapport des tours"
            });
            cboType.SelectedIndex = 0;
            pnlGauche.Controls.Add(cboType);

            pnlGauche.Controls.Add(new Label
            {
                Text = "Période",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(15, 325),
                Size = new Size(230, 20)
            });

            var dtpDebut = new DateTimePicker
            {
                Location = new Point(15, 350),
                Size = new Size(230, 28),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(-1)
            };
            pnlGauche.Controls.Add(dtpDebut);

            var dtpFin = new DateTimePicker
            {
                Location = new Point(15, 385),
                Size = new Size(230, 28),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };
            pnlGauche.Controls.Add(dtpFin);

            var btnGenerer = new Button
            {
                Text = "📊 Générer le rapport",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 430),
                Size = new Size(230, 36),
                Cursor = Cursors.Hand
            };
            btnGenerer.FlatAppearance.BorderSize = 0;
            btnGenerer.Click += (s, e) =>
            {
                if (listTontines.SelectedIndex < 0)
                {
                    MessageBox.Show("Veuillez sélectionner une tontine.",
                        "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _tontineSelectionnee = _tontines[listTontines.SelectedIndex];
                GenererRapport(cboType.SelectedItem?.ToString() ?? "Résumé général",
                    dtpDebut.Value, dtpFin.Value, txtRapport);
            };
            pnlGauche.Controls.Add(btnGenerer);

            var btnImprimer = new Button
            {
                Text = "🖨️ Imprimer",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 480),
                Size = new Size(230, 36),
                Cursor = Cursors.Hand
            };
            btnImprimer.FlatAppearance.BorderSize = 0;
            btnImprimer.Click += Imprimer;
            pnlGauche.Controls.Add(btnImprimer);

            var btnFermer = new Button
            {
                Text = "Fermer",
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 530),
                Size = new Size(230, 36),
                Cursor = Cursors.Hand
            };
            btnFermer.Click += (s, e) => this.Close();
            pnlGauche.Controls.Add(btnFermer);

            // ── Panneau droit (aperçu) ──
            var pnlDroit = new Panel
            {
                Location = new Point(262, 60),
                Size = new Size(738, 620),
                BackColor = Color.White
            };
            this.Controls.Add(pnlDroit);

            txtRapport = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(718, 600),
                Font = new Font("Courier New", 10),
                BackColor = Color.White,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            pnlDroit.Controls.Add(txtRapport);
        }

        private RichTextBox txtRapport = new();

        private void GenererRapport(string type, DateTime debut, DateTime fin, RichTextBox txt)
        {
            if (_tontineSelectionnee == null) return;

            _lignesRapport.Clear();
            txt.Clear();

            var membres = _membreService.GetMembresTontine(_tontineSelectionnee.Id);
            var cotisations = _cotisationService.GetCotisationsTontine(_tontineSelectionnee.Id)
                .Where(c => c.DatePrevue >= debut && c.DatePrevue <= fin)
                .ToList();

            // En-tête
            AjouterLigne(txt, "═══════════════════════════════════════════════════════", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "                    GABTONTINE", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, $"               {type.ToUpper()}", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "═══════════════════════════════════════════════════════", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "");
            AjouterLigne(txt, $"Tontine    : {_tontineSelectionnee.Nom}", Color.FromArgb(28, 42, 58), true);
            AjouterLigne(txt, $"Période    : {debut:dd/MM/yyyy} – {fin:dd/MM/yyyy}");
            AjouterLigne(txt, $"Généré le  : {DateTime.Now:dd/MM/yyyy à HH:mm}");
            AjouterLigne(txt, "───────────────────────────────────────────────────────");
            AjouterLigne(txt, "");

            switch (type)
            {
                case "Résumé général":
                    GenererResumeGeneral(txt, membres, cotisations);
                    break;
                case "Rapport des cotisations":
                    GenererRapportCotisations(txt, cotisations);
                    break;
                case "Rapport des membres":
                    GenererRapportMembres(txt, membres, cotisations);
                    break;
                case "Rapport des tours":
                    GenererRapportTours(txt);
                    break;
            }

            AjouterLigne(txt, "");
            AjouterLigne(txt, "═══════════════════════════════════════════════════════", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "              Fin du rapport – GabTontine v1.0", Color.FromArgb(46, 95, 163), false);
            AjouterLigne(txt, "═══════════════════════════════════════════════════════", Color.FromArgb(46, 95, 163), true);
        }

        private void GenererResumeGeneral(RichTextBox txt, List<Membre> membres, List<Cotisation> cotisations)
        {
            var payees = cotisations.Count(c => c.Statut == "Payé");
            var retards = cotisations.Count(c => c.Statut == "En retard");
            var attente = cotisations.Count(c => c.Statut == "En attente");
            var totalCollecte = cotisations.Where(c => c.Statut == "Payé").Sum(c => c.Montant);
            var totalPenalites = cotisations.Sum(c => c.Penalite);

            AjouterLigne(txt, "📊 RÉSUMÉ GÉNÉRAL", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "");
            AjouterLigne(txt, $"  Nombre de membres     : {membres.Count}");
            AjouterLigne(txt, $"  Membres actifs        : {membres.Count(m => m.Statut == "Actif")}");
            AjouterLigne(txt, $"  Membres suspendus     : {membres.Count(m => m.Statut == "Suspendu")}");
            AjouterLigne(txt, "");
            AjouterLigne(txt, $"  Cotisations payées    : {payees}", Color.FromArgb(39, 174, 96), true);
            AjouterLigne(txt, $"  Cotisations en retard : {retards}", Color.FromArgb(231, 76, 60), true);
            AjouterLigne(txt, $"  Cotisations en attente: {attente}", Color.FromArgb(243, 156, 18), true);
            AjouterLigne(txt, "");
            AjouterLigne(txt, $"  Total collecté        : {totalCollecte:N0} XAF", Color.FromArgb(39, 174, 96), true);
            AjouterLigne(txt, $"  Total pénalités       : {totalPenalites:N0} XAF", Color.FromArgb(231, 76, 60), true);
            AjouterLigne(txt, $"  Montant/membre        : {_tontineSelectionnee!.Montant:N0} XAF");
            AjouterLigne(txt, $"  Cagnotte totale       : {_tontineSelectionnee.Montant * membres.Count:N0} XAF");
        }

        private void GenererRapportCotisations(RichTextBox txt, List<Cotisation> cotisations)
        {
            AjouterLigne(txt, "📋 DÉTAIL DES COTISATIONS", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "");
            AjouterLigne(txt, $"  {"Membre",-25} {"Montant",-15} {"Date",-12} {"Statut",-12} {"Pénalité",-10}");
            AjouterLigne(txt, "  " + new string('─', 74));

            foreach (var c in cotisations.OrderBy(c => c.DatePrevue))
            {
                var nom = $"{c.Membre?.Nom} {c.Membre?.Prenom}";
                if (nom.Length > 24) nom = nom[..24];
                var couleur = c.Statut == "Payé"
                    ? Color.FromArgb(39, 174, 96)
                    : c.Statut == "En retard"
                        ? Color.FromArgb(231, 76, 60)
                        : Color.FromArgb(243, 156, 18);

                AjouterLigne(txt,
                    $"  {nom,-25} {c.Montant:N0} XAF     {c.DatePrevue:dd/MM/yy}   {c.Statut,-12} {(c.Penalite > 0 ? c.Penalite.ToString("N0") + " XAF" : "—")}",
                    couleur, false);
            }

            AjouterLigne(txt, "  " + new string('─', 74));
            var total = cotisations.Where(c => c.Statut == "Payé").Sum(c => c.Montant);
            AjouterLigne(txt, $"  TOTAL COLLECTÉ : {total:N0} XAF", Color.FromArgb(39, 174, 96), true);
        }

        private void GenererRapportMembres(RichTextBox txt, List<Membre> membres, List<Cotisation> cotisations)
        {
            AjouterLigne(txt, "👥 RAPPORT DES MEMBRES", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "");

            foreach (var m in membres)
            {
                var cotsMembre = cotisations.Where(c => c.MembreId == m.Id).ToList();
                var payees = cotsMembre.Count(c => c.Statut == "Payé");
                var retards = cotsMembre.Count(c => c.Statut == "En retard");
                var totalPaye = cotsMembre.Where(c => c.Statut == "Payé").Sum(c => c.Montant);

                var couleur = retards > 0
                    ? Color.FromArgb(231, 76, 60)
                    : Color.FromArgb(39, 174, 96);

                AjouterLigne(txt, $"  ▶ {m.Nom} {m.Prenom}", couleur, true);
                AjouterLigne(txt, $"    Téléphone     : {m.Telephone}");
                AjouterLigne(txt, $"    Statut        : {m.Statut}");
                AjouterLigne(txt, $"    Cotisations   : {payees} payées / {cotsMembre.Count} total");
                AjouterLigne(txt, $"    Retards       : {retards}");
                AjouterLigne(txt, $"    Total payé    : {totalPaye:N0} XAF");
                AjouterLigne(txt, "");
            }
        }

        private void GenererRapportTours(RichTextBox txt)
        {
            var tours = _context.Tours
                .Where(t => t.TontineId == _tontineSelectionnee!.Id)
                .OrderBy(t => t.Rang)
                .ToList();

            AjouterLigne(txt, "🔄 RAPPORT DES TOURS", Color.FromArgb(46, 95, 163), true);
            AjouterLigne(txt, "");
            AjouterLigne(txt, $"  {"Rang",-6} {"Membre",-25} {"Date prévue",-14} {"Statut",-12}");
            AjouterLigne(txt, "  " + new string('─', 57));

            foreach (var t in tours)
            {
                var membre = _context.Membres.Find(t.MembreId);
                var nom = $"{membre?.Nom} {membre?.Prenom}";
                var couleur = t.Statut == "Reçu"
                    ? Color.FromArgb(39, 174, 96)
                    : Color.FromArgb(46, 95, 163);

                AjouterLigne(txt,
                    $"  {t.Rang,-6} {nom,-25} {t.DateAttributionPrevue:dd/MM/yyyy}     {t.Statut}",
                    couleur, false);
            }
        }

        private void AjouterLigne(RichTextBox txt, string texte,
            Color? couleur = null, bool gras = false)
        {
            _lignesRapport.Add(texte);
            txt.SelectionStart = txt.TextLength;
            txt.SelectionLength = 0;
            txt.SelectionColor = couleur ?? Color.FromArgb(28, 42, 58);
            txt.SelectionFont = new Font("Courier New",
                10, gras ? FontStyle.Bold : FontStyle.Regular);
            txt.AppendText(texte + "\n");
        }

        private void Imprimer(object? sender, EventArgs e)
        {
            if (_lignesRapport.Count == 0)
            {
                MessageBox.Show("Veuillez d'abord générer un rapport.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var printDoc = new PrintDocument();
            _pageCourante = 0;

            printDoc.PrintPage += (s, ev) =>
            {
                var font = new Font("Courier New", 9);
                var fontBold = new Font("Courier New", 9, FontStyle.Bold);
                float y = ev.MarginBounds.Top;
                float lineHeight = font.GetHeight(ev.Graphics);
                int lignesParPage = (int)((ev.MarginBounds.Height) / lineHeight);

                int start = _pageCourante * lignesParPage;
                int end = Math.Min(start + lignesParPage, _lignesRapport.Count);

                for (int i = start; i < end; i++)
                {
                    ev.Graphics.DrawString(_lignesRapport[i],
                        font, Brushes.Black,
                        ev.MarginBounds.Left, y);
                    y += lineHeight;
                }

                _pageCourante++;
                ev.HasMorePages = end < _lignesRapport.Count;
            };

            var dialog = new PrintDialog
            {
                Document = printDoc
            };

            if (dialog.ShowDialog() == DialogResult.OK)
                printDoc.Print();
        }
    }
}