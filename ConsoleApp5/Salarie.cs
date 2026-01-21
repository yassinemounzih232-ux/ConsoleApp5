using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp5;

namespace ConsoleApp5
{
    internal class Salarie
    {
        private int marticule;
        private string nom;
        private string prenom;
        private double salaire;
        private double tauxCS;

        public int Marticule { get => marticule; set => marticule = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Prenom { get => prenom; set => prenom = value; }
        public double Salaire { get => salaire; set => salaire = value; }
        public double TauxCS { get => tauxCS; set => tauxCS = value; }
    }
}
public Salarie(int marticule, string nom, string prenom, double salaire, double tauxCS)
{
    Marticule = marticule;
    Nom = nom;
    Prenom = prenom;
    Salaire = salaire;
    TauxCS = tauxCS;
}

public double CalculerSalaireNet()
{
    return Salaire - (Salaire * TauxCS);
}
