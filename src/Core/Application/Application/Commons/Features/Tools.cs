namespace Application.Commons.Features;

public static class Tools
{
    public static string CutDescription(this string description)
    {
        return description.Length > 20 ? description.Substring(0, Math.Min(20, description.Length - 1)) + "...." : description;
    }
}
