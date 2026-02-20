using System.Collections.Generic;
using System.Linq;

namespace Gestion_Salle_Sport.utils
{
    public static class Authorization
    {
        // Règles par Tag d'onglet (utilisez les Tag définis dans MainWindow.xaml)
        public static readonly Dictionary<string, string[]> AllowedRolesForTab = new()
        {
            { "dashboard", new[] { "Admin", "Abonné" } },
            { "abonne",    new[] { "Admin", "Abonné" } },
            { "abonnement",new[] { "Admin" } },
            { "facture",   new[] { "Admin", "Abonné" } },
            { "paiement",  new[] { "Admin" } }
        };

        // Règles par Name de Button (si absent -> autorisé pour tous)
        public static readonly Dictionary<string, string[]> AllowedRolesForButton = new()
        {
            { "BtnParametres", new[] { "Admin" } },
            { "BtnRapports",   new[] { "Admin", "Abonné" } },
            { "BtnCreerFacture", new[] { "Admin" } },
            { "BtnPayerFacture", new[] { "Admin", "Abonné" } },
            // Ajoutez d'autres mappings si vous souhaitez verrouiller des boutons précis
        };

        public static bool IsRoleAllowedForTab(string role, string tabTag)
        {
            if (string.IsNullOrWhiteSpace(tabTag)) return true;
            if (!AllowedRolesForTab.TryGetValue(tabTag.ToLowerInvariant(), out var roles)) return true;
            return roles.Contains(role);
        }

        public static bool IsRoleAllowedForButton(string role, string buttonName)
        {
            if (string.IsNullOrWhiteSpace(buttonName)) return true;
            if (!AllowedRolesForButton.TryGetValue(buttonName, out var roles)) return true;
            return roles.Contains(role);
        }
    }
}