// Responsable : Personne 3 (Monde et partie)

namespace Embervault.Core.Monde;

/// <summary>
/// Une zone du jeu, construite à partir d'un plan texte (voir Niveaux.cs).
///
/// Légende du plan :
///   #  mur          .  sol           H  départ du héros
///   P  porte        O  portail       B  caisse aléatoire
///   K  caisse avec badge d'accès
///   S  soldat       D  drone         C  commandant (boss)
/// </summary>
public class Carte
{
    private readonly Case[,] cases;

    public string Nom { get; }

    /// <summary>Thème graphique : "foret", "canyon" ou "base". Sert à choisir les tuiles.</summary>
    public string Theme { get; }

    public int Largeur => cases.GetLength(0);
    public int Hauteur => cases.GetLength(1);
    public int DepartX { get; }
    public int DepartY { get; }

    public Carte(string nom, string theme, string[] plan)
    {
        if (plan.Length == 0 || plan.Any(ligne => ligne.Length != plan[0].Length))
        {
            throw new ArgumentException("Toutes les lignes du plan doivent avoir la même longueur.", nameof(plan));
        }

        Nom = nom;
        Theme = theme;
        cases = new Case[plan[0].Length, plan.Length];

        for (int y = 0; y < plan.Length; y++)
        {
            for (int x = 0; x < plan[y].Length; x++)
            {
                char symbole = plan[y][x];

                TypeCase type = symbole switch
                {
                    '#' => TypeCase.Mur,
                    'P' => TypeCase.Porte,
                    'O' => TypeCase.Portail,
                    _ => TypeCase.Sol
                };

                var cellule = new Case(x, y, type);

                var envahisseur =Fabrique.CreerEnvahisseur(symbole);
                if (envahisseur != null)
                {
                    cellule.PlacerEnvahisseur(envahisseur);
                }

                if (symbole == 'B')
                {
                    cellule.PlacerCaisse(Fabrique.CreerCaisse());
                }
                else if (symbole == 'K')
                {
                    cellule.PlacerCaisse(Fabrique.CreerCaisseAvecBadge());
                }
                else if (symbole == 'H')
                {
                    DepartX = x;
                    DepartY = y;
                }

                cases[x, y] = cellule;
            }
        }
    }

    public bool EstDansLaCarte(int x, int y) => x >= 0 && x < Largeur && y >= 0 && y < Hauteur;

    public Case GetCase(int x, int y)
    {
        if (!EstDansLaCarte(x, y))
        {
            throw new ArgumentOutOfRangeException(nameof(x), "Cette case est en dehors de la carte.");
        }

        return cases[x, y];
    }
}
