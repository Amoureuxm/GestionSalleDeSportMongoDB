using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using Gestion_Salle_Sport.utils;

namespace Gestion_Salle_Sport
{
    public partial class MainWindow
    {
        // Stocke l'utilisateur courant et le token
        public string? CurrentUserName { get; private set; }
        public string? CurrentUserRole { get; private set; }
        public string? CurrentUserToken { get; private set; }

        // Appelé après authentification pour appliquer les droits UI
        public void ApplyRole(string role)
        {
            if (string.IsNullOrEmpty(role)) return;

            foreach (var item in tabControlMain.Items.OfType<TabItem>())
            {
                var tag = (item.Tag?.ToString() ?? "").ToLowerInvariant();
                item.IsEnabled = Authorization.IsRoleAllowedForTab(role, tag);

                if (item.Content is DependencyObject root)
                {
                    foreach (var btn in FindVisualChildren<Button>(root))
                    {
                        btn.IsEnabled = Authorization.IsRoleAllowedForButton(role, btn.Name);
                    }
                }
            }
        }

        // Reçoit le résultat d'authentification, applique rôle, stocke token et lance animation d'ouverture
        public void SetAuthenticatedUser(AuthenticationResult auth)
        {
            if (auth == null || !auth.Success) return;

            CurrentUserName = auth.Username;
            CurrentUserRole = auth.Role;
            CurrentUserToken = auth.Token;

            // Applique les droits
            ApplyRole(auth.Role ?? string.Empty);

            // Affiche message de bienvenue non bloquant et animation
            ShowWelcomeAndAnimate(auth.Username, auth.Role);
        }

        private void ShowWelcomeAndAnimate(string? username, string? role)
        {
            // Message discret
            var welcome = $"Bienvenue {(username ?? "")} ({role ?? ""})";
            // Utiliser un contrôle existant ou MessageBox minimal non bloquant
            // Afficher Snackbar ou Toast si vous avez une lib UI ; ici MessageBox non modal via Dispatcher
            Dispatcher.InvokeAsync(() =>
            {
                // Animation d'apparition simple : fade-in + slide from top
                this.Opacity = 0;
                this.Show();
                var sb = new Storyboard();

                var fade = new DoubleAnimation(0, 1, new Duration(System.TimeSpan.FromMilliseconds(350)));
                Storyboard.SetTarget(fade, this);
                Storyboard.SetTargetProperty(fade, new PropertyPath("Opacity"));
                sb.Children.Add(fade);

                sb.Begin();

                // Affiche un petit message en overlay via StatusBar ou MessageBox temporaire
                // Ici : MessageBox.Show bloquant. Pour non bloquant, vous pouvez créer un overlay custom.
                // MessageBox.Show(welcome, "Bienvenue", MessageBoxButton.OK);

                // Si vous avez un TextBlock dans la fenêtre pour les notifications, mettez-le à jour ici.
            });
        }

        // Helper pour parcourir l'arbre visuel (utilisé pour trouver les Buttons)
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield break;

            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(depObj, i);
                if (child is T t) yield return t;
                foreach (var childOfChild in FindVisualChildren<T>(child))
                    yield return childOfChild;
            }
        }
    }
}