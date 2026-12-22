namespace AI.EHR.Documents.Domain.ValueObjects;

public sealed record BoundingBox
{
    public double X { get; }

    public double Y { get; }

    public double Width { get; }

    public double Height { get; }


    public BoundingBox(
        double x,
        double y,
        double width,
        double height)
    {
        if (!double.IsFinite(x) ||
            !double.IsFinite(y) ||
            !double.IsFinite(width) ||
            !double.IsFinite(height))
        {
            throw new ArgumentException(
                "Coordinates must be finite numbers.");
        }

        if (x < 0 || y < 0 ||
            width <= 0 || height <= 0 ||
            x + width > 1 ||
            y + height > 1)
        {
            throw new ArgumentException(
                "Bounding box must fit inside the page.");
        }

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }
}