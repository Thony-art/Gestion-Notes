namespace tp_gestion_notes;

class Program 

{ 

    static void Main(string[] args) 

    { 

        Etudiant etu = new Etudiant(); 

        etu.Init("Martinez", "Jean"); 

 

        Projet p = new Projet(); 

        p.Init("Gestion des étudiants", 17.5); 

 

        etu.AjouterProjet(p); 

 

        Console.WriteLine("Etudiant : " + etu.getNom() + " " + etu.getPrenom()); 

        Console.WriteLine("Nombre de projets : " + etu.GetNbProjet()); 

        Console.WriteLine("Moyenne : " + etu.GetMoyenne()); 

 

        Projet meilleur = etu.MeilleurProjet(); 

        Console.WriteLine("Meilleur projet : " + meilleur.getLibelle() + " - Note : " + meilleur.getNote()); 

    } 

} 