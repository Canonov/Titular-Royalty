namespace TitularRoyalty.Titles.Defs;

/// <summary>Provides an ordered preset copied into the game when selected.</summary>
public class RealmTypeDef : Def
{
    public string iconPath;
    public TitleIconSetDef iconSet;
    internal TitleIconSetDef PreviewSet => TitleIcons.Resolve(iconSet);
    public List<TitleDesign> titles = [];
}
