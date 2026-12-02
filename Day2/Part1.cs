namespace Day2;

public class Part1 {
	public int Solve(string instructions) {
		var currentWaypoint = Waypoint.Red;

		var totalDistance = 0;

		foreach (char instruction in instructions) {
			var nextWaypoint = WaypointExtensions.FromChar(instruction);

			var distance = GetDistance(currentWaypoint, nextWaypoint);

			totalDistance += distance;

			currentWaypoint = nextWaypoint;
		}

		return totalDistance;
	}

	private int GetDistance(Waypoint current, Waypoint next) {
		var dist = next - current;

		if (dist <= 0) {
			dist += 6;
		}

		return dist;
	}
}
