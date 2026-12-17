// Responsable : Abdelhakim (Monde et partie)

using Embervault.Core.Personnages;

namespace Embervault.Core.Monde;

/// <summary>
/// Une case de la carte. Elle peut contenir un envahisseur ou une caisse.
/// </summary>
public class Case
{
    public int X { get; }
    public int Y { get; }
    public TypeCase Type { get; private set; }
    public Envahisseur? Envahisseur { get; private set; }
    public Caisse? Caisse { get; private set; }

    public bool EstFranchissable => Type != TypeCase.Mur;

    public Case(int x, int y, TypeCase type)
    {
        X = x;
        Y = y;
        Type = type;
    }

    public void PlacerEnvahisseur(Envahisseur envahisseur) => Envahisseur = envahisseur;
    public void RetirerEnvahisseur() => Envahisseur = null;

    public void PlacerCaisse(Caisse caisse) => Caisse = caisse;
    public void RetirerCaisse() => Caisse = null;

    /// <summary>Une porte ouverte devient une case de sol.</summary>
    public void OuvrirPorte()
    {
        // TODO (Personne 3) : si Type est Porte, le changer en Sol.
        if (Type == TypeCase.Porte)
        {
            Type = TypeCase.Sol;
        }
    }
}
