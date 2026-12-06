using System.Diagnostics;
using Xunit.Abstractions;

namespace Day6;

public class Part2 {
	private readonly ITestOutputHelper _testOutputHelper;

	private bool _doDebugLogging = true;

	public Part2(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
	}

	public Coordinate Solve(
		AdjacencyListContainer adjacencyList,
		Dictionary<int, Coordinate> knownPositions,
		int vertexToLocate,
		bool doDebugLogging = false
	) {
		_doDebugLogging = doDebugLogging;

		var grid = ConvertAdjacencyListToGrid(adjacencyList);

		var res = TransformGridUntilFound(grid, knownPositions);

		DisplayGrid("Found grid:", res);

		if (res == null) {
			throw new Exception("Could not find solution");
		}

		var vertexToCheck = knownPositions.First().Key;
		var coordinatesOffset = GetOffsetFromKnownCoords(res, vertexToCheck, knownPositions[vertexToCheck]);

		var actualCoords = FindVertexInGrid(res, vertexToLocate);

		var coordinate = new Coordinate(actualCoords.X + coordinatesOffset.X, actualCoords.Y + coordinatesOffset.Y);

		_testOutputHelper.WriteLine($"Offset: {coordinate}");

		foreach (var (vertex, offsetCoords) in knownPositions) {
			var normalisedCoords = new Coordinate(offsetCoords.X - coordinatesOffset.X, offsetCoords.Y - coordinatesOffset.Y);

			var foundCoords = FindVertexInGrid(grid, vertex);

			_testOutputHelper.WriteLine($"{vertex}: {offsetCoords} -> {normalisedCoords} (found {foundCoords}) | {grid[normalisedCoords.Y][normalisedCoords.X]}");
		}

		return coordinate;
	}

	private int[][] ConvertAdjacencyListToGrid(AdjacencyListContainer adjacencyList) {
		var sideLength = (int)Math.Floor(Math.Sqrt(adjacencyList.GetAllVertices().Count));

		var grid = new int[sideLength][];
		for (var i = 0; i < sideLength; i++) {
			grid[i] = new int[sideLength];
		}

		DisplayGrid("Before Place:", grid);

		var placedVertices = PlaceBordersOnGrid(grid, adjacencyList);

		DisplayGrid("After Borders:", grid);

		PlaceInnerElementsOnGrid(grid, adjacencyList, placedVertices);

		DisplayGrid("Final:", grid);

		return grid;
	}

	private HashSet<int> PlaceBordersOnGrid(int[][] grid, AdjacencyListContainer adjacencyList) {
		// Start from any corner
		var firstCorner = adjacencyList.GetAllVertices()
			.FirstOrDefault(adjacencyList.IsCornerVertex);

		var placedVertices = new HashSet<int>();

		var verticesToPlace = new Queue<int>([firstCorner]);

		foreach (var coord in GetOuterCoords(grid.Length)) {
			var currentVertex = verticesToPlace.Dequeue();
			grid[coord.Y][coord.X] = currentVertex;
			placedVertices.Add(currentVertex);

			// Get next vertex or corner
			var nextVertex = adjacencyList
				.GetAdjacentVertices(currentVertex)
				.Where(adjacencyList.IsBorderVertexOrCorner)
				.Where(v => !placedVertices.Contains(v))
				.Cast<int?>()
				.FirstOrDefault(defaultValue: null);

			if (nextVertex.HasValue) {
				verticesToPlace.Enqueue(nextVertex.Value);
			}
		}

		return placedVertices;
	}

	private void PlaceInnerElementsOnGrid(
		int[][] grid,
		AdjacencyListContainer adjacencyList,
		HashSet<int> placedVertices
	) {
		for (var y = 1; y < grid.Length - 1; y++) {
			for (var x = 1; x < grid.Length - 1; x++) {
				var left = grid[y][x - 1];
				var above = grid[y - 1][x];

				var intersection = adjacencyList.GetAdjacentVertices(left, above)
					.Where(pla => !placedVertices.Contains(pla))
					.ToList();

				Debug.Assert(intersection.Count == 1);

				grid[y][x] = intersection.First();

				placedVertices.Add(grid[y][x]);
			}
		}
	}

	private int[][] RotateGridRight(int[][] grid) {
		var sideLength = grid.Length;
		var result = new int[sideLength][];
		for (var i = 0; i < sideLength; i++) {
			result[i] = new int[sideLength];
		}

		for (var r = 0; r < sideLength; r++) {
			for (var c = 0; c < sideLength; c++) {
				result[r][c] = grid[sideLength - 1 - c][r];
			}
		}

		return result;
	}

