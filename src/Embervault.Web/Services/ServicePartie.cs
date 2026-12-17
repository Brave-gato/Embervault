// Responsable : Personne 4 (Interface Blazor)

using Embervault.Core.Jeu;
using Embervault.Core.Personnages;

namespace Embervault.Web.Services;

/// <summary>
/// Garde la partie en cours en mémoire, pour que les pages Accueil et Jeu la partagent.
/// </summary>
public class ServicePartie
{
    public Partie? Partie { get; private set; }

    public void NouvellePartie(string nomHeros, string classe)
    {
        // POLYMORPHISME : la variable est de type Heros, l'objet créé est une sous-classe.
        Heros heros = classe switch
        {
            "Mentharys" => new Mentharys(nomHeros),
            "Nyxar" => new Nyxar(nomHeros),
            _ => new Grondak(nomHeros)
        };

        Partie = new Partie(heros);
    }

    public void Abandonner()
    {
        Partie = null;
    }
}
