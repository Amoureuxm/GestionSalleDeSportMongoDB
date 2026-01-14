using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Salle_Sport.models
{
    internal class Abonnement
    {
        private int id;
        private string? type_abonnement;
        private decimal prix_mensuel;
        private int duree_mois;

        public int Id { get => id; set => id = value; }
        public string? Type_abonnement { get => type_abonnement; set => type_abonnement = value; }
        public decimal Prix_mensuel { get => prix_mensuel; set => prix_mensuel = value; }
        public int Duree_mois { get => duree_mois; set => duree_mois = value; }
    }
}
