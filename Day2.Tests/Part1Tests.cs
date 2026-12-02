using Xunit.Abstractions;

namespace Day2.Tests;

public class Part1Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly Part1 _target;

	public Part1Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
		_target = new Part1();
	}

	[Fact]
	public void Solve_Example1() {
		// Arrange
		var program = "roygbv";
		const int expected = 11;

		// Act
		var actual = _target.Solve(program);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Solve_Example2() {
		// Arrange
		var program = "vbgyor";
		const int expected = 30;

		// Act
		var actual = _target.Solve(program);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Solve_Example3() {
		// Arrange
		var program = "vvvvvv";
		const int expected = 35;

		// Act
		var actual = _target.Solve(program);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Input() {
		// Arrange
		var splitInput = File.ReadAllText("input.txt").TrimEnd('\n', '\r', ' ');

		// Act
		var res = _target.Solve(splitInput);

		// Assert
		_testOutputHelper.WriteLine(res.ToString());
	}
}
