using MongoDB.Driver;
using System;

namespace Gestion_Salle_Sport.controller
{
    internal static class MongoConnec
    {
        // Exemple local : mongodb://localhost:27017
        // Remplacez par votre URL/credentials si nécessaire.
        public static string ConnectionString { get; set; } = "mongodb://localhost:27017";

        // Nom de la base
        public static string DatabaseName { get; set; } = "SalleDeSportBd";

        private static Lazy<MongoClient> _client = new(() => new MongoClient(ConnectionString));

        public static MongoClient Client => _client.Value;

        public static IMongoDatabase GetDatabase() => Client.GetDatabase(DatabaseName);
    }
}