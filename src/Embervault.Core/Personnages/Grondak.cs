// Responsable : Personne 1 (Personnages et combat)

namespace Embervault.Core.Personnages;

/// <summary>
/// Le colosse : beaucoup de PV et une carapace épaisse.
/// Son nom vient de "gronder", le bruit sourd d'un séisme.
/// </summary>
public class Grondak : Heros
{
    public Grondak(string nom)
        : base(nom, pointsDeVieMax: 120, attaque: 12, defense: 6, energieMax: 30)
    {
    }

    public override string Sprite => "sprites/heros/grondak.png";
    public override string NomCompetence => "Charge sismique";
    public override string DescriptionCompetence => "Inflige le double des dégâts.";
    public override int CoutCompetence => 10;

    public override string UtiliserCompetence(Personnage cible)
    {
        // TODO (Personne 1) :
        // 1. Si ConsommerEnergie(CoutCompetence) échoue : "Pas assez d'énergie !"
        // 2. Sinon : cible.RecevoirDegats(Attaque * 2, TypeDegat.Physique)
        // 3. Renvoyer un message avec les dégâts infligés.
        throw new NotImplementedException();
    }
}
