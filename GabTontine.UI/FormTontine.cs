using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormTontine : Form
    {
        private readonly GabTontineContext _context;
        private readonly TontineService _tontineService;
        private readonly Tontine? _tontine;

        private TextBox txtNom = new();
        private TextBox txtMontant = new();
        private ComboBox cboFrequence = new();
        private DateTimePicker dtpDebut = new();
        private DateTimePicker dtpFin = new();
        private TextBox txtDescription = new();

        public FormTontine(GabTontineContext context, Tontine? tontine = null)
        {
            InitializeComponent();
            _context = context;
            _tontineService = new TontineService(context);
            _tontine = tontine;
            ConfigurerUI();
            if (_tontine != null) ChargerDonnees();
        }

        private void ConfigurerUI()
        {
            this.Text = _tontine == null ? "Nouvelle tontine" : "Modifier la tontine";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(244, 246, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var panel = new Panel
            {
                Size = new Size(460, 420),
                Location = new Point(20, 20),
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            this.Controls.Add(panel);

            // Nom
            AjouterLabel(panel, "Nom de la tontine *", 20, 20);
            txtNom = AjouterTextBox(panel, 20, 42, 420);

            // Montant
            AjouterLabel(panel, "Montant de cotisation (XAF) *", 20, 80);
            txtMontant = AjouterTextBox(panel, 20, 102, 200);

            // Fréquence
            AjouterLabel(panel, "Fréquence *", 240, 80);
            cboFrequence = new ComboBox
            {
                Location = new Point(240, 102),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboFrequence.Items.AddRange(new[] { "Hebdomadaire", "Mensuelle", "Bimensuelle" });
            cboFrequence.SelectedIndex = 1;
            panel.Controls.Add(cboFrequence);

            // Date début
            AjouterLabel(panel, "Date de début *", 20, 140);
            dtpDebut = new DateTimePicker
            {
                Location = new Point(20, 162),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };
            panel.Controls.Add(dtpDebut);

            // Date fin
            AjouterLabel(panel, "Date de fin *", 240, 140);
            dtpFin = new DateTimePicker
            {
                Location = new Point(240, 162),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(12)
            };
            panel.Controls.Add(dtpFin);

            // Description
            AjouterLabel(panel, "Description / Règles", 20, 200);
            txtDescription = new TextBox
            {
                Location = new Point(20, 222),
                Size = new Size(420, 80),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(txtDescription);

            // Boutons
            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Font = new Font("Segoe UI", 10),
                Location = new Point(220, 330),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAnnuler.Click += (s, e) => this.Close();
            panel.Controls.Add(btnAnnuler);

            var btnSauver = new Button
            {
                Text = _tontine == null ? "✓ Créer" : "✓ Modifier",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(330, 330),
                Size = new Size(110, 35),
                Cursor = Cursors.Hand
            };
            btnSauver.FlatAppearance.BorderSize = 0;
            btnSauver.Click += Sauvegarder;
            panel.Controls.Add(btnSauver);
        }

        private void ChargerDonnees()
        {
            if (_tontine == null) return;
            txtNom.Text = _tontine.Nom;
            txtMontant.Text = _tontine.Montant.ToString();
            cboFrequence.SelectedItem = _tontine.Frequence;
            dtpDebut.Value = _tontine.DateDebut;
            dtpFin.Value = _tontine.DateFin;
            txtDescription.Text = _tontine.Statut;
        }

        private void Sauvegarder(object? sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtMontant.Text, out decimal montant))
                    throw new Exception("Le montant doit être un nombre valide.");

                if (_tontine == null)
                {
                    var nouvelle = new Tontine
                    {
                        Nom = txtNom.Text,
                        Montant = montant,
                        Frequence = cboFrequence.SelectedItem?.ToString() ?? "Mensuelle",
                        DateDebut = dtpDebut.Value,
                        DateFin = dtpFin.Value,
                        Statut = "Brouillon"
                    };
                    _tontineService.CreerTontine(nouvelle);
                }
                else
                {
                    _tontine.Nom = txtNom.Text;
                    _tontine.Montant = montant;
                    _tontine.Frequence = cboFrequence.SelectedItem?.ToString() ?? "Mensuelle";
                    _tontine.DateDebut = dtpDebut.Value;
                    _tontine.DateFin = dtpFin.Value;
                    _tontineService.ModifierTontine(_tontine);
                }

                MessageBox.Show("✅ Tontine sauvegardée avec succès !", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erreur : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                Size = new Size(300, 18)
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