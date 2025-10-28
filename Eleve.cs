using System;
using System.Collections.Generic;
using System.Linq;

namespace HNI_TPmoyennes
{
    class Eleve
    {
        public string prenom { get; }
        public string nom { get; }

        // Toutes les notes 
        private readonly List<Note> _notes = new();

        public Eleve(string prenom, string nom)
        {
            this.prenom = prenom;
            this.nom = nom;
        }

        
        public void ajouterNote(Note n)
        {
            if (_notes.Count >= 200) 
                throw new InvalidOperationException("Un élève ne peut pas avoir plus de 200 notes.");
            _notes.Add(n);
        }

        // Moyenne de l'élève dans UNE matière 
        public float moyenneMatiere(int matiereIndex)
        {
            var vals = _notes.Where(n => n.matiere == matiereIndex)
                             .Select(n => (double)n.note)
                             .ToList();
            if (vals.Count == 0) return 0f;

            return (float)Tronc2(vals.Average()); 
        }

        
        public float moyenneGeneral()
        {
            var matieres = _notes.Select(n => n.matiere).Distinct().ToList();
            if (matieres.Count == 0) return 0f;

            var moyennes = matieres.Select(m => (double)moyenneMatiere(m));
            return (float)Tronc2(moyennes.Average()); 
        }

       
        private static double Tronc2(double x) => Math.Truncate(x * 100d) / 100d;
    }
}
