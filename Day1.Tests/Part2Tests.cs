using Xunit.Abstractions;

namespace Day1.Tests;

public class Part2Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly Part2 _target;

	public Part2Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
		_target = new Part2();
	}

	[Fact]
	public void SolvePart2_Example1() {
		// Arrange
		var input = "57 57 55 57 76 78 57 45 43 78 43 76 43 78 57 45 57 76 43 43 76";
		var splitInput = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			.Select(int.Parse)
			.ToList();

		// Act
		var res = _target.SolvePart2(splitInput);

		// Assert
		Assert.Equal(193050, res);
	}

	[Fact]
	public void Input() {
		// Arrange
		var splitInput = File.ReadLines("input.txt")
			.Select(int.Parse)
			.ToList();

		// Act
		var res = _target.SolvePart2(splitInput);

		// Assert
		_testOutputHelper.WriteLine(res.ToString());
	}
}
