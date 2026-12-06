namespace Day6;

public class InputParser {
	public Dictionary<int,List<int>> ParseInput(string input) {
		var lines = input.Split("\n", StringSplitOptions.RemoveEmptyEntries);

		var res = new Dictionary<int,List<int>>();
		foreach (var line in lines) {
			var parts = line.Split("-");
			var vertexNumber = int.Parse(parts[0]);

			var joinedVertices = parts[1].Split(",", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
			res[vertexNumber] = joinedVertices;
		}
		return res;
	}

	public AdjacencyListContainer ParseInputToAdjacencyList(string input) {
		var parsedInput = ParseInput(input);

		var adjacencyList = AdjacencyListContainer.BuildAdjacencyList(parsedInput);
		return adjacencyList;
	}
}
