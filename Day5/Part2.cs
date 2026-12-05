namespace Day5;

public class Part2 {
	private const int FourDigits = 9999;

	public int Solve(IButtonOperation[] parsedInput) {
		return GenerateAllValues(parsedInput)
			.Sum();
	}

	public IEnumerable<int> GenerateAllValues(IButtonOperation[] parsedInput) {
		var allValues = new HashSet<int>();

		GenerateValues(0, parsedInput, allValues);

		return allValues
			.Distinct()
			.Order();
	}

	private void GenerateValues(int initialVal, IButtonOperation[] availableOperations, HashSet<int> foundValues) {
		foundValues.Add(initialVal);

		foreach (var nextOp in availableOperations) {
			var resultantValue = nextOp.PerformOperation(initialVal);

			if (resultantValue > FourDigits) {
				continue;
			}

			// Skip loops — skip if already found`
			if (!foundValues.Add(resultantValue)) {
				continue;
			}

			GenerateValues(resultantValue, availableOperations, foundValues);
		}
	}
}
