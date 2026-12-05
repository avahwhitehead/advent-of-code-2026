using Newtonsoft.Json;
using Xunit.Abstractions;

namespace Day5.Tests;

public class Part1Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly Part1 _target;
	private readonly InputParser _inputParser;

	public Part1Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;

		_inputParser = new InputParser();

		_target = new Part1();
	}

	[Fact]
	public void Example1_InputParser() {
		// Arrange
		var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";

		var expectedResult = new IButtonOperation[] {
			new DigitButtonOperation(9),
			new MultiplyButtonOperation(9),
			new DivideButtonOperation(2),
			new DigitSwapOperation('1', '9'),
			new OctalButtonOperation(),
			new BackspaceButtonOperation(),
		};

		// Act
		var parsedInput = _inputParser.ParseInput(input);

		// Assert
		Assert.Equal(expectedResult, parsedInput);
	}

	[Fact]
	public void Example1_Values() {
		// Arrange
		var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
		var parsedInput = _inputParser.ParseInput(input);

		var expectedResult = new List<int> { 0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, 49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999 };

		// Act
		var result = _target.GenerateAllValues(parsedInput).ToList();

		// Assert
		_testOutputHelper.WriteLine("Expected:");
		_testOutputHelper.WriteLine(JsonConvert.SerializeObject(expectedResult));
		_testOutputHelper.WriteLine("Actual:");
		_testOutputHelper.WriteLine(JsonConvert.SerializeObject(result));

		Assert.Equal(expectedResult, result);
	}

	[Fact]
	public void Example1_Total() {
		// Arrange
		var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
		var parsedInput = _inputParser.ParseInput(input);

		const int expectedResult = 4268;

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
