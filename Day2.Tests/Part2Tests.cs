using Xunit.Abstractions;

namespace Day2.Tests;

public class Part2Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly Part2 _target;

	public Part2Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
		_target = new Part2();
	}

	[Fact]
	public void Solve_Example1() {
		// Arrange
		var program = "rybryb";
		const int expected = 32;

		// Act
		var actual = _target.Solve(program);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Solve_Example2() {
		// Arrange
		var program = "vrvbvg";
		const int expected = 33;

		// Act
		var actual = _target.Solve(program);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Solve_Example3() {
		// Arrange
		var program = "groovyyoyo";
		const int expected = 55;

		// Act
		var actual = _target.Solve(program);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Solve_Example4() {
		// Arrange
		var program = "roygbvroygbvroygbv";
		const int expected = 103;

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
