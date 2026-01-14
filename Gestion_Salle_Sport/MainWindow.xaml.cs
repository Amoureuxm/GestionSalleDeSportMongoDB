using Gestion_Salle_Sport.controller;
using Gestion_Salle_Sport.models;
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
                ClsGlossaire.GetInstance().LoadDataGrid("abonne", TableauPrincipal);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TableauPrincipal_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.TableauPrincipal.SelectAll();
            try
            {
                if (TableauPrincipal.SelectedItem == null) return;

                var row = TableauPrincipal.SelectedItem as System.Data.DataRowView;
                if (row == null) return;

                // Determine active table
                var selectedTab = RightTabControl?.SelectedItem as TabItem;
                var table = selectedTab?.Tag as string ?? "clients";

                switch (table)
                {
                    case "abonnes":
                        IdAbonne.Text = row["id"].ToString();
                        NomAbonne.Text = row["nom"].ToString();
                        PrenomAbonne.Text = row["nom"].ToString();
                        // phone/email may be absent — check columns
                        if (row.DataView.Table.Columns.Contains("phone")) txtClientPhone.Text = row["phone"].ToString();
                        if (row.DataView.Table.Columns.Contains("email")) txtClientEmail.Text = row["email"].ToString();
                        break;
/*
                    case "produits":
                        txtProduitId.Text = row["id"].ToString();
                        if (row.DataView.Table.Columns.Contains("designation")) txtProduitDesignation.Text = row["designation"].ToString();
                        if (row.DataView.Table.Columns.Contains("description")) txtProduitDescription.Text = row["description"].ToString();
                        if (row.DataView.Table.Columns.Contains("prix")) txtProduitPrix.Text = row["prix"].ToString();
                        if (row.DataView.Table.Columns.Contains("fournisseur")) txtProduitFournisseur.Text = row["fournisseur"].ToString();
                        break;

                    case "fournisseurs":
                        txtFournId.Text = row["id"].ToString();
                        if (row.DataView.Table.Columns.Contains("nom")) txtFournNom.Text = row["nom"].ToString();
                        if (row.DataView.Table.Columns.Contains("email")) txtFournEmail.Text = row["email"].ToString();
                        if (row.DataView.Table.Columns.Contains("phone")) txtFournPhone.Text = row["phone"].ToString();
                        if (row.DataView.Table.Columns.Contains("country")) txtFournCountry.Text = row["country"].ToString();
                        break;

                    case "stocks":
                        txtFournId.Text = row["id"].ToString();
                        if (row.DataView.Table.Columns.Contains("id")) txtStockId.Text = row["id"].ToString();
                        if (row.DataView.Table.Columns.Contains("produit")) txtStockProduit.Text = row["produit"].ToString();
                        if (row.DataView.Table.Columns.Contains("quantite")) txtStockQuantite.Text = row["quantite"].ToString();
                        break;

                    case "ventes":
                        txtVenteId.Text = row["id"].ToString();
                        if (row.DataView.Table.Columns.Contains("client")) txtVenteClient.Text = row["client"].ToString();
                        if (row.DataView.Table.Columns.Contains("produit")) txtVenteProduit.Text = row["produit"].ToString();
                        if (row.DataView.Table.Columns.Contains("quantite")) txtVenteQuantite.Text = row["quantite"].ToString();
                        break;*/
                }
            }
            catch (Exception ex)
            {
                // ignore selection parsing errors
            }
            
        }

            private TabControl RightTabControl
            {
                get
                {
                    // Remplacez "RightTabControl" par le nom réel du TabControl dans votre XAML.
                    // Par exemple, si votre TabControl a x:Name="RightTabControl", utilisez :
                    // return this.RightTabControl;
                    // Sinon, remplacez "RightTabControl" par le nom correct.
                    return this.FindName("tabControlMain") as TabControl;
                }
            }

        private void SaveAbonne_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Abonne abonne = new Abonne
                {
                    Id = int.Parse(IdAbonne.Text),
                    Nom = NomAbonne.Text,
                    Prenom = PrenomAbonne.Text,
                    Phone = PhoneAbonne.Text,
                    Email = EmailAbonne.Text
                };

                ClsGlossaire.GetInstance().SaveAbonne(abonne);
                ClsGlossaire.GetInstance().LoadDataGrid("abonne", TableauPrincipal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Erreur",MessageBoxButton.OKCancel);
            }

        }

        private void tabControlMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}