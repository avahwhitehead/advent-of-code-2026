namespace Day5.Tests;

public class ButtonOperationTests {
	[Theory]
	[InlineData(0, 5, 5)]
	[InlineData(5, 1, 51)]
	public void DigitButtonOperation_ShouldReturnCorrectValue(int currVal, int buttonValue, int expected) {
		var buttonOperation = new DigitButtonOperation(buttonValue);
		var result = buttonOperation.PerformOperation(currVal);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(5, 0, 0)]
	[InlineData(5, 1, 5)]
	[InlineData(9, 9, 81)]
	public void MultiplyButtonOperation_ShouldReturnCorrectValue(int currVal, int buttonValue, int expected) {
		var buttonOperation = new MultiplyButtonOperation(buttonValue);
		var result = buttonOperation.PerformOperation(currVal);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(0,5, 0)]
	[InlineData(9, 9, 1)]
	[InlineData(25, 5, 5)]
	public void DivideButtonOperation_ShouldReturnCorrectValue(int currVal, int buttonValue, int expected) {
		var buttonOperation = new DivideButtonOperation(buttonValue);
		var result = buttonOperation.PerformOperation(currVal);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(0, '0', '1', 1)]
	[InlineData(9, '9', '0', 0)]
	[InlineData(573, '5', '0', 73)]
	[InlineData(577, '7', '6', 566)]
	public void DigitSwapOperation_ShouldReturnCorrectValue(int currVal, char fromChar, char toChar, int expected) {
		var buttonOperation = new DigitSwapOperation(fromChar, toChar);
		var result = buttonOperation.PerformOperation(currVal);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(10, 12)]
	[InlineData(36, 44)]
	[InlineData(255, 377)]
	public void OctalOperation_ShouldReturnCorrectValue(int currVal, int expected) {
		var buttonOperation = new OctalButtonOperation();
		var result = buttonOperation.PerformOperation(currVal);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(10, 1)]
	[InlineData(36, 3)]
	[InlineData(255, 25)]
	public void BackspaceOperation_ShouldReturnCorrectValue(int currVal, int expected) {
		var buttonOperation = new BackspaceButtonOperation();
		var result = buttonOperation.PerformOperation(currVal);
		Assert.Equal(expected, result);
	}
}
