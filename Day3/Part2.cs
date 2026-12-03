using Xunit.Abstractions;

namespace Day3;

public class Part2 {
	private readonly ITestOutputHelper _testOutputHelper;

	public Part2(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
	}

	public int Solve(bool[][] input) {
		var count = 0;

		for (var row = 0; row < input.Length; row++) {
			for (var col = 0; col < input[row].Length; col++) {
				// There is no tree at this point
				// So the grid cannot have a square here
				if (!input[row][col]) {
					continue;
				}

				for (var sideLength = 1; sideLength < input.Length; sideLength++) {
					count += CountRotatedSquares(input, row, col, sideLength);
				}
			}
		}

		return count;
	}

	private int CountRotatedSquares(bool[][] treeMap, int row, int col, int sideLength) {
		var count = 0;

		for (var rot = 0; rot < sideLength; rot++) {
			// Catch any out of range conditions before the checks start
			// This saves a lot of overhead on exception handling
			if (row + sideLength >= treeMap.Length) continue;
			if (col + sideLength - rot >= treeMap[row].Length) continue;
			if (rot > col) continue;

			// This will be the top-left point
			// It will move right during rotation
			// But we want this to remain fixed, so everything else moves left
			(int Row, int Col) topLeft = (row, col);
			if (!treeMap[topLeft.Row][topLeft.Col]) continue;

			// This will be the top-right point
			// It will move down during rotation
			// And left to cancel out the movement of the top-left point
			(int Row, int Col) topRight = (row + rot, col + sideLength - rot);
			if (!treeMap[topRight.Row][topRight.Col]) continue;

			// This will be the bottom-left point
			// It will move up during rotation
			// And left to cancel out the movement of the top-left point
			(int Row, int Col) bottomLeft = (row + sideLength - rot, col - rot);
			if (!treeMap[bottomLeft.Row][bottomLeft.Col]) continue;

			// This will be the bottom-right point
			// It will move left during rotation
			// And left again to cancel out the movement of the top-left point
			(int Row, int Col) bottomRight = (row + sideLength, col + sideLength - rot - rot);

			if (!treeMap[bottomRight.Row][bottomRight.Col]) continue;

			count++;
		}

		return count;
	}
}
