namespace AOC.Helpers;

public record Coordinate(int X, int Y)
{
    public override string ToString()
    {
        return $"({X},{Y})";
    }

    public virtual bool Equals(Coordinate? other)
    {
        return other is not null && X == other.X && Y == other.Y;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public static Coordinate operator +(Coordinate a, Coordinate b) => new(a.X + b.X, a.Y + b.Y);
    public static Coordinate operator +(Coordinate a, (int x, int y) b) => new(a.X + b.x, a.Y + b.y);

    public long DistanceSquared(Coordinate other)
    {
        var dX = X - other.X;
        var dY = Y - other.Y;
        return dX * dX + dY * dY;
    }

    public double DistanceTo(Coordinate other) => Math.Sqrt(DistanceSquared(other));
}

public record Coordinate<T> : Coordinate
{
    public Coordinate(int x, int y, T value) : base(x, y)
    {
        Value = value;
    }
    public T Value { get; protected set; }
}