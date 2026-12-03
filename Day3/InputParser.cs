namespace Day3;

public class InputParser {
	private const char Tree = '#';

	public bool[][] ParseInput(string input) {
		var lines = input.Split("\n", StringSplitOptions.RemoveEmptyEntries);

		return lines.Select(line => line.Select(c => c == Tree).ToArray()).ToArray();
	}
}
