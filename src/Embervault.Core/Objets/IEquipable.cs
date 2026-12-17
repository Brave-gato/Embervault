// Responsable : Personne 2 (Objets et inventaire)

using Embervault.Core.Personnages;

namespace Embervault.Core.Objets;

/// <summary>
/// Un objet que le héros peut porter pour améliorer ses statistiques.
/// </summary>
public interface IEquipable
{
    /// <summary>Équipe l'objet sur le héros et renvoie le message à afficher.</summary>
    string Equiper(Heros heros);
}
