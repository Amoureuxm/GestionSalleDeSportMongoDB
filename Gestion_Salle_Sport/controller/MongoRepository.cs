using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Controls;
using MongoDB.Bson;
using MongoDB.Driver;
using Gestion_Salle_Sport.models;
using System.Windows.Threading;
using Gestion_Salle_Sport.utils;

namespace Gestion_Salle_Sport.controller
{
    public static class MongoRepository
    {
        private static IMongoDatabase Db => MongoConnec.GetDatabase();

        private static DataTable BsonListToDataTable(IEnumerable<BsonDocument> docs)
        {
            var dt = new DataTable();
            var list = docs?.ToList() ?? [];
            if (list.Count == 0) return dt;

            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in list) foreach (var n in d.Names) keys.Add(n);

            foreach (var k in keys) dt.Columns.Add(k);

            foreach (var d in list)
            {
                var row = dt.NewRow();
                foreach (var k in keys)
                {
                    row[k] = d.Contains(k) ? d[k].ToString() : DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }

        public static void LoadDataGrid(string collectionName, DataGrid grid)
        {
            if (string.IsNullOrWhiteSpace(collectionName) || grid == null) throw new ArgumentNullException();

            var coll = Db.GetCollection<BsonDocument>(collectionName);
            var docs = coll.Find(FilterDefinition<BsonDocument>.Empty).ToList();
            var dt = BsonListToDataTable(docs);

            Action apply = () => grid.ItemsSource = dt.DefaultView;
            if (grid.Dispatcher.CheckAccess()) apply(); else grid.Dispatcher.Invoke(apply);
        }

        public static void LoadUsersGrid(DataGrid grid) => LoadDataGrid("users", grid);

        public static string SaveUser(string nom, string passcodeHashHex, string role)
        {
            var coll = Db.GetCollection<BsonDocument>("users");
            var doc = new BsonDocument
            {
                { "nom", nom },
                { "passcode", passcodeHashHex ?? string.Empty },
                { "roles", role ?? string.Empty },
                { "createdAt", DateTime.UtcNow }
            };
            coll.InsertOne(doc);
            return doc.GetValue("_id").ToString() ?? string.Empty;
        }

        public static void Delete(string objectId, string collectioName)
        {
            if (string.IsNullOrWhiteSpace(objectId)) return;
            var coll = Db.GetCollection<BsonDocument>(collectioName);
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(objectId));
            coll.DeleteOne(filter);
        }

        public static AuthenticationResult AuthenticateUser(string username, string password, string selectedRole)
        {
            var resultFail = new AuthenticationResult { Success = false, Message = "Identifiants incorrects" };
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) return resultFail;

            var coll = Db.GetCollection<BsonDocument>("users");
            var doc = coll.Find(Builders<BsonDocument>.Filter.Eq("nom", username)).FirstOrDefault();
            if (doc == null) return resultFail;

            var storedPass = doc.Contains("passcode") ? doc["passcode"].ToString() : string.Empty;
            var roleName = doc.Contains("roles") ? doc["roles"].ToString() : string.Empty;
            var userIdLegacy = doc.Contains("legacyId") && doc["legacyId"].IsInt32 ? doc["legacyId"].AsInt32 : 0;
            var userNameDb = doc.Contains("nom") ? doc["nom"].ToString() : username;

            var providedHash = Gestion_Salle_Sport.controller.ClsGlossaire.ComputeSha256Hex(password);

            bool passwordMatches = false;
            if (!string.IsNullOrEmpty(storedPass))
            {
                if (string.Equals(storedPass, password, StringComparison.Ordinal))
                    passwordMatches = true;
                else if (string.Equals(storedPass, providedHash, StringComparison.OrdinalIgnoreCase))
                    passwordMatches = true;
            }

            if (!passwordMatches) return new AuthenticationResult { Success = false, Message = "Mot de passe incorrect" };

            if (!string.IsNullOrEmpty(selectedRole) &&
                !string.Equals(selectedRole, roleName, StringComparison.OrdinalIgnoreCase))
            {
                return new AuthenticationResult { Success = false, Message = "Le rôle sélectionné ne correspond pas au rôle de l'utilisateur." };
            }

