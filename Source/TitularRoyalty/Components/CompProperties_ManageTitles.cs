namespace TitularRoyalty;

/// <summary>Connects throne XML and its icon path to the management component.</summary>
public class CompProperties_ManageTitles : CompProperties
{
    [NoTranslate, UsedImplicitly]
    public string managetitlesIconPath;

    public CompProperties_ManageTitles()
    {
        compClass = typeof(Comp_ManageTitles);
    }
}
