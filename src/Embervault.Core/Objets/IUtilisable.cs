// Responsable : Personne 2 (Objets et inventaire)

using Embervault.Core.Personnages;

namespace Embervault.Core.Objets;

/// <summary>
/// Un objet qui se consomme quand on l'utilise (il disparaît de l'inventaire).
/// </summary>
public interface IUtilisable
{
    /// <summary>Applique l'effet de l'objet et renvoie le message à afficher.</summary>
    string Utiliser(Heros heros);
}
