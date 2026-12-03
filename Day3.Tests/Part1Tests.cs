using Xunit.Abstractions;

namespace Day3.Tests;

public class Part1Tests {
	private readonly ITestOutputHelper _testOutputHelper;

	private readonly InputParser _inputParser;
	private readonly Part1 _target;

	public Part1Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;

		_inputParser = new InputParser();

		_target = new Part1(testOutputHelper);
	}

	[Fact]
	public void Example1() {
		// Arrange
		const int expected = 1;

		var inputString = @"
#...#
.....
.....
.....
#...#";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example2() {
		// Arrange
		const int expected = 1;

		var inputString = @"
.#..#
.....
.....
.#..#
.....";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example3() {
		// Arrange
		const int expected = 1;

		var inputString = @"
.....
.....
.##..
.##..
.....";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example4() {
		// Arrange
		const int expected = 1;

		var inputString = @"
#.###
.##.#
##.##
.#.#.
.##.#";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example5() {
		// Arrange
		const int expected = 2;

		var inputString = @"
#..#
.##.
.##.
#..#";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example6() {
		// Arrange
		const int expected = 2;

		var inputString = @"
#...#
.....
..#.#
.....
#.#.#";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example7() {
		// Arrange
		const int expected = 2;

		var inputString = @"
#...#..
.......
..#...#
.......
#...#..
.......
..#...#";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example8() {
		// Arrange
		const int expected = 2;

		var inputString = @"
.##..
.##.#
.....
#.##.
..##.";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example9() {
		// Arrange
		const int expected = 5;

		var inputString = @"
#.#.#
.....
#.#.#
.....
#.#.#";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example10() {
		// Arrange
		const int expected = 30;

		var inputString = @"
#####
#####
#####
#####
#####";
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Input() {
		// Arrange
		var inputString = File.ReadAllText("input.txt");
		var input = _inputParser.ParseInput(inputString);

		// Act
		var result = _target.Solve(input);

		// Assert
		_testOutputHelper.WriteLine(result.ToString());
	}
}
