using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using Gestion_Salle_Sport.utils;
using System.Diagnostics;
using Gestion_Salle_Sport.models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Gestion_Salle_Sport.controller
{
    class ClsGlossaire
    {

        //INSTANCIATION
        public static ClsGlossaire GetInstance()
        {
         ClsGlossaire? glos = null;
            if (glos == null)
                glos = new ClsGlossaire();
            return glos;
        }

        // LOADING DATA FROM DB
        public DataTable LoadData(string nomTable)
        {
            var table = new DataTable();
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var adapter = new SqlDataAdapter($"SELECT * FROM {nomTable}", connection))
            {
                connection.Open();
                adapter.Fill(table);
            }
            return table;
        }

        // Nouvelle surcharge pour remplir un WPF DataGrid
        public void LoadDataGrid(string nomTable, DataGrid grid)
        {
            MongoRepository.LoadDataGrid(nomTable, grid);
        }

        // DELETE
        public void Delete(string nomTable, string nomChamp, string value)
        {
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand($"DELETE FROM {nomTable} WHERE {nomChamp}=@id", connection))
            {
                connection.Open();
                cmd.Parameters.AddWithValue("@id", value);
                cmd.ExecuteNonQuery();
            }
        }

        // --- CRUD abrégés (exemples) ---
        public string SaveAbonnement(Abonnement ab)
        {
            return MongoRepository.SaveAbonnement(ab);
        }

        public void UpdateAbonnement(Abonnement ab)
        {
            if (ab == null) throw new ArgumentNullException(nameof(ab));

            // Si legacy Id présent, tenter mise à jour par legacyId, sinon on ne fait rien ici.
            if (ab.Id != 0)
            {
                var res = MongoRepository.UpdateAbonnementByLegacyId(ab.Id, ab);
                Debug.WriteLine($"UpdateAbonnement (legacy) Matched={res.MatchedCount} Modified={res.ModifiedCount}");
            }
            else
            {
                Debug.WriteLine("UpdateAbonnement: legacyId absent; use UpdateAbonnementByObjectId with _id.");
            }
        }

        //ABONNES

        //ENREGISTRER
        public void SaveAbonne(Abonne abonne)
        {
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand("INSERT INTO abonne (nom,prenom,email,phone,abonnement) VALUES (@nom,@prenom,@email,@phone,@abonnement)", connection))
            {
                connection.Open();
                cmd.Parameters.AddWithValue("@nom", abonne.Nom ?? string.Empty);
                cmd.Parameters.AddWithValue("@prenom", abonne.Prenom ?? string.Empty);
                cmd.Parameters.AddWithValue("@email", abonne.Email ?? string.Empty);
                cmd.Parameters.AddWithValue("@phone", abonne.Phone ?? string.Empty);
                cmd.Parameters.AddWithValue("@abonnement", abonne.Abonnement);
                cmd.ExecuteNonQuery();
            }
        }

        //UPDATE abonne
        public void UpdateAbonne(Abonne abonne)
        {
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand("UPDATE abonne SET nom=@nom,prenom=@prenom,email=@email,phone=@phone,abonnement=@abonnement WHERE id=@id", connection))
            {
                connection.Open();
                cmd.Parameters.AddWithValue("@id", abonne.Id);
                cmd.Parameters.AddWithValue("@nom", abonne.Nom ?? string.Empty);
                cmd.Parameters.AddWithValue("@prenom", abonne.Prenom ?? string.Empty);
                cmd.Parameters.AddWithValue("@email", abonne.Email ?? string.Empty);
                cmd.Parameters.AddWithValue("@phone", abonne.Phone ?? string.Empty);
                cmd.Parameters.AddWithValue("@abonnement", abonne.Abonnement);

                cmd.ExecuteNonQuery();
            }
        }

        //Facture

        //ENREGISTRER
        public void SaveFacture(Facture facture)
        {
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand("INSERT INTO facture (id_abonne,montant,statut) VALUES (@id_abonne,@montant,@statut)", connection))
            {
                connection.Open();
                cmd.Parameters.AddWithValue("@id_abonne", facture.Id_abonne);
                cmd.Parameters.AddWithValue("@montant", facture.Montant);
                cmd.Parameters.AddWithValue("@statut", facture.Statut ?? string.Empty);
                cmd.ExecuteNonQuery();
            }
        }

        //UPDATE Facture
        public void UpdateFacture(Facture facture)
        {
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand("UPDATE facture SET id_abonne=@id_abonne,montant=@montant,statut=@statut WHERE id=@id", connection))
            {
                connection.Open();
                cmd.Parameters.AddWithValue("@id", facture.Id);
                cmd.Parameters.AddWithValue("@id_abonne", facture.Id_abonne);
                cmd.Parameters.AddWithValue("@montant", facture.Montant);
                cmd.Parameters.AddWithValue("@statut", facture.Statut ?? string.Empty);
                cmd.ExecuteNonQuery();
            }
        }

        //PAIEMENT

        //ENREGISTRER
        public void SavePaiement(Paiement paiement)
        {
            try
            {
                using (var connection = new SqlConnection(SqlConnec.stringConnec))
                using (var cmd = new SqlCommand("INSERT INTO paiement (id_facture,montant,mode_paiement) VALUES (@id_facture,@montant,@mode_paiement)", connection))
                {
                    connection.Open();
                    cmd.Parameters.AddWithValue("@id_facture", paiement.Id_facture);
                    cmd.Parameters.AddWithValue("@montant", paiement.Montant);
                    cmd.Parameters.AddWithValue("@mode_paiement", paiement.Mode_paiement ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //UPDATE PAIEMENT
        public void UpdatePaiement(Paiement paiement)
        {
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var cmd = new SqlCommand("UPDATE paiement SET id_facture=@id_facture,montant=@montant,mode_paiement=@mode_paiement WHERE id=@id", connection))
            {
                connection.Open();
                cmd.Parameters.AddWithValue("@id", paiement.Id);
                cmd.Parameters.AddWithValue("@id_facture", paiement.Id_facture);
                cmd.Parameters.AddWithValue("@montant", paiement.Montant);
                cmd.Parameters.AddWithValue("@mode_paiement", paiement.Mode_paiement ?? string.Empty);
                cmd.ExecuteNonQuery();
            }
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
            if (comb1 == null) throw new ArgumentNullException(nameof(comb1));
            var dtLocal = new DataTable();
            using (var connection = new SqlConnection(SqlConnec.stringConnec))
            using (var adapter = new SqlDataAdapter("SELECT * FROM " + ViewName, connection))
            {
                connection.Open();
                adapter.Fill(dtLocal);
            }

            Action addItems = () =>
            {
                comb1.Items.Clear();
                foreach (DataRow dr in dtLocal.Rows)
                {
                    if (dr.Table.Columns.Count > 1)
                        comb1.Items.Add(dr[1]);
                }
            };

            if (comb1.Dispatcher.CheckAccess()) addItems(); else comb1.Dispatcher.Invoke(addItems);
        }

        public string getcode_Combo(string nomTable, string nomChampId, string nomChamp, string valeur)
        {
            string IdData = "";
            try
            {
                using (var connection = new SqlConnection(SqlConnec.stringConnec))
                using (var cmd = new SqlCommand($"select {nomChampId} from {nomTable} where {nomChamp}=@a", connection))
                {
                    connection.Open();
                    cmd.Parameters.AddWithValue("@a", valeur);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            IdData = dr[nomChampId].ToString() ?? string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return IdData;
        }

        public void Recherche(string nomTable, string SearchField, string referencedField, DataGrid grid)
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

        // -----------------------
        // UTILITAIRES USERS
        // -----------------------

        // Charge users (sans passcode) dans un DataGrid
        public void LoadUsersGrid(DataGrid grid)
        {
            MongoRepository.LoadUsersGrid(grid);
        }

        // Enregistre un utilisateur : passcode doit être déjà hashé (hex SHA256) si vous l'envoyez tel quel.
        public string SaveUser(string nom, string passcodeHashHex, string role)
        {
            return MongoRepository.SaveUser(nom, passcodeHashHex, role);
        }
        // -----------------------
        // AUTHENTIFICATION (table users) - version instrumentée
        // -----------------------
        public AuthenticationResult AuthenticateUser(string username, string password, string selectedRole)
        {
            // déléguer à MongoRepository
            return MongoRepository.AuthenticateUser(username, password, selectedRole);
        }

        // Méthode utilitaire pour debug : nombre d'utilisateurs dans la table
        public int GetCountOf(string nomTable)
        {
            return MongoRepository.GetCountOf(nomTable);
        }

        // Remplacez l'ancienne méthode ComputeSha256Hex par cette version publique
        public static string ComputeSha256Hex(string input)
        {
            if (input == null) return string.Empty;
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
