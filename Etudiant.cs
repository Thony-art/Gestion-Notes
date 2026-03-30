class Etudiant 

{ 

    private string nom; 

    private string prenom; 

    private Projet[] tabProjet = new Projet[20]; 

    private int nbProjet; 

 

    public void Init(string n, string p) 

    { 

        nom = n; 

        prenom = p; 

    } 

 

    public string getNom() 

    { 

        return nom; 

    } 

 

    public void setNom(string n) 

    { 

        nom = n; 

    } 

 

    public string getPrenom() 

    { 

        return prenom; 

    } 

 

    public void setPrenom(string p) 

    { 

        prenom = p; 

    } 

 

    public int GetNbProjet() 

    { 

        return nbProjet; 

    } 

 

    public void AjouterProjet(Projet p) 

    { 

        if (nbProjet < 20) 

        { 

            tabProjet[nbProjet] = p; 

            nbProjet++; 

        } 

    } 

 

    public double GetMoyenne() 

    { 

        double somme = 0; 

        for (int i = 0; i < nbProjet; i++) 

        { 

            somme += tabProjet[i].getNote(); 

        } 

        return somme / nbProjet; 

    } 

 

    public Projet MeilleurProjet() 

    { 

        Projet meilleur = tabProjet[0]; 

 

        for (int i = 1; i < nbProjet; i++) 

        { 

            if (tabProjet[i].getNote() > meilleur.getNote()) 

            { 

                meilleur = tabProjet[i]; 

            } 

        } 

        return meilleur; 

    } 

} 