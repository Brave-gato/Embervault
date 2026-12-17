// Responsable : Personne 2 (Objets et inventaire)

namespace Embervault.Core.Objets;

/// <summary>
/// Classe de base de tous les objets que le héros peut ramasser.
/// </summary>
public abstract class Objet
{
    public string Nom { get; }
    public string Description { get; }

    /// <summary>Chemin de l'image pixel art (ex. "sprites/objets/potion.png").</summary>
    public abstract string Sprite { get; }

    protected Objet(string nom, string description)
    {
        Nom = nom;
        Description = description;
    }

    public override string ToString() => Nom;
}
