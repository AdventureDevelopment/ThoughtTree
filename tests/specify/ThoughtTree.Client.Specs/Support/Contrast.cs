namespace ThoughtTree.Client.Specs.Support;

public static class Contrast
{
    private const double Flare = 0.05;

    public static double Between(IReadOnlyList<double> foreground, IReadOnlyList<double> background)
    {
        var lighter = Math.Max(Luminance(foreground), Luminance(background));
        var darker = Math.Min(Luminance(foreground), Luminance(background));
        return (lighter + Flare) / (darker + Flare);
    }

    private static double Luminance(IReadOnlyList<double> channels) =>
        (0.2126 * Linear(channels[0])) + (0.7152 * Linear(channels[1])) + (0.0722 * Linear(channels[2]));

    private static double Linear(double channel)
    {
        var share = channel / 255;
        return share <= 0.03928 ? share / 12.92 : Math.Pow((share + 0.055) / 1.055, 2.4);
    }
}
