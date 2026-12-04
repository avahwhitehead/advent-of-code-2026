using Xunit.Abstractions;

namespace Day4.Tests;

public class Part1Tests {
	private readonly ITestOutputHelper _testOutputHelper;

	private readonly Part1 _target;

	public Part1Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
		_target = new Part1();
	}

	[Fact]
	public void Example1() {
		// Arrange
		var input = "rgbrgbrgbr";
		const int expected = 3;

		// Act
		var result = _target.Solve([input]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example2() {
		// Arrange
		var input = "?rv";
		const int expected = 2;

		// Act
		var result = _target.Solve([input]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example3() {
		// Arrange
		var input = "o??v???y";
		const int expected = 5;

		// Act
		var result = _target.Solve([input]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example4() {
		// Arrange
		var input = "??bg?v??";
		const int expected = 4;

		// Act
		var result = _target.Solve([input]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example5() {
		// Arrange
		var input = "??b?????";
		const int expected = 1;

		// Act
		var result = _target.Solve([input]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example6() {
		// Arrange
		var input = "???";
		const int expected = 1;

		// Act
		var result = _target.Solve([input]);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Example_Total() {
		// Arrange
		var input = @"
rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???
";
		const int expected = 16;

		var parsedInput = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

		// Act
		var result = _target.Solve(parsedInput);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Input() {
		// Arrange
		var inputString = File.ReadAllText("input.txt");
		var input = inputString.Split('\n', StringSplitOptions.RemoveEmptyEntries);

		// Act
		var result = _target.Solve(input);

		// Assert
		_testOutputHelper.WriteLine(result.ToString());
	}
}
