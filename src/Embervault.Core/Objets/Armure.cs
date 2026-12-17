// Responsable : Personne 2 (Objets et inventaire)

using Embervault.Core.Personnages;

namespace Embervault.Core.Objets;

public class Armure : Objet, IEquipable
{
    public int BonusDefense { get; }

    public override string Sprite => "sprites/objets/armure.png";

    public Armure(string nom, string description, int bonusDefense)
        : base(nom, description)
    {
        BonusDefense = bonusDefense;
    }

    public string Equiper(Heros heros)
    {
        // TODO (Personne 2) : appeler heros.Equiper(this) et renvoyer son message.
        throw new NotImplementedException();
    }
}
