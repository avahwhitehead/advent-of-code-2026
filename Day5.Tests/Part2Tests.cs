using Xunit.Abstractions;

namespace Day5.Tests;

public class Part2Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly Part2 _target;
	private readonly InputParser _inputParser;

	public Part2Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;

		_inputParser = new InputParser();

		_target = new Part2();
	}

	[Fact]
	public void Example1_Total() {
		// Arrange
		var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
		var parsedInput = _inputParser.ParseInput(input);

		const int expectedResult = 35332647;

		// Act
		var result = _target.Solve(parsedInput);

		// Assert
		Assert.Equal(expectedResult, result);
	}

	[Fact]
	public void Input() {
		// Arrange
		var input = File.ReadAllText("input.txt").Trim(' ', '\n', '\r');
		var parsedInput = _inputParser.ParseInput(input);

		// Act
		var result = _target.Solve(parsedInput);

		// Assert
		_testOutputHelper.WriteLine(result.ToString());
	}
}
