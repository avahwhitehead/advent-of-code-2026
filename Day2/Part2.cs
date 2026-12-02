namespace Day2;

public class Part2() {
	public int Solve(string instructions) {
		var uniqueWaypoints = Enum.GetValuesAsUnderlyingType<Waypoint>().Length;

		var seenWaypoints = new HashSet<Waypoint>([Waypoint.Red]);
		var totalDistance = 0;

		foreach (var instruction in instructions) {
			var waypoint = WaypointExtensions.FromChar(instruction);

			// Keep track of waypoints that exist in the instructions
			if (!seenWaypoints.Add(waypoint)) {
				// If we have already seen this instruction
				// Then add a known distance of 6 (maximum)
				totalDistance += uniqueWaypoints;
			}
		}

		// Now, starting from red, at each join we want to skip to the next farthest waypoint
		var order = seenWaypoints.AsEnumerable().Where(w => w != Waypoint.Red).OrderByDescending(v => (int)v).ToList();

		// Figure out the distances for this set of waypoint instructions
		var startWaypoint = Waypoint.Red;
		var extraDistance = 0;
		foreach (var waypoint in order) {
			extraDistance += GetDistance(startWaypoint, waypoint);
			startWaypoint = waypoint;
		}

		// Now return the total plus the distance at the boundaries
		return totalDistance + extraDistance;
	}

	private int GetDistance(Waypoint current, Waypoint next) {
		var dist = next - current;

		if (dist <= 0) {
			dist += 6;
		}

		return dist;
	}

}
