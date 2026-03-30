class Projet 

{ 

    private string libelle; 

    private double note; 

 

    public void Init(string p_libelle, double p_note) 

    { 

        libelle = p_libelle; 

        note = p_note; 

    } 

 

    public string getLibelle() 

    { 

        return libelle; 

    } 

 

    public double getNote() 

    { 

        return note; 

    } 

} 