// Responsable : Personne 1 (Personnages et combat)

using Embervault.Core.Objets;
using Embervault.Core.Personnages;

namespace Embervault.Core.Jeu;

/// <summary>
/// Un combat au tour par tour entre le héros et un envahisseur.
/// Le combat ne connaît pas la classe exacte du héros ni de l'ennemi :
/// il appelle simplement leurs méthodes (POLYMORPHISME).
/// </summary>
public class Combat
{
    private readonly List<string> journal = new();

    public Heros Heros { get; }
    public Envahisseur Ennemi { get; }
    public IReadOnlyList<string> Journal => journal;
    public ResultatCombat Resultat { get; private set; } = ResultatCombat.EnCours;
    public bool EstTermine => Resultat != ResultatCombat.EnCours;

    public Combat(Heros heros, Envahisseur ennemi)
    {
        Heros = heros;
        Ennemi = ennemi;
        journal.Add($"{ennemi.Nom} vous barre la route !");
    }

    /// <summary>
    /// Joue un tour complet : l'action du héros, puis la riposte de l'ennemi.
    /// </summary>
    public void JouerTour(ActionCombat action, Objet? objet = null)
    {
        // TODO (Personne 1) :
        // 0. Si le combat est terminé, ne rien faire.
        //
        // 1. Tour du héros (switch sur action) :
        //    - Attaquer      : Heros.Attaquer(Ennemi), ajouter un message au journal
        //    - Competence    : journal.Add(Heros.UtiliserCompetence(Ennemi))
        //    - UtiliserObjet : journal.Add(Heros.UtiliserObjet(objet))
        //    - Fuir          : 1 chance sur 2 (Random.Shared.Next(2) == 0)
        //                      -> Resultat = Fuite et on s'arrête
        //
        // 2. Si l'ennemi est mort : Resultat = Victoire et on s'arrête.
        //
        // 3. Tour de l'ennemi : journal.Add(Ennemi.JouerTour(Heros))
        //
        // 4. Si le héros est mort : Resultat = Defaite.
        throw new NotImplementedException();
    }
}
