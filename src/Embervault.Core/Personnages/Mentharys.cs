// Responsable : Personne 1 (Personnages et combat)

namespace Embervault.Core.Personnages;

/// <summary>
/// Le psionique : fragile, mais ses attaques mentales ignorent l'armure.
/// Son nom vient de "mental".
/// </summary>
public class Mentharys : Heros
{
    public Mentharys(string nom)
        : base(nom, pointsDeVieMax: 80, attaque: 14, defense: 3, energieMax: 50)
    {
    }

    public override string Sprite => "sprites/heros/mentharys.png";
    public override string NomCompetence => "Onde mentale";
    public override string DescriptionCompetence => "Dégâts x1,5 qui ignorent la défense.";
    public override int CoutCompetence => 12;

    public override string UtiliserCompetence(Personnage cible)
    {
        // TODO (Personne 1) :
        // 1. Vérifier l'énergie avec ConsommerEnergie(CoutCompetence).
        // 2. Infliger Attaque * 3 / 2 dégâts de type TypeDegat.Psionique.
        // 3. Renvoyer un message pour le journal.
        throw new NotImplementedException();
    }
}