	private int[][] FlipGridAroundVertical(int[][] grid) {
		var sideLength = grid.Length;
		var result = new int[sideLength][];
		for (var i = 0; i < sideLength; i++) {
			result[i] = new int[sideLength];
		}

		for (var col = 0; col < sideLength; col++) {
			for (var row = sideLength - 1; row >= 0; row--) {
				result[col][sideLength - row - 1] = grid[col][row];
			}
		}

		return result;
	}

	private IEnumerable<Coordinate> GetOuterCoords(int sideLength) {
		var currentColumn = 0;
		var currentRow = 0;

		var currentDirection = Direction.Right;

		do {
			yield return new Coordinate(currentColumn, currentRow);

			if (currentDirection == Direction.Right) {
				if (currentColumn + 1 < sideLength) {
					currentColumn++;
				} else {
					currentDirection = Direction.Down;
					currentRow++;
				}
			} else if (currentDirection == Direction.Down) {
				if (currentRow + 1 < sideLength) {
					currentRow++;
				} else {
					currentDirection = Direction.Left;
					currentColumn--;
				}
			} else if (currentDirection == Direction.Left) {
				if (currentColumn > 0) {
					currentColumn--;
				} else {
					currentDirection = Direction.Up;
					currentRow--;
				}
			} else if (currentDirection == Direction.Up) {
				if (currentRow > 0) {
					currentRow--;
				} else {
					currentDirection = Direction.Right;
					currentColumn++;
				}
			}
		} while (!(currentRow == 0 && currentColumn == 0));
	}

	private bool DoPositionsAlign(int[][] grid, Dictionary<int, Coordinate> knownCoords) {
		var vertexToCheck = knownCoords.First().Key;
		var coordinatesOffset = GetOffsetFromKnownCoords(grid, vertexToCheck, knownCoords[vertexToCheck]);

		foreach (var (vertex, coords) in knownCoords) {
			var offsetCoords = new Coordinate(coords.X - coordinatesOffset.X, coords.Y - coordinatesOffset.Y);

			if (offsetCoords.X < 0 || offsetCoords.X >= grid.Length) return false;
			if (offsetCoords.Y < 0 || offsetCoords.Y >= grid.Length) return false;

			if (grid[offsetCoords.Y][offsetCoords.X] != vertex) return false;
		}

		return true;
	}

	private Coordinate GetOffsetFromKnownCoords(int[][] grid, int vertex, Coordinate offsetCoordinates) {
		var cordsInGrid = FindVertexInGrid(grid, vertex);

		return new Coordinate(offsetCoordinates.X - cordsInGrid.X, offsetCoordinates.Y - cordsInGrid.Y);
	}

	private Coordinate FindVertexInGrid(int[][] grid, int vertex) {
		for (int col = 0; col < grid.Length; col++) {
			for (int row = 0; row < grid.Length; row++) {
				if (grid[col][row] == vertex) {
					return new Coordinate(row, col);
				}
			}
		}

		throw new ArgumentException($"Vertex {vertex} not found in grid");
	}

	private int[][] TransformGridUntilFound(int[][] grid, Dictionary<int, Coordinate> knownCoords) {
		for (var i = 0; i < 4; i++) {
			DisplayGrid($"Testing Rotation {i}", grid);

			if (DoPositionsAlign(grid, knownCoords)) {
				return grid;
			}

			grid = RotateGridRight(grid);
		}

		grid = FlipGridAroundVertical(grid);

		for (var i = 0; i < 4; i++) {
			DisplayGrid($"Testing Flipped Rotation {i}", grid);

			if (DoPositionsAlign(grid, knownCoords)) {
				return grid;
			}

			grid = RotateGridRight(grid);
		}

		throw new Exception("Could not find a solution");
	}

	private enum Direction {
		Right,
		Down,
		Left,
		Up
	}

	private void DisplayGrid(string caption, int[][]? grid) {
		if (!_doDebugLogging) return;

		_testOutputHelper.WriteLine(caption);

		if (grid == null) {
			_testOutputHelper.WriteLine("[null]");
		} else {
			foreach (var row in grid) {
				_testOutputHelper.WriteLine(string.Join(" | ", row.Select(v => v.ToString("D2"))));
			}
		}
		_testOutputHelper.WriteLine("--------");
	}
}
