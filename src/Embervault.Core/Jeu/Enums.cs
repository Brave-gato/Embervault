// Responsable : Personne 3 (Monde et partie)

namespace Embervault.Core.Jeu;

public enum Direction
{
    Haut,
    Bas,
    Gauche,
    Droite
}

public enum ActionCombat
{
    Attaquer,
    Competence,
    UtiliserObjet,
    Fuir
}

public enum ResultatCombat
{
    EnCours,
    Victoire,
    Defaite,
    Fuite
}
