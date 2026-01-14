using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Salle_Sport.models
{
    internal class Paiement
    {
        public int Id { get; set; }
        public int Id_facture {  get; set; }
        public decimal Montant { get; set; }
        public string? Mode_paiement {  get; set; }
    }
}
