// Responsable : Personne 2 (Objets et inventaire)

using Embervault.Core.Objets;

namespace Embervault.Core.Jeu;

/// <summary>
/// Sac du héros avec une capacité limitée.
/// ENCAPSULATION : la liste est privée, l'extérieur ne peut que la lire.
/// </summary>
public class Inventaire
{
    private readonly List<Objet> objets = new();

    public int Capacite { get; }
    public IReadOnlyList<Objet> Objets => objets;
    public bool EstPlein => objets.Count >= Capacite;

    public Inventaire(int capacite)
    {
        Capacite = capacite;
    }

    /// <summary>Ajoute un objet. Renvoie false si l'inventaire est plein.</summary>
    public bool Ajouter(Objet objet)
    {
        // TODO (Personne 2) : si EstPlein, renvoyer false. Sinon ajouter l'objet et renvoyer true.
        throw new NotImplementedException();
    }

    public bool Retirer(Objet objet)
    {
        // TODO (Personne 2) : retirer l'objet de la liste (List.Remove renvoie déjà un bool).
        throw new NotImplementedException();
    }

    /// <summary>Vérifie si l'inventaire contient au moins un objet du type T (ex. BadgeAcces).</summary>
    public bool Contient<T>() where T : Objet
    {
        // TODO (Personne 2) : utiliser objets.OfType<T>().Any()
        throw new NotImplementedException();
    }
}
