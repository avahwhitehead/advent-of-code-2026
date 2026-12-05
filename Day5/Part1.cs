namespace Day5;

public class Part1 {
	public int Solve(IButtonOperation[] parsedInput) {
		return GenerateAllValues(parsedInput)
			.Sum();
	}

	public IEnumerable<int> GenerateAllValues(IButtonOperation[] parsedInput) {
		return GenerateValues(0, parsedInput)
			.Distinct()
			.Order();
	}

	private IEnumerable<int> GenerateValues(int initialVal, IButtonOperation[] availableOperations) {
		foreach (var operation1 in availableOperations) {
			var firstVal = operation1.PerformOperation(initialVal);
			yield return firstVal;

			foreach (var operation2 in availableOperations) {
				var secondVal = operation2.PerformOperation(firstVal);
				yield return secondVal;

				foreach (var operation3 in availableOperations) {
					var thirdVal = operation3.PerformOperation(secondVal);

					if (operation1 is DigitButtonOperation && operation2 is OctalButtonOperation && operation3 is DivideButtonOperation) {
						yield return thirdVal;
					}

					yield return thirdVal;
				}
			}
		}
	}
}
