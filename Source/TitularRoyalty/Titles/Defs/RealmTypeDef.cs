namespace TitularRoyalty.Titles.Defs;

/// <summary>Provides an ordered preset copied into the game when selected.</summary>
public sealed class RealmTypeDef : Def
{
    public string iconPath;
    public List<TitleDesign> titles = [];
}
