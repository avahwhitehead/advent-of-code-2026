using Xunit.Abstractions;

namespace Day4.Tests;

public class Part2Tests {
	private readonly ITestOutputHelper _testOutputHelper;

	private readonly Part1 _target;

	public Part2Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
		_target = new Part1();
	}

	[Fact]
	public void Example1() {
		// Arrange
		var input = @"
rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r
";
		const int expected = 16;

		var parsedInput = input.Replace("\n", "");
		_testOutputHelper.WriteLine(parsedInput);

		// Act
		var result = _target.Solve([parsedInput]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Input() {
		// Arrange
		var inputString = File.ReadAllText("input.txt");
		var parsedInput = inputString.Replace("\n", "");

		// Act
		var result = _target.Solve([parsedInput]);

		// Assert
		_testOutputHelper.WriteLine(result.ToString());
	}
}
