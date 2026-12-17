// Responsable : Personne 1 (Personnages et combat)

namespace Embervault.Core.Personnages;

/// <summary>
/// Le rôdeur : il se camoufle et frappe depuis l'ombre.
/// Son nom vient de Nyx, la déesse de la nuit.
/// </summary>
public class Nyxar : Heros
{
    private const int ChanceCritique = 60; // en pourcentage

    public Nyxar(string nom)
        : base(nom, pointsDeVieMax: 95, attaque: 13, defense: 4, energieMax: 40)
    {
    }

    public override string Sprite => "sprites/heros/nyxar.png";
    public override string NomCompetence => "Frappe furtive";
    public override string DescriptionCompetence => "60 % de chances d'infliger un coup critique (x3).";
    public override int CoutCompetence => 10;

    public override string UtiliserCompetence(Personnage cible)
    {
        // TODO (Personne 1) :
        // 1. Vérifier l'énergie avec ConsommerEnergie(CoutCompetence).
        // 2. Tirer au sort : bool critique = Random.Shared.Next(100) < ChanceCritique;
        // 3. Infliger Attaque * 3 si critique, sinon Attaque (TypeDegat.Physique).
        // 4. Renvoyer un message différent selon le résultat.
        throw new NotImplementedException();
    }
}
