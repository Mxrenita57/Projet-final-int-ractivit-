
public static class ProgressionJeu
{
    public static bool bureauVisite = false;

    public static void VisiteBureau()
    {
        bureauVisite = true;
    }

    public static void Reinitialiser()
    {
        bureauVisite = false;
    }
}

