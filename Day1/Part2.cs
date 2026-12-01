namespace Day1;

public class Part2 {
	public int SolvePart2(IEnumerable<int> input) {
		var frequencyCounter = new Dictionary<int, int>();

		foreach (var i in input) {
			var count = frequencyCounter.GetValueOrDefault(i, 0);
			frequencyCounter[i] = count + 1;
		}

		return frequencyCounter
			.OrderBy(pair => pair.Value)
			.Select(pair => pair.Key)
			.Take(3)
			.Aggregate(1, (key, total) => total * key);
	}
}
