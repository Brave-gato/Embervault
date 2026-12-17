// Responsable : Personne 1 (Personnages et combat)

namespace Embervault.Core.Personnages;

/// <summary>
/// Machine de combat blindée : elle divise par deux les dégâts physiques.
/// </summary>
public class Drone : Envahisseur
{
    public Drone()
        : base("Drone de combat", pointsDeVieMax: 40, attaque: 11, defense: 4, xpDonnee: 40, eclatsDonnes: 10)
    {
    }

    public override string Sprite => "sprites/ennemis/drone.png";

    // POLYMORPHISME : on redéfinit le calcul des dégâts reçus.
    protected override int CalculerDegatsRecus(int degats, TypeDegat type)
    {
        // TODO (Personne 1) :
        // 1. Calculer les dégâts normaux avec base.CalculerDegatsRecus(degats, type).
        // 2. Si l'attaque est physique, les diviser par 2 (minimum 1).
        throw new NotImplementedException();
    }

    public override string JouerTour(Heros cible)
    {
        // TODO (Personne 1) : attaquer la cible et renvoyer un message.
        throw new NotImplementedException();
    }
}
