// Responsable : Personne 3 (Monde et partie)

using Embervault.Core.Objets;
using Embervault.Core.Personnages;

namespace Embervault.Core.Monde;

/// <summary>
/// Crée les envahisseurs et les caisses à partir des symboles du plan.
/// </summary>
public static class Fabrique
{
    public static Envahisseur? CreerEnvahisseur(char symbole)
    {
        return symbole switch
        {
            'S' => new Soldat(),
            'D' => new Drone(),
            'C' => new Commandant(),
            _ => null
        };
    }

    public static Caisse CreerCaisse()
    {
        int eclats = Random.Shared.Next(5, 16);

        return Random.Shared.Next(4) switch
        {
            0 => new Caisse(eclats, new Arme("Griffes plasma", "Des griffes qui crépitent d'énergie.", 4)),
            1 => new Caisse(eclats, new Armure("Carapace renforcée", "Une carapace durcie par les braises.", 3)),
            2 => new Caisse(eclats, Potion.Energetique()),
            _ => new Caisse(eclats, Potion.Vitale())
        };
    }

    public static Caisse CreerCaisseAvecBadge()
    {
        return new Caisse(10, new BadgeAcces(), Potion.Vitale());
    }
}
