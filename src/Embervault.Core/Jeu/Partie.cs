// Responsable : Personne 3 (Monde et partie)

using Embervault.Core.Monde;
using Embervault.Core.Objets;
using Embervault.Core.Personnages;

namespace Embervault.Core.Jeu;

/// <summary>
/// L'état complet d'une partie : le héros, les zones, sa position et le combat en cours.
/// C'est la seule classe que l'interface Blazor utilise directement.
/// </summary>
public class Partie
{
    private const int TailleMaxJournal = 50;

    private readonly List<Carte> zones;
    private readonly List<string> journal = new();

    // Position avant le dernier déplacement (pour revenir en arrière en cas de fuite).
    private int ancienX;
    private int ancienY;

    public Heros Heros { get; }
    public IReadOnlyList<Carte> Zones => zones;
    public int IndexZone { get; private set; }
    public Carte ZoneActuelle => zones[IndexZone];

    public int PositionX { get; private set; }
    public int PositionY { get; private set; }

    public Combat? CombatEnCours { get; private set; }
    public IReadOnlyList<string> Journal => journal;

    public bool EstGagnee { get; private set; }
    public bool EstPerdue => !Heros.EstVivant;
    public bool EstTerminee => EstGagnee || EstPerdue;

    public Partie(Heros heros)
    {
        Heros = heros;
        zones = Niveaux.CreerZones();
        EntrerDansZone(0);
    }

    public void Deplacer(Direction direction)
    {
        // TODO (Personne 3) :
        // 1. Ne rien faire si un combat est en cours ou si la partie est terminée.
        // 2. Calculer la case visée (Haut = y - 1, Bas = y + 1, Gauche = x - 1, Droite = x + 1).
        // 3. Ne rien faire si elle est hors de la carte ou si c'est un mur.
        // 4. Porte : il faut un badge (Heros.Inventaire.Contient<BadgeAcces>()),
        //    sinon écrire un message et s'arrêter. Avec le badge : cible.OuvrirPorte().
        // 5. Sauvegarder l'ancienne position, déplacer le héros, lui rendre 1 point d'énergie.
        // 6. Envahisseur sur la case : CombatEnCours = new Combat(Heros, cible.Envahisseur).
        // 7. Caisse sur la case : l'ouvrir, et la retirer si elle est vide.
        // 8. Portail : EntrerDansZone(IndexZone + 1) s'il reste une zone.
        throw new NotImplementedException();
    }

    public void JouerActionCombat(ActionCombat action, Objet? objet = null)
    {
        // TODO (Personne 3, avec la Personne 1) :
        // 1. Appeler CombatEnCours.JouerTour(action, objet).
        // 2. Quand le combat est terminé, selon CombatEnCours.Resultat :
        //    - Victoire : retirer l'envahisseur de la case, donner XP, éclats et butin.
        //                 Si l'ennemi est un Commandant : EstGagnee = true.
        //    - Fuite    : remettre le héros à son ancienne position.
        //    - Defaite  : écrire un message.
        throw new NotImplementedException();
    }

    /// <summary>Ferme la fenêtre de combat une fois le combat terminé.</summary>
    public void TerminerCombat()
    {
        if (CombatEnCours != null && CombatEnCours.EstTermine)
        {
            CombatEnCours = null;
        }
    }

    /// <summary>Utiliser ou équiper un objet en dehors des combats.</summary>
    public void UtiliserObjet(Objet objet)
    {
        if (CombatEnCours != null || EstTerminee)
        {
            return;
        }

        Ecrire(Heros.UtiliserObjet(objet));
    }

    private void EntrerDansZone(int index)
    {
        IndexZone = index;
        PositionX = ZoneActuelle.DepartX;
        PositionY = ZoneActuelle.DepartY;
        Ecrire($"Vous entrez dans la zone {index + 1} : {ZoneActuelle.Nom}.");
    }

    private void Ecrire(string message)
    {
        journal.Add(message);
        if (journal.Count > TailleMaxJournal)
        {
            journal.RemoveAt(0);
        }
    }
}
