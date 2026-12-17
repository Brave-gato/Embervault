// Responsable : Personne 1 (Personnages et combat)

namespace Embervault.Core.Personnages;

/// <summary>
/// Le boss final, en deux phases :
/// 1. avec son exosquelette (plus de la moitié de ses PV) : il tire des missiles ;
/// 2. sans exosquelette : il attaque normalement.
/// </summary>
public class Commandant : Envahisseur
{
    public Commandant()
        : base("Commandant Hale", pointsDeVieMax: 120, attaque: 15, defense: 6, xpDonnee: 0, eclatsDonnes: 100)
    {
    }

    public bool ExosqueletteActif => PointsDeVie > PointsDeVieMax / 2;

    // Le sprite change selon la phase du combat.
    public override string Sprite => ExosqueletteActif
        ? "sprites/ennemis/commandant.png"
        : "sprites/ennemis/commandant-blesse.png";

    public override string JouerTour(Heros cible)
    {
        // TODO (Personne 1) :
        // - Si ExosqueletteActif : salve de missiles = cible.RecevoirDegats(Attaque + 6)
        // - Sinon : attaque normale avec Attaquer(cible)
        // Renvoyer un message différent pour chaque phase.
        throw new NotImplementedException();
    }
}
