// Responsable : Personne 1 (Personnages et combat)

namespace Embervault.Core.Personnages;

/// <summary>
/// Classe de base de tous les êtres vivants du jeu (héros aliens et envahisseurs humains).
/// Abstraite : on ne peut pas créer un "Personnage" tout court.
/// </summary>
public abstract class Personnage
{
    public string Nom { get; }

    // ENCAPSULATION : les PV ne se modifient que via RecevoirDegats() et Soigner().
    public int PointsDeVie { get; private set; }
    public int PointsDeVieMax { get; private set; }

    public int AttaqueDeBase { get; private set; }
    public int DefenseDeBase { get; private set; }

    // Virtuelles : Heros les redéfinit pour ajouter le bonus de l'équipement.
    public virtual int Attaque => AttaqueDeBase;
    public virtual int Defense => DefenseDeBase;

    public bool EstVivant => PointsDeVie > 0;

    /// <summary>Chemin de l'image pixel art (ex. "sprites/heros/grondak.png").</summary>
    public abstract string Sprite { get; }

    protected Personnage(string nom, int pointsDeVieMax, int attaque, int defense)
    {
        if (string.IsNullOrWhiteSpace(nom))
        {
            throw new ArgumentException("Le nom est obligatoire.", nameof(nom));
        }

        Nom = nom;
        PointsDeVieMax = pointsDeVieMax;
        PointsDeVie = pointsDeVieMax;
        AttaqueDeBase = attaque;
        DefenseDeBase = defense;
    }

    /// <summary>
    /// Inflige des dégâts à ce personnage et renvoie les dégâts réellement subis.
    /// </summary>
    public int RecevoirDegats(int degats, TypeDegat type = TypeDegat.Physique)
    {
        // TODO (Personne 1) :
        // 1. Si le personnage est déjà mort, renvoyer 0.
        // 2. Calculer les dégâts réels avec CalculerDegatsRecus(degats, type).
        // 3. Retirer ces dégâts des PV, sans descendre en dessous de 0 (Math.Max).
        // 4. Renvoyer les dégâts réels.
        throw new NotImplementedException();
    }

    /// <summary>
    /// Calcule les dégâts subis. POLYMORPHISME : le Drone la redéfinit pour résister au physique.
    /// </summary>
    protected virtual int CalculerDegatsRecus(int degats, TypeDegat type)
    {
        // TODO (Personne 1) :
        // - Physique : degats - Defense
        // - Psionique : degats (la défense est ignorée)
        // - Dans tous les cas, au minimum 1 dégât.
        throw new NotImplementedException();
    }

    public void Soigner(int montant)
    {
        // TODO (Personne 1) : ajouter "montant" aux PV sans dépasser PointsDeVieMax (Math.Min).
        // Un personnage mort ne peut pas être soigné.
        throw new NotImplementedException();
    }

    /// <summary>Attaque simple. Renvoie les dégâts infligés.</summary>
    public virtual int Attaquer(Personnage cible)
    {
        // TODO (Personne 1) : appeler cible.RecevoirDegats(Attaque, TypeDegat.Physique).
        throw new NotImplementedException();
    }

    /// <summary>Utilisée lors d'une montée de niveau.</summary>
    protected void AugmenterStatistiques(int pointsDeVie, int attaque, int defense)
    {
        PointsDeVieMax += pointsDeVie;
        AttaqueDeBase += attaque;
        DefenseDeBase += defense;
    }

    public override string ToString() => $"{Nom} ({PointsDeVie}/{PointsDeVieMax} PV)";
}
