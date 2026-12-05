namespace Day5;

public class InputParser {
	public IButtonOperation[] ParseInput(string input) {
		var charQueue = new Queue<char>(input);

		var res = new List<IButtonOperation>();

		while (charQueue.Count > 0) {
			res.Add(ParseNext(charQueue));
		}

		return res.ToArray();
	}

	private IButtonOperation ParseNext(Queue<char> charQueue) {
		char bracketChar;
		do {
			bracketChar = charQueue.Dequeue();
		} while (bracketChar != '[');

		var currentChar = charQueue.Dequeue();

		if (currentChar == '*') {
			var valChar = charQueue.Dequeue();
			var val = int.Parse(valChar.ToString());

			// Close paren
			charQueue.Dequeue();

			return new MultiplyButtonOperation(val);
		}

		if (currentChar == '/') {
			var valChar = charQueue.Dequeue();
			var val = int.Parse(valChar.ToString());

			// Close paren
			charQueue.Dequeue();

			return new DivideButtonOperation(val);
		}

		if (currentChar == 'o') {
			// "ct]"
			charQueue.Dequeue();
			charQueue.Dequeue();
			charQueue.Dequeue();
			return new OctalButtonOperation();
		}

		if (currentChar == 'b') {
			// "ksp]"
			charQueue.Dequeue();
			charQueue.Dequeue();
			charQueue.Dequeue();
			charQueue.Dequeue();
			return new BackspaceButtonOperation();
		}

		if (IsDigit(currentChar)) {
			// Either close bracket or '-' as part of arrow
			var nextChar = charQueue.Dequeue();
			if (nextChar == ']') {
				return new DigitButtonOperation(int.Parse(currentChar.ToString()));
			}
			// >
			charQueue.Dequeue();
			var replacementChar = charQueue.Dequeue();
			// ]
			charQueue.Dequeue();

			return new DigitSwapOperation(currentChar, replacementChar);
		}

		throw new InvalidOperationException("Invalid input");
	}

	private bool IsDigit(char c) {
		return c >= '0' && c <= '9';
	}
}
