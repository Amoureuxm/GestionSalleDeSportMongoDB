using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using System.Text.RegularExpressions;
using Gestion_Salle_Sport.models;

namespace Gestion_Salle_Sport.controller
{
    class ClsGlossaire
    {
        SqlConnection connec;
        SqlCommand cmd;
        SqlDataAdapter dt;
        SqlDataReader dr;
        public static ClsGlossaire glos;

        //INSTANCIATION
        public static ClsGlossaire GetInstance()
        {
            if (glos == null)
                glos = new ClsGlossaire();
            return glos;
        }

        //LOADING DATA FROM DB
        public DataTable LoadData(string nomTable)
        {
            if (!connec.State.ToString().ToLower().Equals("open")) connec.Open();
            connec = new SqlConnection(SqlConnec.stringConnec);
            DataTable table = new DataTable();
            dt = new SqlDataAdapter($"SELECT * FROM {nomTable}", connec);
            dt.Fill(table);
            connec.Close();

            return table;
        }

        // Nouvelle surcharge pour remplir un WPF DataGrid
        public void LoadDataGrid(string nomTable,DataGrid grid)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));

            connec = new SqlConnection(SqlConnec.stringConnec);

            if (connec.State != ConnectionState.Open) connec.Open();

                DataTable table = new DataTable();
                using (var adapter = new SqlDataAdapter($"SELECT * FROM {nomTable}", connec))
                {
                    adapter.Fill(table);
                }

                // Assigne la DataView comme ItemsSource (thread-safe)
                if (grid.Dispatcher.CheckAccess())
                {
                    grid.ItemsSource = table.DefaultView;
                }
                else
                {
                    grid.Dispatcher.Invoke(() => grid.ItemsSource = table.DefaultView);
                }
                connec.Close();
        }


        //DELETE
        public void Delete(string nomTable, string nomChamp, string value)
        {
                connec.Open();
                cmd = new SqlCommand($"DELETE FROM {nomTable} WHERE {nomChamp}=@id", connec);
                cmd.Parameters.AddWithValue("@id", value);
                cmd.ExecuteNonQuery();
                connec.Close();
        }

        //ABONNEMENT

        //ENREIGISTRER
        public void SaveAbonnement(Abonnement ab)
        {
                connec.Open();
                cmd = new SqlCommand("INSERT INTO abonnement (type_abonnement,prix_mensuel,duree_mois) VALUES (@type_abonnement,@prix_mensuel,@duree_mois)", connec);
                cmd.Parameters.AddWithValue("@type_abonnement", ab.Type_abonnement);
                cmd.Parameters.AddWithValue("@prix_mensuel", ab.Prix_mensuel);
                cmd.Parameters.AddWithValue("@duree_mois", ab.Duree_mois);
                cmd.ExecuteNonQuery();
                connec.Close();
            }


        //UPDATE ABONNEMENT
        public void UpdateAbonnement(Abonnement ab)
        {
                connec.Open();
                cmd = new SqlCommand("UPDATE abonnement SET type_abonnement=@type_abonnement,prix_mensuel=@prix_mensuel,duree_mois=@prix_mensuel WHERE id=@id", connec);
                cmd.Parameters.AddWithValue("@id", ab.Id);
                cmd.Parameters.AddWithValue("@type_abonnement", ab.Type_abonnement);
                cmd.Parameters.AddWithValue("@prix_mensuel", ab.Prix_mensuel);
                cmd.Parameters.AddWithValue("@duree_mois", ab.Duree_mois);

            cmd.ExecuteNonQuery();
                connec.Close();
        }


        //ABONNES

        //ENREIGISTRER
        public void SaveAbonne(Abonne abonne)
        {
                connec.Open();
                cmd = new SqlCommand("INSERT INTO abonne (nom,prenom,email,phone) VALUES (@nom,@prenom,@email,@phone)", connec);
                cmd.Parameters.AddWithValue("@nom", abonne.Nom);
                cmd.Parameters.AddWithValue("@prenom", abonne.Prenom);
                cmd.Parameters.AddWithValue("@email", abonne.Email);
                cmd.Parameters.AddWithValue("@phone", abonne.Phone);
                cmd.ExecuteNonQuery();
                connec.Close();
        }


        //UPDATE abonne
        public void UpdateAbonne(Abonne abonne)
        {
                connec.Open();
                cmd = new SqlCommand("UPDATE abonnes SET nom=@designation,prenom=@description,email=@prix,phone=@facture WHERE id=@id", connec);
                cmd.Parameters.AddWithValue("@id", abonne.Id);
                cmd.Parameters.AddWithValue("@designation", abonne.Nom);
                cmd.Parameters.AddWithValue("@description", abonne.Prenom);
                cmd.Parameters.AddWithValue("@prix", abonne.Email);
                cmd.Parameters.AddWithValue("@facture", abonne.Phone);
                cmd.ExecuteNonQuery();
                connec.Close();
        }

        //Facture

        //ENREIGISTRER
        public void SaveFacture(Facture facture)
        {
                connec.Open();
                cmd = new SqlCommand("INSERT INTO facture (id_abonne,montant,statut) VALUES (@abonne,@facture,@montant,@statut)", connec);
                cmd.Parameters.AddWithValue("@abonne", facture.Id_abonne);
                cmd.Parameters.AddWithValue("@montant", facture.Montant);
                cmd.Parameters.AddWithValue("@statut", facture.Statut);
                cmd.ExecuteNonQuery();
                connec.Close();
            
        }


        //UPDATE Facture
        public void UpdateFacture(Facture facture)
        {
                connec.Open();
                cmd = new SqlCommand("UPDATE Facture SET id_abonne=@nom,montant=@phone,statut=@country WHERE id=@id", connec);
                cmd.Parameters.AddWithValue("@id", facture.Id);
                cmd.Parameters.AddWithValue("@nom", facture.Id_abonne);
                cmd.Parameters.AddWithValue("@phone", facture.Montant);
                cmd.Parameters.AddWithValue("@country", facture.Statut);
                cmd.ExecuteNonQuery();
                connec.Close();
        }


        //PAIEMENT

        //ENREIGISTRER
        public void SavePaiement(Paiement paiement)
        {
            try
            {
                connec.Open();
                cmd = new SqlCommand("INSERT INTO paiement (id_facture,montant,mode_paiement) VALUES (@id_facture,@montant,@mode_paiement)", connec);
                cmd.Parameters.AddWithValue("@id_facture", paiement.Id_facture);
                cmd.Parameters.AddWithValue("@montant", paiement.Montant);
                cmd.Parameters.AddWithValue("@mode_paiement", paiement.Mode_paiement);
                cmd.ExecuteNonQuery();
                connec.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //UPDATE PAIEMENT
        public void UpdatePaiement(Paiement paiement)
        {
                connec.Open();
                cmd = new SqlCommand("UPDATE paiement SET id_facture=@id_facture,montant=@montant,mode_paiement=@mode_paiement WHERE id=@id", connec);
                cmd.Parameters.AddWithValue("@id", paiement.Id);
                cmd.Parameters.AddWithValue("@id_facture", paiement.Id_facture);
                cmd.Parameters.AddWithValue("@montant", paiement.Montant);
                cmd.Parameters.AddWithValue("@mode_paiement", paiement.Mode_paiement);
                cmd.ExecuteNonQuery();
                cmd.ExecuteNonQuery();
                connec.Close();
            
        }


        //RAPPORT
        public DataSet get_Report_All(string nomTable)
        {
            var dst = new DataSet();
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand("SELECT * FROM " + nomTable, connection))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                connection.Open();
                adapter.Fill(dst, nomTable);
            }
            return dst;
        }


        //COMBO BOX LOADING (WPF)
        public void loadCombo(string nomTable, string nomchamp, ComboBox comb1)
        {
            if (comb1 == null) throw new ArgumentNullException(nameof(comb1));
            if (string.IsNullOrWhiteSpace(nomTable) || string.IsNullOrWhiteSpace(nomchamp)) return;

            var dtLocal = new DataTable();
            
                using (var connection = new SqlConnection(SqlConnec.stringConnec))
                using (var adapter = new SqlDataAdapter($"SELECT {nomchamp} FROM {nomTable}", connection))
                {
                    connection.Open();
                    adapter.Fill(dtLocal);
                }

                Action addItems = () =>
                {
                    comb1.Items.Clear();
                    foreach (DataRow row in dtLocal.Rows)
                    {
                        comb1.Items.Add(row[0]);
                    }
                };

                if (comb1.Dispatcher.CheckAccess())
                    addItems();
                else
                    comb1.Dispatcher.Invoke(addItems);
            }

        //COMBO BOX LOADING USING VIEWS

        public void loadView(string ViewName, ComboBox comb1)
        {
            if (!connec.State.ToString().ToLower().Equals("open")) connec.Open();
            DataTable table = new DataTable();
            dt = new SqlDataAdapter("SELECT * " + " FROM " + ViewName, connec);
            try
            {
                DataTable dt1 = new DataTable();
                dt.Fill(dt1);

                foreach (DataRow dr in dt1.Rows)
                {
                    comb1.Items.Add(dr[1]);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur" + ex.Message);
            }

            connec.Close();
        }

        public string getcode_Combo(string nomTable, string nomChampId, string nomChamp, string valeur)
        {
            string IdData = "";
            try
            {
                if (!connec.State.ToString().ToLower().Equals("open")) connec.Open();
                cmd = new SqlCommand("select " + nomChampId + " from " + nomTable + " where " + nomChamp + "=@a", connec);
                cmd.Parameters.AddWithValue("@a", valeur);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    IdData = dr[nomChampId].ToString();
                }
                cmd.Dispose();
                connec.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return IdData;
        }

        public void Recherche(string nomTable,string SearchField,string referencedField, DataGrid grid)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            if (string.IsNullOrWhiteSpace(nomTable) || string.IsNullOrWhiteSpace(referencedField)) return;

            // Basic validation to avoid injection via table/column names (allow letters, digits and underscore)
            bool IsSafeName(string s) => Regex.IsMatch(s ?? string.Empty, "^[A-Za-z0-9_]+$");
            if (!IsSafeName(nomTable) || !IsSafeName(referencedField))
                throw new ArgumentException("Nom de table ou de colonne invalide.");

            var dtLocal = new DataTable();
            var query = $"SELECT * FROM {nomTable} WHERE {referencedField} LIKE @p";

            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand(query, connection))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@p", $"%{SearchField}%");
                connection.Open();
                adapter.Fill(dtLocal);
            }

            Action apply = () => grid.ItemsSource = dtLocal.DefaultView;
            if (grid.Dispatcher.CheckAccess()) apply(); else grid.Dispatcher.Invoke(apply);
        }
    }
}
