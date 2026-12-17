// Responsable : Personne 3 (Monde et partie)

using Embervault.Core.Objets;
using Embervault.Core.Personnages;

namespace Embervault.Core.Monde;

/// <summary>
/// Caisse de ravitaillement humaine : contient des éclats d'ember et des objets.
/// </summary>
public class Caisse
{
    private readonly List<Objet> contenu;

    public int Eclats { get; private set; }
    public IReadOnlyList<Objet> Contenu => contenu;
    public bool EstVide => contenu.Count == 0 && Eclats == 0;

    public string Sprite => "sprites/objets/caisse.png";

    public Caisse(int eclats, params Objet[] objets)
    {
        Eclats = eclats;
        contenu = new List<Objet>(objets);
    }

    /// <summary>
    /// Donne le contenu au héros. Les objets qui ne rentrent pas restent dans la caisse.
    /// Renvoie le message à afficher.
    /// </summary>
    public string Ouvrir(Heros heros)
    {
        // TODO (Personne 3) :
        // 1. Donner les éclats au héros (heros.AjouterEclats) puis mettre Eclats à 0.
        // 2. Pour chaque objet (parcourir une copie : contenu.ToList()) :
        //    si heros.Inventaire.Ajouter(objet) réussit, le retirer de la caisse.
        // 3. Renvoyer "Caisse ouverte : ..." avec la liste de ce qui a été trouvé.
        throw new NotImplementedException();
    }
}
