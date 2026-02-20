using Gestion_Salle_Sport.controller;
using Gestion_Salle_Sport.models;
using Gestion_Salle_Sport.view.dialogs;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;

namespace Gestion_Salle_Sport
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Gestion_Salle_Sport_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (logo != null) logo.Text = "PHIL FITNESS";

                var count = 0;
                try
                {
                    count = ClsGlossaire.GetInstance()?.GetCountOf("abonnes") ?? 0;
                }
                catch
                {
                    count = 0;
                }

                if (txtNbrAbonne != null) txtNbrAbonne.Text = txtNbrAbonne.Text + count.ToString();

                // Gestionnaire unique pour les 13 boutons du dashboard — vérifier tabControlMain non null
                if (tabControlMain?.Items != null)
                {
                    foreach (var item in tabControlMain.Items)
                    {
                        if (item is TabItem tabItem && tabItem.Header is Button button)
                        {
                            button.Click -= DashboardButton_Click;
                            button.Click += DashboardButton_Click;
                        }
                    }
                }

                // Attache le bouton Parametres pour ouvrir la fenêtre de gestion des utilisateurs
                try
                {
                    var btnParam = this.FindName("BtnParametres") as Button;
                    if (btnParam != null)
                    {
                        btnParam.Click -= BtnParametres_Click;
                        btnParam.Click += BtnParametres_Click;
                    }
                }
                catch { }
            }
            catch
            {
                // évitez de faire remonter des exceptions non gérées lors du chargement UI
            }
        }

        private void TableauPrincipal_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TableauPrincipal == null) return;

            try
            {
                // Sécurité : SelectedItem peut être null ou non DataRowView
                if (TableauPrincipal.SelectedItem == null) return;

                var row = TableauPrincipal.SelectedItem as System.Data.DataRowView;
                if (row == null) return;

                // Determine active table (utilise tabControlMain si RightTabControl nul)
                var selectedTab = RightTabControl?.SelectedItem as TabItem ?? tabControlMain?.SelectedItem as TabItem;
                var table = selectedTab?.Tag as string ?? "abonnes";

                switch (table)
                {
                    case "Abonnes":
                        IdAbonne.Text = row.Row.Table.Columns.Contains("_id") ? row["_id"].ToString() : string.Empty;
                        NomAbonne.Text = row.Row.Table.Columns.Contains("Nom") ? row["Nom"].ToString() : string.Empty;
                        PrenomAbonne.Text = row.Row.Table.Columns.Contains("Prenom") ? row["Prenom"].ToString() : string.Empty;
                        PhoneAbonne.Text = row["Phone"].ToString();
                        EmailAbonne.Text = row["Email"].ToString();
                        AbonnementAbonne.Text = row.Row.Table.Columns.Contains("Abonnement") ? row["Abonnement"].ToString() : string.Empty;
                        break;

                    case "abonnement":
                        IdAbonnement.Text = row.Row.Table.Columns.Contains("_id") ? row["_id"].ToString() : string.Empty;
                        typeAbonnement.Text = row.Row.Table.Columns.Contains("type_abonnement") ? row["type_abonnement"].ToString() : string.Empty;
                        dureeAbonnement.Text = row.Row.Table.Columns.Contains("duree_mois") ? row["duree_mois"].ToString() : string.Empty;
                        prixMensuelAbonnement.Text = row.Row.Table.Columns.Contains("prix_mensuel") ? row["prix_mensuel"].ToString() : string.Empty;
                        break;

                    case "facture":
                        idFacture.Text = row.Row.Table.Columns.Contains("_id") ? row["_id"].ToString() : string.Empty;
                        montantFacture.Text = row.Row.Table.Columns.Contains("Montant") ? row["montant"].ToString() : string.Empty;
                        statutFacture.Text = row.Row.Table.Columns.Contains("Statut") ? row["statut"].ToString() : string.Empty;
                        id_abonneFacture.Text = row["ID Abonné"].ToString();
                        break;

                    case "paiement":
                        IdPaiement.Text = row.Row.Table.Columns.Contains("_id") ? row["_id"].ToString() : string.Empty;
                        id_facturePaiement.Text = row.Row.Table.Columns.Contains("ID facture") ? row["ID facture"].ToString() : string.Empty;
                        modePaiement.Text = row.Row.Table.Columns.Contains("Mode Paiement") ? row["Mode Paiement"].ToString() : string.Empty;
                        montantPaiement.Text = row.Row.Table.Columns.Contains("Montant") ? row["Montant"].ToString() : string.Empty;
                        break;
                }
            }
            catch
            {
                // ignore errors while parsing selection
            }
        }

        private TabControl RightTabControl => this.tabControlMain as TabControl;

        private void SaveAbonne_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomAbonne?.Text) ||
                string.IsNullOrWhiteSpace(PhoneAbonne?.Text) ||
                string.IsNullOrWhiteSpace(AbonnementAbonne?.Text))
            {
                MessageBox.Show("ID, Nom et Abonnement sont requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            try
            {
                var abonne = new Abonne
                {
                    Nom = NomAbonne.Text,
                    Prenom = PrenomAbonne.Text,
                    Phone = PhoneAbonne?.Text ?? string.Empty,
                    Email = EmailAbonne?.Text ?? string.Empty,
                    Abonnement = AbonnementAbonne.Text != null && int.TryParse(AbonnementAbonne.Text, out var a) ? a : 0
                };

                MongoRepository.SaveAbonne(abonne);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
                SafeLoadDataGrid("Abonnes");
        }

        private void UpdateAbonne_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdAbonne?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            try
            {
                var abonne = new Abonne
                {
                    Nom = NomAbonne?.Text ?? string.Empty,
                    Prenom = PrenomAbonne?.Text ?? string.Empty,
                    Phone = PhoneAbonne?.Text ?? string.Empty,
                    Email = EmailAbonne?.Text ?? string.Empty,
                    Abonnement = int.TryParse(AbonnementAbonne?.Text, out var a) ? a : 0
                };
                MongoRepository.UpdateAbonneByObjectId(IdAbonne.Text, abonne);
                SafeLoadDataGrid("Abonnes");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }

        private void ModifyAbonne_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdAbonne?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            
            try
            {
                var abonne = new Abonne
                {
                    Nom = NomAbonne?.Text ?? string.Empty,
                    Prenom = PrenomAbonne?.Text ?? string.Empty,
                    Phone = PhoneAbonne?.Text ?? string.Empty,
                    Email = EmailAbonne?.Text ?? string.Empty,
                    Abonnement = int.TryParse(AbonnementAbonne?.Text, out var a) ? a : 0
                };
                MongoRepository.UpdateAbonneByObjectId(IdAbonne.Text, abonne);
                SafeLoadDataGrid("Abonnes");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }
        private void deteleAbonne_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdAbonne?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            MongoRepository.Delete(IdAbonne.Text, "Abonnes");
            SafeLoadDataGrid("Abonnes");
        }

        private void SaveAbonnement_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(typeAbonnement?.Text) ||
                !int.TryParse(dureeAbonnement?.Text, out var dureeParsed) ||
                !decimal.TryParse(prixMensuelAbonnement?.Text, out var prixParsed))
            {
                MessageBox.Show("Veuillez fournir des valeurs valides pour l'abonnement.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var abonnement = new Abonnement
                {
                    Type_abonnement = typeAbonnement.Text,
                    Duree_mois = dureeParsed,
                    Prix_mensuel = prixParsed
                };

                MongoRepository.SaveAbonnement(abonnement);
                SafeLoadDataGrid("abonnement");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }

        private void UpdateAbonnement_Click(object sender, RoutedEventArgs e) {
            Abonnement abonnement = new Abonnement
            {
                Id = int.TryParse(IdAbonnement?.Text, out var id) ? id : 0,
                Type_abonnement = typeAbonnement?.Text ?? string.Empty,
                Duree_mois = int.TryParse(dureeAbonnement?.Text, out var duree) ? duree : 0,
                Prix_mensuel = decimal.TryParse(prixMensuelAbonnement?.Text, out var prix) ? prix : 0
            };
            if (string.IsNullOrWhiteSpace(IdAbonnement?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            MongoRepository.UpdateAbonnementByObjectId(IdAbonnement.Text, abonnement);
            SafeLoadDataGrid("abonnement");
        }
        private void ModifyAbonnement_Click(object sender, RoutedEventArgs e)
        {
            Abonnement abonnement = new Abonnement
            {
                Id = int.TryParse(IdAbonnement?.Text, out var id) ? id : 0,
                Type_abonnement = typeAbonnement?.Text ?? string.Empty,
                Duree_mois = int.TryParse(dureeAbonnement?.Text, out var duree) ? duree : 0,
                Prix_mensuel = decimal.TryParse(prixMensuelAbonnement?.Text, out var prix) ? prix : 0
            };
            if (string.IsNullOrWhiteSpace(IdAbonnement?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            MongoRepository.UpdateAbonnementByObjectId(IdAbonnement.Text, abonnement);
            SafeLoadDataGrid("abonnement");
        }

        private void deteleAbonnement_Click(object sender, RoutedEventArgs e)
        {
            MongoRepository.Delete(IdAbonnement?.Text ?? string.Empty, "abonnement");
            SafeLoadDataGrid("abonnement");
        }

        private void SaveFacture_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(id_abonneFacture?.Text, out var idAbonneParsed) ||
                !decimal.TryParse(montantFacture?.Text, out var montantParsed))
            {
                MessageBox.Show("Veuillez fournir des valeurs valides pour la facture.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var facture = new Facture
                {
                    Id_abonne = idAbonneParsed,
                    Montant = montantParsed,
                    Statut = statutFacture?.Text ?? string.Empty
                };
                MongoRepository.SaveFacture(facture);
                SafeLoadDataGrid("facture");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }

        private void UpdateFacture_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idFacture?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            
            try
            {
                var facture = new Facture
                {
                    Id_abonne = int.TryParse(id_abonneFacture?.Text, out var idAbonne) ? idAbonne : 0,
                    Montant = decimal.TryParse(montantFacture?.Text, out var montant) ? montant : 0,
                    Statut = statutFacture?.Text ?? string.Empty
                };
                MongoRepository.UpdateFactureByObjectId(idFacture.Text, facture);
                SafeLoadDataGrid("facture");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }
        private void ModifyFacture_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idFacture?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            
            try
            {
                var facture = new Facture
                {
                    Id_abonne = int.TryParse(id_abonneFacture?.Text, out var idAbonne) ? idAbonne : 0,
                    Montant = decimal.TryParse(montantFacture?.Text, out var montant) ? montant : 0,
                    Statut = statutFacture?.Text ?? string.Empty
                };
                MongoRepository.UpdateFactureByObjectId(idFacture.Text, facture);
                SafeLoadDataGrid("facture");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }

        private void deteleFacture_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idFacture?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            MongoRepository.Delete(idFacture.Text, "facture");
            SafeLoadDataGrid("facture");
        }

        private void SavePaiement_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(id_facturePaiement?.Text, out var idFactParsed) ||
                !decimal.TryParse(montantPaiement?.Text, out var montantParsed))
            {
                MessageBox.Show("Veuillez fournir des valeurs valides pour le paiement.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var paiement = new Paiement
                {
                    Id_facture = idFactParsed,
                    Montant = montantParsed,
                    Mode_paiement = modePaiement?.Text ?? string.Empty
                };
                MongoRepository.SavePaiement(paiement);
                SafeLoadDataGrid("paiement");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }

        private void UpdatePaiement_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdPaiement?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            
            try
            {
                var paiement = new Paiement
                {
                    Id_facture = int.TryParse(id_facturePaiement?.Text, out var idFact) ? idFact : 0,
                    Montant = decimal.TryParse(montantPaiement?.Text, out var montant) ? montant : 0,
                    Mode_paiement = modePaiement?.Text ?? string.Empty
                };
                MongoRepository.UpdatePaiementByObjectId(IdPaiement.Text, paiement);
                SafeLoadDataGrid("paiement");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }
        private void ModifyPaiement_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdPaiement?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            
            try
            {
                var paiement = new Paiement
                {
                    Id_facture = int.TryParse(id_facturePaiement?.Text, out var idFact) ? idFact : 0,
                    Montant = decimal.TryParse(montantPaiement?.Text, out var montant) ? montant : 0,
                    Mode_paiement = modePaiement?.Text ?? string.Empty
                };
                MongoRepository.UpdatePaiementByObjectId(IdPaiement.Text, paiement);
                SafeLoadDataGrid("paiement");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OKCancel);
            }
        }

        private void detelePaiement_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdPaiement?.Text)) { MessageBox.Show("ID requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            MongoRepository.Delete(IdPaiement.Text, "paiement");
            SafeLoadDataGrid("paiement");
        }

        private void Recherche_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!this.IsLoaded) return;
            if (TableauPrincipal == null) return;

            var searchText = Recherche?.Text ?? string.Empty;

            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    SafeLoadDataGrid("Abonnes");
                }
                else
                {
                    ClsGlossaire.GetInstance()?.Recherche("abonnes", searchText, "nom", TableauPrincipal);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OKCancel);
            }
        }

        private void tabControlMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (!this.IsLoaded) return;
                if (e == null || e.AddedItems == null || e.AddedItems.Count == 0) return;
                var tab = e.AddedItems[0] as TabItem;
                if (tab == null) return;

                var table = tab.Tag as string;
                if (string.IsNullOrEmpty(table)) return;
                if (TableauPrincipal == null) return;

                MongoRepository.LoadDataGrid(table, TableauPrincipal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OKCancel);
            }
        }

        //GESTION BUTTONS DASHBOARD
        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button b) return;
            if (TableauPrincipal == null)
            {
                MessageBox.Show("TableauPrincipal indisponible.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string identifier = b.Name ?? b.Content?.ToString() ?? "DashboardButton";

            switch (identifier)
            {
                case "BtnIdAbonnes":
                    SafeLoadDataGrid("Abonnes");
                    break;
                case "BtnAbonnes":
                    SafeLoadDataGrid("Abonnes");
                    break;
                case "BtnAbonnesStandard":
                    SafeLoadDataGrid("Abonnes");
                    break;
                case "BtnAbonnesVIP":
                    SafeLoadDataGrid("Abonnes");
                    break;
                case "BtnVVIP":
                    SafeLoadDataGrid("Abonnes");
                    break;
                case "BtnFacturePayee":
                    SafeLoadDataGrid("facture");
                    break;
                case "BtnFactureAttente":
                    SafeLoadDataGrid("facture");
                    break;
                case "BtnAbonneFactureAnnulee":
                    SafeLoadDataGrid("facture");
                    break;
                case "BtnCreerFacture":
                    MessageBox.Show("Ouvrir la création de facture...", "Créer Facture");
                    break;
                case "BtnPayerFacture":
                    MessageBox.Show("Ouvrir le paiement de facture...", "Payer Facture");
                    break;
                case "BtnListeFactures":
                    SafeLoadDataGrid("Abonnes");
                    break;
                case "BtnFacturesPayee":
                    MessageBox.Show("Ouvrir le paiement de facture...", "Payer Facture");
                    break;
                case "BtnFacturesAttente":
                    MessageBox.Show("Ouvrir le paiement de facture...", "Payer Facture");
                    break;
                case "BtnFacturesAnnulee":
                    MessageBox.Show("Ouvrir le paiement de facture...", "Payer Facture");
                    break;
                case "BtnNombreAbonne":
                    MessageBox.Show("Ouvrir le paiement de facture...", "Payer Facture");
                    break;
                case "BtnCreerPaiement":
                case "BtnListePaiements":
                    SafeLoadDataGrid("paiement");
                    break;
                case "BtnAbonnements":
                case "BtnNouveauxAbonnements":
                    MessageBox.Show("Ouvrir le paiement de facture...", "Payer Facture");
                    break;
                case "BtnRapports":
                    MessageBox.Show("Ouvrir la page Rapports...", "Rapports");
                    break;
                case "BtnParametres":
                    //MessageBox.Show("Ouvrir les paramètres...", "Paramètres");
                    break;
                default:
                    MessageBox.Show("Button inexistant");
                    break;
            }
        }

        private void BtnParametres_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new UserManagementWindow { Owner = this };
            wnd.ShowDialog();
        }

        private void OpenLogin_Click(object sender, RoutedEventArgs e)
        {
            // Crée la page de login en mode édition (modification des identifiants)
            var loginPage = new LoginPage();

            // Fenêtre hôte légère pour afficher la Page
            var host = new Window
            {
                Title = "Modifier identifiants",
                Content = loginPage,
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow,
                ShowInTaskbar = false
            };

            host.Show();
        }

        // Helper utilitaire pour charger une table si la DataGrid est disponible
        private void SafeLoadDataGrid(string table)
        {
            if (TableauPrincipal == null) return;
            MongoRepository.LoadDataGrid(table, TableauPrincipal);
        }
    }

}