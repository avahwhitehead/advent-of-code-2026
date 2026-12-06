using Xunit.Abstractions;

namespace Day6.Tests;

public class Part2Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly InputParser _inputParser;
	private readonly Part2 _target;

	public Part2Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;

		_inputParser = new InputParser();
		_target = new Part2(testOutputHelper);
	}

	// Example 1:
	// 4--9--2
	// |  |  |
	// 1--6--5
	// |  |  |
	// 3--8--7

	[Fact]
	public void Example1_3x3_Result() {
		// Arrange
		var input = @"
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
";
		var parsedInput = _inputParser.ParseInputToAdjacencyList(input);

		const int vertexToLocate = 7;

		var knownCoords = new Dictionary<int, Coordinate> {
			[1] = new(11, 20),
			[2] = new(10, 22),
			[3] = new(12, 20),
		};

		var expected = new Coordinate(12, 22);

		// Act
		var actual = _target.Solve(parsedInput, knownCoords, vertexToLocate);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Input() {
		var input = File.ReadAllText("input.txt");
		var parsedInput = _inputParser.ParseInputToAdjacencyList(input);

		const int vertexToLocate = 2026;

		var knownCoords = new Dictionary<int, Coordinate> {
			[1] = new(47, 30),
			[2] = new(29, 59),
			[3] = new(56, 35),
		};

		var actual = _target.Solve(parsedInput, knownCoords, vertexToLocate, doDebugLogging: false);

		_testOutputHelper.WriteLine($"Solution: {actual}");
	}
}
