namespace Day2;

public static class WaypointExtensions {
	public static Waypoint FromChar(char c) {
		switch (c) {
			case 'r': return Waypoint.Red;
			case 'o': return Waypoint.Orange;
			case 'y': return Waypoint.Yellow;
			case 'g': return Waypoint.Green;
			case 'b': return Waypoint.Blue;
			case 'v': return Waypoint.Violet;
		}

		throw new ArgumentException($"Value {c} is not a valid waypoint", nameof(c));
	}



	public static string ToString(Waypoint current) {
		switch (current) {
			case Waypoint.Red: return "r";
			case Waypoint.Orange: return "o";
			case Waypoint.Yellow: return "y";
			case Waypoint.Green: return "g";
			case Waypoint.Blue: return "b";
			case Waypoint.Violet: return "v";
		}

		throw new ArgumentException($"Value {current} is not a valid waypoint", nameof(current));
	}
}
