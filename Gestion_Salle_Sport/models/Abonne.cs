using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Salle_Sport.models
{
    internal class Abonne
    {
        private int id;
        private string? nom;
        private string? prenom;
        private string? email;
        private string? phone;
        private int abonnement;

        public int Id { get => id; set => id = value; }
        public string? Nom { get => nom; set => nom = value; }
        public string? Prenom { get => prenom; set => prenom = value; }
        public string? Email { get => email; set => email = value; }
        public string? Phone { get => phone; set => phone = value; }
        public int Abonnement { get => abonnement; set => abonnement = value; }
    }
}
