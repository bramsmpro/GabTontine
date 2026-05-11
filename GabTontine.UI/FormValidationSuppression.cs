using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormValidationSuppression : Form
    {
        private readonly GabTontineContext _context;
        private readonly SuppressionService _suppressionService;
        private readonly DemandeSuppression _demande;
        private readonly int _membreId;
        private TextBox txtCommentaire = new();

        public FormValidationSuppression(GabTontineContext context,
            DemandeSuppression demande, int membreId)
        {
            InitializeComponent();
            _context = context;
            _suppressionService = new SuppressionService(context);
            _demande = demande;
            _membreId = membreId;
            ConfigurerUI();
        }

        private void ConfigurerUI()
        {
            this.Text = "Validation de suppression";
            this.Size = new Size(520, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 246, 250);

            var panel = new Panel
            {
                Size = new Size(480, 420),
                Location = new Point(20, 20),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(panel);

            // Header
            var header = new Panel
            {
                Size = new Size(480, 60),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(231, 76, 60)
            };
            panel.Controls.Add(header);

            header.Controls.Add(new Label
            {
                Text = "🗑️ Demande de Suppression",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                Size = new Size(450, 28)
            });

            // Info tontine
            panel.Controls.Add(new Label
            {
                Text = "Tontine concernée :",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 80),
                Size = new Size(440, 20)
            });

            panel.Controls.Add(new Label
            {
                Text = _demande.NomTontine,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(20, 102),
                Size = new Size(440, 28)
            });

            // Alerte
            var pnlAlerte = new Panel
            {
                Size = new Size(440, 80),
                Location = new Point(20, 140),
                BackColor = Color.FromArgb(254, 242, 242),
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(pnlAlerte);

            pnlAlerte.Controls.Add(new Label
            {
                Text = "⚠️ ATTENTION",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(10, 8),
                Size = new Size(420, 22)
            });

            pnlAlerte.Controls.Add(new Label
            {
                Text = "La suppression de cette tontine entraînera la perte définitive\n" +
                       "de toutes les données (membres, cotisations, tours, historique).\n" +
                       "Cette action est irréversible.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(180, 30, 30),
                Location = new Point(10, 32),
                Size = new Size(420, 42)
            });

            // Progression validations
            var progressText = $"Validations reçues : {_demande.NombreValidations} / {_demande.NombreMembres}";
            panel.Controls.Add(new Label
            {
                Text = progressText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 95, 163),
                Location = new Point(20, 235),
                Size = new Size(440, 22)
            });

            // Barre de progression
            var progress = new Panel
            {
                Size = new Size(440, 10),
                Location = new Point(20, 260),
                BackColor = Color.FromArgb(217, 226, 240)
            };
            panel.Controls.Add(progress);

            if (_demande.NombreMembres > 0)
            {
                var pct = (int)((_demande.NombreValidations * 440.0) / _demande.NombreMembres);
                progress.Controls.Add(new Panel
                {
                    Size = new Size(pct, 10),
                    Location = new Point(0, 0),
                    BackColor = Color.FromArgb(39, 174, 96)
                });
            }

            // Commentaire
            panel.Controls.Add(new Label
            {
                Text = "Commentaire (optionnel) :",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 285),
                Size = new Size(440, 20)
            });

            txtCommentaire = new TextBox
            {
                Location = new Point(20, 308),
                Size = new Size(440, 55),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Exprimez votre avis sur cette suppression..."
            };
            panel.Controls.Add(txtCommentaire);

            // Boutons
            var btnRefuser = new Button
            {
                Text = "✗ Refuser la suppression",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 375),
                Size = new Size(200, 38),
                Cursor = Cursors.Hand
            };
            btnRefuser.FlatAppearance.BorderSize = 0;
            btnRefuser.Click += (s, e) => Valider(false);
            panel.Controls.Add(btnRefuser);

            var btnAccepter = new Button
            {
                Text = "✓ Accepter la suppression",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(260, 375),
                Size = new Size(200, 38),
                Cursor = Cursors.Hand
            };
            btnAccepter.FlatAppearance.BorderSize = 0;
            btnAccepter.Click += (s, e) => Valider(true);
            panel.Controls.Add(btnAccepter);
        }

        private void Valider(bool accepte)
        {
            try
            {
                var message = accepte
                    ? "⚠️ Confirmer l'acceptation de la suppression ?\n\nSi tous les membres acceptent, la tontine sera définitivement supprimée."
                    : "Confirmer le refus de la suppression ?\n\nLa demande de suppression sera annulée.";

                if (MessageBox.Show(message, "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                var supprime = _suppressionService.ValiderSuppression(
                    _demande.Id, _membreId, accepte, txtCommentaire.Text);

                if (supprime)
                {
                    MessageBox.Show(
                        "✅ Tous les membres ont validé.\nLa tontine a été supprimée définitivement.",
                        "Tontine supprimée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else if (!accepte)
                {
                    MessageBox.Show(
                        "❌ Vous avez refusé la suppression.\nLa demande a été annulée.",
                        "Suppression annulée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        $"✅ Votre validation a été enregistrée.\n\nValidations : {_demande.NombreValidations + 1}/{_demande.NombreMembres}\nEn attente des autres membres.",
                        "Validation enregistrée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erreur : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}