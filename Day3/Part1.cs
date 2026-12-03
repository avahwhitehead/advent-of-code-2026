using Xunit.Abstractions;

namespace Day3;

public class Part1 {
	private readonly ITestOutputHelper _testOutputHelper;

	public Part1(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
	}

	public int Solve(bool[][] input) {
		var count = 0;

		for (var row = 0; row < input.Length; row++) {
			for (var col = 0; col < input[row].Length; col++) {
				if (!input[row][col]) {
					continue;
				}

				var smallestOffset = Math.Min(input.Length - row, input[row].Length - col);

				for (var i = 1; i < smallestOffset; i++) {
					if (IsSquare(input, row, col, i)) {
						count++;
					}
				}
			}
		}

		return count;
	}

	private bool IsSquare(bool[][] treeMap, int row, int col, int offset) {
		return
			treeMap[row][col]
			&& treeMap[row + offset][col]
			&& treeMap[row][col + offset]
			&& treeMap[row + offset][col + offset];
	}
}
