// Responsable : Personne 2 (Objets et inventaire)

using Embervault.Core.Personnages;

namespace Embervault.Core.Objets;

public class Arme : Objet, IEquipable
{
    public int BonusAttaque { get; }

    public override string Sprite => "sprites/objets/arme.png";

    public Arme(string nom, string description, int bonusAttaque)
        : base(nom, description)
    {
        BonusAttaque = bonusAttaque;
    }

    public string Equiper(Heros heros)
    {
        // TODO (Personne 2) : appeler heros.Equiper(this) et renvoyer son message.
        throw new NotImplementedException();
    }
}
