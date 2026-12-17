// Responsable : Personne 1 (Personnages et combat)

using Embervault.Core.Objets;

namespace Embervault.Core.Personnages;

/// <summary>
/// Les humains qui envahissent Embervault. Chaque type d'envahisseur
/// décide de son action à chaque tour (méthode JouerTour).
/// </summary>
public abstract class Envahisseur : Personnage
{
    private readonly List<Objet> butin = new();

    public int XpDonnee { get; }
    public int EclatsDonnes { get; }
    public IReadOnlyList<Objet> Butin => butin;

    protected Envahisseur(string nom, int pointsDeVieMax, int attaque, int defense, int xpDonnee, int eclatsDonnes)
        : base(nom, pointsDeVieMax, attaque, defense)
    {
        XpDonnee = xpDonnee;
        EclatsDonnes = eclatsDonnes;
    }

    protected void AjouterButin(Objet objet)
    {
        butin.Add(objet);
    }

    /// <summary>
    /// POLYMORPHISME : chaque envahisseur agit à sa façon.
    /// Renvoie le message à afficher dans le journal de combat.
    /// </summary>
    public abstract string JouerTour(Heros cible);
}
