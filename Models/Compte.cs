using BanqueApp.Models.Enums;
using System;
using System.Collections.Generic;

namespace BanqueApp.Models
{
    public class Compte
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty; // ex: C00123456
        public string Titulaire { get; set; } = string.Empty;
        public TypeCompte Type { get; set; }
        public decimal Solde { get; set; }
        public DateTime DateCreation { get; set; }
        public string Statut { get; set; } = "Actif";
        public DateTime? DateDeblocage { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
