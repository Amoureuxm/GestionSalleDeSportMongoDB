using Gestion_Salle_Sport.utils;
using Gestion_Salle_Sport.controller;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gestion_Salle_Sport.view.dialogs
{
    public partial class LoginPage : Page
    {
        private readonly List<string> _roles = new() { "Admin", "Abonné", "Visiteur" };

        public LoginPage()
        {
            InitializeComponent();
            PopulateRoles();
            LoadRememberedCredentials();
            // initialiser placeholder visibility pour le PasswordBox
            UpdatePasswordPlaceholder();
        }

        private void PopulateRoles()
        {
            var candidates = new (string table, string column)[]
            {
                ("roles", "role_name"),
                ("roles", "name"),
                ("role", "role_name"),
                ("role", "name")
            };

            foreach (var (table, column) in candidates)
            {
                try
                {
                    cmbRole.Items.Clear();
                    ClsGlossaire.GetInstance().loadCombo(table, column, cmbRole);
                    if (cmbRole.Items.Count > 0)
                    {
                        cmbRole.SelectedIndex = 0;
                        return;
                    }
                }
                catch
                {
                    // ignorer et essayer la prochaine candidate
                }
            }

            cmbRole.ItemsSource = _roles;
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
        }

        private void LoadRememberedCredentials()
        {
            var prefs = PreferencesStore.Load();
            if (prefs is not null && prefs.Remember)
            {
                txtUsername.Text = prefs.Username ?? string.Empty;
                if (!string.IsNullOrEmpty(prefs.Role))
                {
                    var existing = cmbRole.Items.Cast<object?>().FirstOrDefault(i => (i?.ToString() ?? "") == prefs.Role);
                    if (existing != null)
                        cmbRole.SelectedItem = existing;
                    else if (_roles.Contains(prefs.Role))
                        cmbRole.SelectedItem = prefs.Role;
                }
                chkRemember.IsChecked = true;
            }
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var username = txtUsername?.Text ?? string.Empty;
                var password = pwdBox?.Password ?? string.Empty;
                var role = cmbRole?.SelectedItem?.ToString() ?? string.Empty;
                var remember = chkRemember?.IsChecked == true;

            /*    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Veuillez saisir nom d'utilisateur et mot de passe.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Appel au backend de façon non bloquante
                AuthenticationResult? auth = null;
                try
                {
                    auth = await System.Threading.Tasks.Task.Run(() =>
                        ClsGlossaire.GetInstance().AuthenticateUser(username, password, role));
                }
                catch (Exception exAuth)
                {
                    LogError("AuthenticateUser failed", exAuth);
                    MessageBox.Show("Erreur pendant l'authentification. Vérifiez la configuration.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Debug.WriteLine($"Login attempt user='{username}' role='{role}' auth.Success={auth?.Success} auth.Message='{auth?.Message}'");

                if (auth == null || !auth.Success)
                {
                    MessageBox.Show($"Échec connexion : {auth?.Message ?? "Erreur inconnue"}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Persister si demandé
                if (remember)
                {
                    var prefs = new UserPreferences { Remember = true, Username = username, Role = role };
                    PreferencesStore.Save(prefs);
                }
                else
                {
                    PreferencesStore.Delete();
                }
            */
                // Ouvrir MainWindow en try/catch et journaliser toute exception
                try
                {
                    MainWindow main;
                    if (Application.Current?.MainWindow is MainWindow existingMain)
                    {
                        main = existingMain;
                    }
                    else
                    {
                        main = new MainWindow();
                        var app = Application.Current;
                        if (app != null) app.MainWindow = main;
                    }

                    //main.SetAuthenticatedUser(auth);

                    if (!main.IsVisible) main.Show(); else main.Activate();

                    // Sélectionne le premier onglet activé
                    try
                    {
                        var firstEnabled = main.tabControlMain.Items.OfType<TabItem>().FirstOrDefault(t => t.IsEnabled);
                        if (firstEnabled != null) main.tabControlMain.SelectedItem = firstEnabled;
                    }
                    catch { /* ignore */ }

                    // Ferme la fenêtre de connexion (host)
                    var hostWindow = Window.GetWindow(this);
                    if (hostWindow != null && hostWindow != main)
                    {
                        hostWindow.Close();
                    }
                }
                catch (Exception exShow)
                {
                    LogError("Ouverture MainWindow failed", exShow);
                    MessageBox.Show("Erreur lors de l'ouverture de la fenêtre principale. Voir log.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                LogError("BtnLogin_Click unexpected", ex);
                MessageBox.Show("Erreur inattendue. Voir log.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void pwdBox_PasswordChanged(object sender, RoutedEventArgs e) => UpdatePasswordPlaceholder();

        private void UpdatePasswordPlaceholder()
        {
            if (pwdBox == null || pwdPlaceholder == null) return;
            pwdPlaceholder.Visibility = string.IsNullOrEmpty(pwdBox.Password) ? Visibility.Visible : Visibility.Collapsed;
        }

        // Petit helper local pour log simple dans %AppData%\Gestion_Salle_Sport\error.log
        private static void LogError(string message, Exception ex)
        {
            try
            {
                var folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Gestion_Salle_Sport");
                if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);
                var path = System.IO.Path.Combine(folder, "error.log");
                var text = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}{ex}{Environment.NewLine}";
                System.IO.File.AppendAllText(path, text);
            }
            catch { /* ne pas planté l'UI si le logging échoue */ }
        }
    }
}
