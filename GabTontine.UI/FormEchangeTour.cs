using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormEchangeTour : Form
    {
        private readonly GabTontineContext _context;
        private readonly TourService _tourService;
        private readonly int _tontineId;
        private readonly List<Tour> _tours;

        private ComboBox cboTour1 = new();
        private ComboBox cboTour2 = new();
        private Label lblErreur = new();

        public FormEchangeTour(GabTontineContext context, int tontineId, List<Tour> tours)
        {
            InitializeComponent();
            _context = context;
            _tourService = new TourService(context);
            _tontineId = tontineId;
            _tours = tours;
            ConfigurerUI();
        }

        private void ConfigurerUI()
        {
            this.Text = "Échanger deux tours";
            this.Size = new Size(450, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 246, 250);

            var panel = new Panel
            {
                Size = new Size(410, 320),
                Location = new Point(20, 20),
                BackColor = Color.White
            };
            this.Controls.Add(panel);

            // Titre
            var lblTitre = new Label
            {
                Text = "🔄 Échanger deux tours",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 95, 163),
                Location = new Point(20, 20),
                Size = new Size(370, 26)
            };
            panel.Controls.Add(lblTitre);

            var lblSub = new Label
            {
                Text = "Sélectionnez les deux membres à échanger",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(122, 136, 153),
                Location = new Point(20, 50),
                Size = new Size(370, 18)
            };
            panel.Controls.Add(lblSub);

            // Séparateur
            panel.Controls.Add(new Panel
            {
                Size = new Size(410, 1),
                Location = new Point(0, 75),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            // Tour 1
            panel.Controls.Add(new Label
            {
                Text = "Membre 1 *",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 90),
                Size = new Size(370, 18)
            });

            cboTour1 = new ComboBox
            {
                Location = new Point(20, 112),
                Size = new Size(370, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            foreach (var t in _tours.OrderBy(t => t.Rang))
                cboTour1.Items.Add($"Tour {t.Rang} – {t.Membre?.Nom} {t.Membre?.Prenom}");

            cboTour1.SelectedIndex = 0;
            panel.Controls.Add(cboTour1);

            // Icône échange
            var lblIcone = new Label
            {
                Text = "⇅",
                Font = new Font("Segoe UI", 20),
                ForeColor = Color.FromArgb(46, 95, 163),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(175, 148),
                Size = new Size(60, 35)
            };
            panel.Controls.Add(lblIcone);

            // Tour 2
            panel.Controls.Add(new Label
            {
                Text = "Membre 2 *",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 190),
                Size = new Size(370, 18)
            });

            cboTour2 = new ComboBox
            {
                Location = new Point(20, 212),
                Size = new Size(370, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            foreach (var t in _tours.OrderBy(t => t.Rang))
                cboTour2.Items.Add($"Tour {t.Rang} – {t.Membre?.Nom} {t.Membre?.Prenom}");

            cboTour2.SelectedIndex = _tours.Count > 1 ? 1 : 0;
            panel.Controls.Add(cboTour2);

            // Alerte
            panel.Controls.Add(new Label
            {
                Text = "⚠️ Tout échange sera enregistré dans l'historique.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(243, 156, 18),
                Location = new Point(20, 250),
                Size = new Size(370, 18)
            });

            // Erreur
            lblErreur = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(20, 272),
                Size = new Size(370, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(lblErreur);

            // Boutons
            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 278),
                Size = new Size(110, 32),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAnnuler.Click += (s, e) => this.Close();
            panel.Controls.Add(btnAnnuler);

            var btnEchanger = new Button
            {
                Text = "🔄 Confirmer l'échange",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(195, 278),
                Size = new Size(195, 32),
                Cursor = Cursors.Hand
            };
            btnEchanger.FlatAppearance.BorderSize = 0;
            btnEchanger.Click += Echanger;
            panel.Controls.Add(btnEchanger);
        }

        private void Echanger(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            if (cboTour1.SelectedIndex == cboTour2.SelectedIndex)
            {
                lblErreur.Text = "❌ Veuillez sélectionner deux membres différents.";
                return;
            }

            var tour1 = _tours.OrderBy(t => t.Rang).ElementAt(cboTour1.SelectedIndex);
            var tour2 = _tours.OrderBy(t => t.Rang).ElementAt(cboTour2.SelectedIndex);

            if (tour1.Statut == "Reçu" || tour2.Statut == "Reçu")
            {
                lblErreur.Text = "❌ Impossible d'échanger un tour déjà reçu.";
                return;
            }

            try
            {
                _tourService.EchangerTours(tour1.Id, tour2.Id);

                MessageBox.Show(
                    $"✅ Échange effectué !\n\n" +
                    $"{tour1.Membre?.Nom} {tour1.Membre?.Prenom} ↔ " +
                    $"{tour2.Membre?.Nom} {tour2.Membre?.Prenom}",
                    "Succès",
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
    }
}