            return new AuthenticationResult
            {
                Success = true,
                Token = Guid.NewGuid().ToString(),
                Username = userNameDb,
                Role = roleName,
                UserId = userIdLegacy,
                ExpiresAt = DateTime.UtcNow.AddHours(8),
                Message = "Authentification réussie"
            };
        }

        //ABONNEMENT
        public static string SaveAbonnement(Abonnement ab)
        {
            var coll = Db.GetCollection<BsonDocument>("abonnement");
            var doc = new BsonDocument
            {
                { "type_abonnement", ab.Type_abonnement ?? string.Empty },
                { "prix_mensuel", BsonValue.Create(ab.Prix_mensuel) },
                { "duree_mois", BsonValue.Create(ab.Duree_mois) },
                { "createdAt", DateTime.UtcNow }
            };

            // conserve legacyId si présent
            if (ab.Id != 0) doc.Add("legacyId", ab.Id);

            coll.InsertOne(doc);
            return doc.GetValue("_id").ToString() ?? string.Empty;
        }

        public static UpdateResult UpdateAbonnementByObjectId(string objectId, Abonnement ab)
        {
            var coll = Db.GetCollection<BsonDocument>("abonnement");
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(objectId));
            var update = Builders<BsonDocument>.Update
                .Set("type_abonnement", ab.Type_abonnement ?? string.Empty)
                .Set("prix_mensuel", BsonValue.Create(ab.Prix_mensuel))
                .Set("duree_mois", BsonValue.Create(ab.Duree_mois))
                .Set("updatedAt", DateTime.UtcNow);
            return coll.UpdateOne(filter, update);
        }

        public static UpdateResult UpdateAbonnementByLegacyId(int legacyId, Abonnement ab)
        {
            var coll = Db.GetCollection<BsonDocument>("abonnement");
            var filter = Builders<BsonDocument>.Filter.Eq("legacyId", legacyId);
            var update = Builders<BsonDocument>.Update
                .Set("type_abonnement", ab.Type_abonnement ?? string.Empty)
                .Set("prix_mensuel", BsonValue.Create(ab.Prix_mensuel))
                .Set("duree_mois", BsonValue.Create(ab.Duree_mois))
                .Set("updatedAt", DateTime.UtcNow);
            return coll.UpdateOne(filter, update);
        }

        //ABONNE
        internal static string SaveAbonne(Abonne ab)
        {
            var coll = Db.GetCollection<BsonDocument>("Abonnes");
            var doc = new BsonDocument
            {
                { "Nom", ab.Nom ?? string.Empty },
                { "Prenom", BsonValue.Create(ab.Prenom) },
                { "Phone", BsonValue.Create(ab.Phone) },
                { "Email", BsonValue.Create(ab.Email) },
                { "Abonnement", BsonValue.Create(ab.Abonnement) },
                { "createdAt", DateTime.UtcNow }
            };

            // conserve legacyId si présent
            if (ab.Id != 0) doc.Add("legacyId", ab.Id);

            coll.InsertOne(doc);
            return doc.GetValue("_id").ToString() ?? string.Empty;
        }

        //update avec objectId
        internal static UpdateResult UpdateAbonneByObjectId(string objectId, Abonne ab)
        {
            var coll = Db.GetCollection<BsonDocument>("Abonnes");
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(objectId));
            var update = Builders<BsonDocument>.Update
                .Set("Nom", ab.Nom ?? string.Empty)
                .Set("Prenom", BsonValue.Create(ab.Prenom))
                .Set("Phone", BsonValue.Create(ab.Phone))
                .Set("Email", BsonValue.Create(ab.Email))
                .Set("Abonnement", BsonValue.Create(ab.Abonnement))
                .Set("updatedAt", DateTime.UtcNow);
            return coll.UpdateOne(filter, update);
        }

        //PAYMENT
        internal static string SavePaiement(Paiement p)
        {
            var coll = Db.GetCollection<BsonDocument>("paiement");
            var doc = new BsonDocument
            {
                { "Mode Paiement", p.Mode_paiement ?? string.Empty },
                { "ID facture", BsonValue.Create(p.Id_facture) },
                { "Montant", BsonValue.Create(p.Montant) },
                { "createdAt", DateTime.UtcNow }
            };

            // conserve legacyId si présent
            if (p.Id != 0) doc.Add("legacyId", p.Id);

            coll.InsertOne(doc);
            return doc.GetValue("_id").ToString() ?? string.Empty;
        }

        //update avec objectId
        internal static UpdateResult UpdatePaiementByObjectId(string objectId, Paiement p)
        {
            var coll = Db.GetCollection<BsonDocument>("paiement");
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(objectId));
            var update = Builders<BsonDocument>.Update
                .Set("Mode Paiement", p.Mode_paiement ?? string.Empty)
                .Set("ID facture", BsonValue.Create(p.Id_facture))
                .Set("Montant", BsonValue.Create(p.Montant))
                .Set("updatedAt", DateTime.UtcNow);
            return coll.UpdateOne(filter, update);
        }

        //FATURE

        internal static string SaveFacture(Facture f)
        {
            var coll = Db.GetCollection<BsonDocument>("facture");
            var doc = new BsonDocument
            {
                { "ID Abonné", f.Id_abonne },
                { "Montant", BsonValue.Create(f.Montant) },
                { "Statut", BsonValue.Create(f.Statut) },
                { "createdAt", DateTime.UtcNow }
            };

            // conserve legacyId si présent
            if (f.Id != 0) doc.Add("legacyId", f.Id);

            coll.InsertOne(doc);
            return doc.GetValue("_id").ToString() ?? string.Empty;
        }

        //update avec objectId
        internal static UpdateResult UpdateFactureByObjectId(string objectId, Facture f)
        {
            var coll = Db.GetCollection<BsonDocument>("facture");
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(objectId));
            var update = Builders<BsonDocument>.Update
                .Set("ID Abonné", f.Id_abonne)
                .Set("Montant", BsonValue.Create(f.Montant))
                .Set("Statut", BsonValue.Create(f.Statut))
                .Set("updatedAt", DateTime.UtcNow);
            return coll.UpdateOne(filter, update);
        }

        public static int GetCountOf(string collectionName)
        {
            try
            {
                var coll = Db.GetCollection<BsonDocument>(collectionName);
                return (int)coll.CountDocuments(FilterDefinition<BsonDocument>.Empty);
            }
            catch
            {
                return -1;
            }
        }

        public static void LoadCombo(string collectionName, string fieldName, ComboBox comb)
        {
            if (comb == null) throw new ArgumentNullException(nameof(comb));
            if (string.IsNullOrWhiteSpace(collectionName) || string.IsNullOrWhiteSpace(fieldName)) return;

            var coll = Db.GetCollection<BsonDocument>(collectionName);
            var projection = Builders<BsonDocument>.Projection.Include(fieldName).Exclude("_id");
            var docs = coll.Find(FilterDefinition<BsonDocument>.Empty).Project(projection).ToList();

            var values = docs.Where(d => d.Contains(fieldName)).Select(d => d[fieldName].ToString()).Distinct().ToList();

            Action add = () =>
            {
                comb.Items.Clear();
                foreach (var v in values) comb.Items.Add(v);
            };

            if (comb.Dispatcher.CheckAccess()) add(); else comb.Dispatcher.Invoke(add);
        }

        // Recherche avec regex (similaire au LIKE)
        public static void Recherche(string collectionName, string searchField, string referencedField, DataGrid grid)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            if (string.IsNullOrWhiteSpace(collectionName) || string.IsNullOrWhiteSpace(referencedField)) return;

            var coll = Db.GetCollection<BsonDocument>(collectionName);
            var filter = Builders<BsonDocument>.Filter.Regex(referencedField, new BsonRegularExpression(searchField, "i"));
            var docs = coll.Find(filter).ToList();
            var dt = BsonListToDataTable(docs);

            Action apply = () => grid.ItemsSource = dt.DefaultView;
            if (grid.Dispatcher.CheckAccess()) apply(); else grid.Dispatcher.Invoke(apply);
        }
    }
}