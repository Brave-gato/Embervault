// Responsable : Personne 2 (Objets et inventaire)

namespace Embervault.Core.Objets;

/// <summary>
/// Badge volé aux humains : ouvre les portes de la base.
/// Ni utilisable ni équipable : il suffit de l'avoir dans l'inventaire.
/// </summary>
public class BadgeAcces : Objet
{
    public override string Sprite => "sprites/objets/badge.png";

    public BadgeAcces()
        : base("Badge d'accès", "Ouvre les portes verrouillées de la base humaine.")
    {
    }
}
