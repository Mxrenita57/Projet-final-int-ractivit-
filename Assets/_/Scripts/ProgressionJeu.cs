
public static class ProgressionJeu
{
    public static bool bureauVisite = false;
    public static bool analyseurObtenu = false;

    public static void VisiteBureau()
    {
        bureauVisite = true;
    }

    public static void ObtenirAnalyseur()
    {
        analyseurObtenu = true;
    }

    public static void Reinitialiser()
    {
        bureauVisite = false;
        analyseurObtenu = false;
    }
}


