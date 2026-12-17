// Responsable : Personne 1 (Personnages et combat)
// Les méthodes UtiliserObjet et Equiper sont à écrire avec la Personne 2 (Objets).

using Embervault.Core.Jeu;
using Embervault.Core.Objets;

namespace Embervault.Core.Personnages;

/// <summary>
/// Un héros alien contrôlé par le joueur. Grondak, Mentharys et Nyxar héritent de cette classe.
/// </summary>
public abstract class Heros : Personnage
{
    public int Niveau { get; private set; } = 1;
    public int Experience { get; private set; }
    public int ExperiencePourNiveauSuivant => Niveau * 100;

    public int Energie { get; private set; }
    public int EnergieMax { get; private set; }

    /// <summary>La monnaie du jeu : les éclats d'ember.</summary>
    public int Eclats { get; private set; }

    public Inventaire Inventaire { get; } = new Inventaire(8);

    public Arme? ArmeEquipee { get; private set; }
    public Armure? ArmureEquipee { get; private set; }

    // L'équipement s'ajoute aux statistiques de base.
    public override int Attaque => base.Attaque + (ArmeEquipee?.BonusAttaque ?? 0);
    public override int Defense => base.Defense + (ArmureEquipee?.BonusDefense ?? 0);

    public abstract string NomCompetence { get; }
    public abstract string DescriptionCompetence { get; }
    public abstract int CoutCompetence { get; }

    public bool PeutUtiliserCompetence => Energie >= CoutCompetence;

    protected Heros(string nom, int pointsDeVieMax, int attaque, int defense, int energieMax)
        : base(nom, pointsDeVieMax, attaque, defense)
    {
        EnergieMax = energieMax;
        Energie = energieMax;
    }

    /// <summary>
    /// POLYMORPHISME : chaque héros a sa propre compétence.
    /// Renvoie le message à afficher dans le journal de combat.
    /// </summary>
    public abstract string UtiliserCompetence(Personnage cible);

    protected bool ConsommerEnergie(int quantite)
    {
        // TODO (Personne 1) : si Energie < quantite, renvoyer false.
        // Sinon retirer l'énergie et renvoyer true.
        throw new NotImplementedException();
    }

    public void RecupererEnergie(int quantite)
    {
        // TODO (Personne 1) : ajouter de l'énergie sans dépasser EnergieMax.
        throw new NotImplementedException();
    }

    public void AjouterEclats(int quantite)
    {
        // TODO (Personne 1) : ajouter des éclats (seulement si quantite > 0).
        throw new NotImplementedException();
    }

    /// <summary>Ajoute de l'XP. Renvoie true si le héros a gagné au moins un niveau.</summary>
    public bool GagnerExperience(int xp)
    {
        // TODO (Personne 1) :
        // 1. Ajouter l'XP.
        // 2. Tant que Experience >= ExperiencePourNiveauSuivant :
        //    retirer ce montant, augmenter Niveau, appeler MonterDeNiveau().
        // 3. Renvoyer true si au moins un niveau a été gagné.
        throw new NotImplementedException();
    }

    /// <summary>Bonus de niveau. Les héros peuvent la redéfinir (override).</summary>
    protected virtual void MonterDeNiveau()
    {
        // TODO (Personne 1) : AugmenterStatistiques(10, 2, 1), EnergieMax += 5,
        // puis soigner complètement le héros et remplir son énergie.
        throw new NotImplementedException();
    }

    /// <summary>
    /// Utilise ou équipe un objet de l'inventaire, selon l'interface qu'il implémente.
    /// </summary>
    public string UtiliserObjet(Objet objet)
    {
        // TODO (Personnes 1 et 2) :
        // - Si l'objet n'est pas dans l'inventaire : renvoyer un message d'erreur.
        // - Si objet est IUtilisable : le retirer de l'inventaire puis appeler Utiliser(this).
        // - Si objet est IEquipable : appeler Equiper(this).
        // - Sinon : "X ne peut pas être utilisé directement."
        // Astuce : utiliser un switch avec "case IUtilisable utilisable:".
        throw new NotImplementedException();
    }

    // SURCHARGE : deux méthodes Equiper avec des paramètres différents.
    public string Equiper(Arme arme)
    {
        // TODO (Personnes 1 et 2) :
        // 1. Retirer la nouvelle arme de l'inventaire.
        // 2. Remettre l'ancienne arme (si elle existe) dans l'inventaire.
        // 3. ArmeEquipee = arme, puis renvoyer un message.
        throw new NotImplementedException();
    }

    public string Equiper(Armure armure)
    {
        // TODO (Personnes 1 et 2) : même principe que Equiper(Arme).
        throw new NotImplementedException();
    }
}
