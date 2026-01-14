using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Salle_Sport.models
{
    internal class Facture
    {
        private int id;
        private int id_abonne;
        private decimal montant;
        private string? statut;

        public int Id { get => id; set => id = value; }
        public int Id_abonne { get => id_abonne; set => id_abonne = value; }
        public decimal Montant { get => montant; set => montant = value; }
        public string? Statut { get => statut; set => statut = value; }
    }
}
