using GabTontine.BLL;
using GabTontine.DAL;
using GabTontine.Models;

namespace GabTontine.UI
{
    public partial class FormMembre : Form
    {
        private readonly GabTontineContext _context;
        private readonly MembreService _membreService;
        private readonly Membre? _membre;
        private readonly List<Tontine> _tontines;

        private TextBox txtNom = new();
        private TextBox txtPrenom = new();
        private TextBox txtTelephone = new();
        private TextBox txtEmail = new();
        private TextBox txtAdresse = new();
        private ComboBox cboTontine = new();
        private ComboBox cboStatut = new();
        private Label lblErreur = new();

        private readonly int _tontineId;

        public FormMembre(GabTontineContext context, Membre? membre = null, int tontineId = 0)
        {
            InitializeComponent();
            _context = context;
            _membreService = new MembreService(context);
            _membre = membre;
            _tontineId = tontineId;
            _tontines = new TontineService(context).GetToutesLesTontines();
            ConfigurerUI();
            if (_membre != null) ChargerDonnees();
        }

        private void ConfigurerUI()
        {
            this.Text = _membre == null ? "Nouveau membre" : "Modifier le membre";
            this.Size = new Size(500, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(244, 246, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var panel = new Panel
            {
                Size = new Size(460, 500),
                Location = new Point(20, 20),
                BackColor = Color.White
            };
            this.Controls.Add(panel);

            // Titre
            var lblTitre = new Label
            {
                Text = _membre == null ? "➕ Nouveau membre" : "✏️ Modifier le membre",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 95, 163),
                Location = new Point(20, 20),
                Size = new Size(420, 28)
            };
            panel.Controls.Add(lblTitre);

            // Séparateur
            var sep = new Panel
            {
                Size = new Size(460, 1),
                Location = new Point(0, 58),
                BackColor = Color.FromArgb(217, 226, 240)
            };
            panel.Controls.Add(sep);

            // Nom et Prénom
            AjouterLabel(panel, "Nom *", 20, 70);
            txtNom = AjouterTextBox(panel, 20, 92, 190);

            AjouterLabel(panel, "Prénom *", 240, 70);
            txtPrenom = AjouterTextBox(panel, 240, 92, 200);

            // Téléphone
            AjouterLabel(panel, "Téléphone *", 20, 130);
            txtTelephone = AjouterTextBox(panel, 20, 152, 190);
            txtTelephone.Text = "+241 ";

            // Email
            AjouterLabel(panel, "Email", 240, 130);
            txtEmail = AjouterTextBox(panel, 240, 152, 200);

            // Adresse
            AjouterLabel(panel, "Adresse", 20, 190);
            txtAdresse = AjouterTextBox(panel, 20, 212, 420);

            // Tontine
            AjouterLabel(panel, "Tontine *", 20, 250);
            cboTontine = new ComboBox
            {
                Location = new Point(20, 272),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var t in _tontines)
                cboTontine.Items.Add(t.Nom);
            if (cboTontine.Items.Count > 0)
                cboTontine.SelectedIndex = 0;
            panel.Controls.Add(cboTontine);

            // Statut
            AjouterLabel(panel, "Statut *", 240, 250);
            cboStatut = new ComboBox
            {
                Location = new Point(240, 272),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboStatut.Items.AddRange(new[] { "Actif", "Suspendu", "Inactif" });
            cboStatut.SelectedIndex = 0;
            panel.Controls.Add(cboStatut);

            // Erreur
            lblErreur = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(20, 320),
                Size = new Size(420, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(lblErreur);

            // Boutons
            var btnAnnuler = new Button
            {
                Text = "Annuler",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 450),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAnnuler.Click += (s, e) => this.Close();
            panel.Controls.Add(btnAnnuler);

            var btnSauver = new Button
            {
                Text = _membre == null ? "✓ Ajouter" : "✓ Modifier",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(320, 450),
                Size = new Size(120, 35),
                Cursor = Cursors.Hand
            };
            btnSauver.FlatAppearance.BorderSize = 0;
            btnSauver.Click += Sauvegarder;
            panel.Controls.Add(btnSauver);
        }

        private void ChargerDonnees()
        {
            if (_membre == null) return;
            txtNom.Text = _membre.Nom;
            txtPrenom.Text = _membre.Prenom;
            txtTelephone.Text = _membre.Telephone;
            txtEmail.Text = _membre.Email;
            txtAdresse.Text = _membre.Adresse;
            cboStatut.SelectedItem = _membre.Statut;

            var tontine = _tontines.FirstOrDefault(t => t.Id == _membre.TontineId);
            if (tontine != null)
                cboTontine.SelectedItem = tontine.Nom;
        }

        private void Sauvegarder(object? sender, EventArgs e)
        {
            lblErreur.Text = "";

            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                lblErreur.Text = "❌ Veuillez remplir tous les champs obligatoires.";
                return;
            }

            if (cboTontine.SelectedIndex < 0)
            {
                lblErreur.Text = "❌ Veuillez sélectionner une tontine.";
                return;
            }

            try
            {
                var tontineSelectionnee = _tontines[cboTontine.SelectedIndex];

                if (_membre == null)
                {
                    var nouveau = new Membre
                    {
                        Nom = txtNom.Text.Trim(),
                        Prenom = txtPrenom.Text.Trim(),
                        Telephone = txtTelephone.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Adresse = txtAdresse.Text.Trim(),
                        TontineId = _tontineId > 0 ? _tontineId : tontineSelectionnee.Id,
                        Statut = cboStatut.SelectedItem?.ToString() ?? "Actif",
                        DateAdhesion = DateTime.Now
                    };
                    _membreService.AjouterMembre(nouveau);
                }
                else
                {
                    _membre.Nom = txtNom.Text.Trim();
                    _membre.Prenom = txtPrenom.Text.Trim();
                    _membre.Telephone = txtTelephone.Text.Trim();
                    _membre.Email = txtEmail.Text.Trim();
                    _membre.Adresse = txtAdresse.Text.Trim();
                    _membre.TontineId = tontineSelectionnee.Id;
                    _membre.Statut = cboStatut.SelectedItem?.ToString() ?? "Actif";
                    _membreService.ModifierMembre(_membre);
                }

                MessageBox.Show(
                    "✅ Membre sauvegardé avec succès !",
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