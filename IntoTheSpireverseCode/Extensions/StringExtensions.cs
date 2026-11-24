namespace IntoTheSpireverse.IntoTheSpireverseCode.Extensions;

//Mostly utilities to get asset paths.
public static class StringExtensions
{
    public static string ImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", path);
    }

    public static string CardImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "card_portraits", path);
    }

    public static string BigCardImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "card_portraits", "big", path);
    }

    public static string PowerImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "powers", path);
    }

    public static string BigPowerImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "powers", "big", path);
    }

    public static string RelicImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "relics", path);
    }

    public static string BigRelicImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "relics", "big", path);
    }

    public static string CharacterUiPath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "charui", path);
    }

    public static string GranitecladPath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "characters", "shadowironclad", path);
    }

    public static string ShadowRegentPath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "characters", "shadowregent", path);
    }

    public static string ShadowSilentPath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "characters", "shadowsilent", path);
    }

    public static string SpectrobinderPath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "characters", "spectrobinder", path);
    }

    public static string PotionImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "potions", path);
    }

    public static string EnchantmentImagePath(this string path)
    {
        return Path.Join(MainFile.ModId, "images", "enchantments", path);
    }
}
