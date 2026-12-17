// Responsable : Personne 3 (Monde et partie)

namespace Embervault.Core.Monde;

/// <summary>
/// Les plans des 3 zones du jeu. Pour modifier une zone, il suffit de changer le texte !
/// La légende des symboles se trouve dans Carte.cs.
/// </summary>
public static class Niveaux
{
    public static List<Carte> CreerZones()
    {
        return new List<Carte>
        {
            new Carte("Forêt de cristal", "foret", new[]
            {
                "##########",
                "#H..S...B#",
                "#.##.##..#",
                "#.#..#S..#",
                "#.#B.#.###",
                "#...S#...#",
                "###.##.#.#",
                "#B....S#.#",
                "#.####..O#",
                "##########"
            }),

            new Carte("Canyons de braise", "canyon", new[]
            {
                "##########",
                "#H.S..#..#",
                "#.###.#D.#",
                "#...#...S#",
                "###.#.####",
                "#B..D....#",
                "#.######.#",
                "#B..S..D.#",
                "#######.O#",
                "##########"
            }),

            new Carte("Base humaine", "base", new[]
            {
                "##########",
                "#H..D...B#",
                "#.#####..#",
                "#.S...#.S#",
                "#.###.#..#",
                "#...#.##P#",
                "###.#..#.#",
                "#K..D..#.#",
                "#.....S#C#",
                "##########"
            })
        };
    }
}
