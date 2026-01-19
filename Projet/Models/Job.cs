using System;
using System.Collections.Generic;

namespace Projet.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Description { get; set; } = "";
        public string Competences { get; set; } = "";
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Relation : 1 Job → plusieurs Candidats
        public List<Candidat> Candidats { get; set; } = new List<Candidat>();
    }
}
