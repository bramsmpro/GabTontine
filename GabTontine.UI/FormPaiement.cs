using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormPaiement : Form
    {
        private readonly GabTontineContext _context;
        private readonly CotisationService _cotisationService;
        private readonly Cotisation _cotisation;

        private TextBox txtMontant = new();
        private ComboBox cboMode = new();
        private Label lblErreur = new();

        public FormPaiement(GabTontineContext context, Cotisation cotisation)
        {
            InitializeComponent();
            _context = context;
            _cotisationService = new CotisationService(context);
            _cotisation = cotisation;
            ConfigurerUI();
        }

        private void ConfigurerUI()
        {
            this.Text = "Enregistrer un paiement";
            this.Size = new Size(420, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 246, 250);

            var panel = new Panel
            {
                Size = new Size(380, 320),
                Location = new Point(20, 20),
                BackColor = Color.White
            };
            this.Controls.Add(panel);

            // Titre
            var lblTitre = new Label
            {
                Text = "💳 Enregistrer un paiement",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 95, 163),
                Location = new Point(20, 20),
                Size = new Size(340, 26)
            };
            panel.Controls.Add(lblTitre);

            // Info membre
            var lblMembre = new Label
            {
                Text = $"Membre : {_cotisation.Membre?.Nom} {_cotisation.Membre?.Prenom}",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 60),
                Size = new Size(340, 20)
            };
            panel.Controls.Add(lblMembre);

            var lblDue = new Label
            {
                Text = $"Montant dû : {_cotisation.Montant:N0} XAF",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(20, 85),
                Size = new Size(340, 20)
            };
            panel.Controls.Add(lblDue);

            // Séparateur
            panel.Controls.Add(new Panel
            {
                Size = new Size(380, 1),
                Location = new Point(0, 115),
                BackColor = Color.FromArgb(217, 226, 240)
            });

            // Montant payé
            panel.Controls.Add(new Label
            {
                Text = "Montant payé (XAF) *",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 130),
                Size = new Size(340, 18)
            });

            txtMontant = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, 152),
                Size = new Size(340, 28),
                BorderStyle = BorderStyle.FixedSingle,
                Text = _cotisation.Montant.ToString()
            };
            panel.Controls.Add(txtMontant);

            // Mode paiement
            panel.Controls.Add(new Label
            {
                Text = "Mode de paiement *",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 42, 58),
                Location = new Point(20, 195),
                Size = new Size(340, 18)
            });

            cboMode = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 217),
                Size = new Size(340, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboMode.Items.AddRange(new[] { "Cash", "Mobile Money", "Virement bancaire" });
            cboMode.SelectedIndex = 0;
            panel.Controls.Add(cboMode);

            // Erreur
            lblErreur = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(20, 255),
                Size = new Size(340, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(lblErreur);

            // Boutons
            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 278),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAnnuler.Click += (s, e) => this.Close();
            panel.Controls.Add(btnAnnuler);

            var btnPayer = new Button
            {
                Text = "✓ Valider le paiement",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(190, 278),
                Size = new Size(170, 32),
                Cursor = Cursors.Hand
            };
            btnPayer.FlatAppearance.BorderSize = 0;
            btnPayer.Click += Payer;
            panel.Controls.Add(btnPayer);
        }

        private void Payer(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            if (!decimal.TryParse(txtMontant.Text, out decimal montant) || montant <= 0)
            {
                lblErreur.Text = "❌ Montant invalide.";
                return;
            }

            try
            {
                _cotisation.Montant = montant;
                _cotisation.ModePaiement = cboMode.SelectedItem?.ToString() ?? "Cash";
                _cotisationService.EnregistrerPaiement(_cotisation);

                MessageBox.Show("✅ Paiement enregistré avec succès !",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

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