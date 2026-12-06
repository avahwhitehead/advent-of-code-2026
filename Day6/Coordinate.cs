namespace Day6;

public class Coordinate {
	public int X { get; }
	public int Y { get; }

	public Coordinate(int x, int y) {
		X = x;
		Y = y;
	}

	public override bool Equals(object? obj) {
		if (obj is not Coordinate other) return false;
		return X == other.X && Y == other.Y;
	}

	public override int GetHashCode() {
		return HashCode.Combine(X, Y);
	}

	public override string ToString() {
		return $"{X},{Y}";
	}
}
