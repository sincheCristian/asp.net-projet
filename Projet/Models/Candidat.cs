using System;

namespace Projet.Models
{
    public class Candidat
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telephone { get; set; } = "";
        public DateTime? DateNaissance { get; set; }
        public string Statut { get; set; } = "Beklemede";
        public string CVUrl { get; set; } = "";
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // FK vers Jobs
        public int JobId { get; set; }

        // Navigation
        // Navigation
        public Job? Job { get; set; }

    }
}
