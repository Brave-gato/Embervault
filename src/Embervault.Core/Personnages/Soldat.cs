// Responsable : Personne 1 (Personnages et combat)

using Embervault.Core.Objets;

namespace Embervault.Core.Personnages;

/// <summary>
/// Envahisseur de base : faible, mais souvent en groupe.
/// </summary>
public class Soldat : Envahisseur
{
    public Soldat()
        : base("Soldat", pointsDeVieMax: 30, attaque: 9, defense: 2, xpDonnee: 25, eclatsDonnes: 5)
    {
        // 30 % de chances de laisser une potion en mourant.
        if (Random.Shared.Next(100) < 30)
        {
            AjouterButin(Potion.Vitale());
        }
    }

    public override string Sprite => "sprites/ennemis/soldat.png";

    public override string JouerTour(Heros cible)
    {
        // TODO (Personne 1) : attaquer la cible et renvoyer "Soldat tire sur X : N dégâts."
        throw new NotImplementedException();
    }
}
