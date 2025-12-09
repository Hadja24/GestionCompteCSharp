using BanqueApp.Models.Enums;
using System;

namespace BanqueApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TypeTransaction Type { get; set; }
        public decimal Montant { get; set; } // positive for deposit, negative allowed for storage consistency
        public decimal SoldeApres { get; set; }
        public string Description { get; set; } = string.Empty;

        // FK
        public int CompteId { get; set; }
        public Compte? Compte { get; set; }
    }
}
