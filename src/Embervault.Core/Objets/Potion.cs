// Responsable : Personne 2 (Objets et inventaire)

using Embervault.Core.Personnages;

namespace Embervault.Core.Objets;

/// <summary>
/// Rend des PV et/ou de l'énergie. Disparaît après utilisation.
/// </summary>
public class Potion : Objet, IUtilisable
{
    public int SoinPointsDeVie { get; }
    public int SoinEnergie { get; }

    public override string Sprite => SoinEnergie > 0
        ? "sprites/objets/potion-energie.png"
        : "sprites/objets/potion-vie.png";

    public Potion(string nom, string description, int soinPointsDeVie, int soinEnergie)
        : base(nom, description)
    {
        SoinPointsDeVie = soinPointsDeVie;
        SoinEnergie = soinEnergie;
    }

    // Méthodes de fabrication pour créer facilement les potions courantes.
    public static Potion Vitale() => new("Potion de cristal", "Rend 30 PV.", 30, 0);
    public static Potion Energetique() => new("Potion d'ember", "Rend 20 points d'énergie.", 0, 20);

    public string Utiliser(Heros heros)
    {
        // TODO (Personne 2) :
        // 1. heros.Soigner(SoinPointsDeVie)
        // 2. heros.RecupererEnergie(SoinEnergie)
        // 3. Renvoyer un message, par exemple "Grondak boit Potion de cristal. Rend 30 PV."
        throw new NotImplementedException();
    }
}
