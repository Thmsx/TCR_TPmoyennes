using System;
using System.Collections.Generic;
using System.Linq;

namespace HNI_TPmoyennes
{
    class Classe
    {
        public string nomClasse { get; }
        public List<string> matieres { get; } = new(); 
        public List<Eleve> eleves { get; } = new();    

        public Classe(string nom)
        {
            nomClasse = nom;
        }

        // Ajoute une matière 
        public void ajouterMatiere(string nomMatiere)
        {
            if (matieres.Count >= 10) 
                throw new InvalidOperationException("Une classe ne peut pas avoir plus de 10 matières.");
            matieres.Add(nomMatiere);
        }

        // Ajoute un élève 
        public void ajouterEleve(string prenom, string nom)
        {
            if (eleves.Count >= 30) 
                throw new InvalidOperationException("Une classe ne peut pas avoir plus de 30 élèves.");
            eleves.Add(new Eleve(prenom, nom));
        }

        
        public float moyenneMatiere(int matiereIndex)
        {
            if (eleves.Count == 0) return 0f;
            var moyennesEleves = eleves.Select(e => (double)e.moyenneMatiere(matiereIndex));
            return (float)Tronc2(moyennesEleves.Average()); // Règle 3 + 1
        }

        
        public float moyenneGeneral()
        {
            if (matieres.Count == 0) return 0f;
            var moyennesParMatiere = Enumerable.Range(0, matieres.Count)
                                               .Select(i => (double)moyenneMatiere(i));
            return (float)Tronc2(moyennesParMatiere.Average()); // Règle 4 + 1
        }

        private static double Tronc2(double x) => Math.Truncate(x * 100d) / 100d;
    }
}
