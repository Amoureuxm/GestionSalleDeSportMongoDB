using Gestion_Salle_Sport.controller;
using Gestion_Salle_Sport.models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Gestion_Salle_Sport.view.dialogs
{
    public partial class UserManagementWindow : Window
    {
        private readonly string[] _roles = new[] { "Admin", "Abonné", "Visiteur" };

        public UserManagementWindow()
        {
            InitializeComponent();
            cmbRole.ItemsSource = _roles;
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                ClsGlossaire.GetInstance().LoadUsersGrid(dgUsers);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var nom = txtNom.Text?.Trim() ?? string.Empty;
                var pass = pwdPasscode.Password ?? string.Empty;
                var role = cmbRole.SelectedItem?.ToString() ?? string.Empty;

                if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Nom et passcode requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var hash = ClsGlossaire.ComputeSha256Hex(pass);

                var newId = ClsGlossaire.GetInstance().SaveUser(nom, hash, role);

                MessageBox.Show($"Utilisateur ajouté. _id = {newId}", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                txtNom.Clear();
                pwdPasscode.Clear();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem == null) return;

            var row = dgUsers.SelectedItem as System.Data.DataRowView;
            if (row == null) return;

            // Récupère _id (colonne générée par MongoRepository)
            var idVal = row.Row.Table.Columns.Contains("_id") ? row["_id"]?.ToString() : null;
            if (string.IsNullOrWhiteSpace(idVal))
            {
                MessageBox.Show("Impossible de déterminer l'identifiant de l'utilisateur sélectionné.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show($"Supprimer l'utilisateur _id={idVal} ?", "Confirmer", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    MongoRepository.Delete(idVal, "abonnement");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadUsers();
    }
}