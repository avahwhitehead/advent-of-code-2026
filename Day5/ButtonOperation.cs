namespace Day5;

public interface IButtonOperation {
	int PerformOperation(int value);
}

public class DigitButtonOperation : IButtonOperation {
	private readonly int _digit;

	public DigitButtonOperation(int digit) {
		_digit = digit;
	}

	public int PerformOperation(int value) {
		return (value * 10) + _digit;
	}

	public override string ToString() {
		return $"[{_digit}]";
	}

	public override bool Equals(object? obj) {
		return obj is DigitButtonOperation other && _digit == other._digit;
	}

	public override int GetHashCode() {
		return _digit.GetHashCode();
	}
}

public class MultiplyButtonOperation : IButtonOperation {
	private readonly int _value;

	public MultiplyButtonOperation(int value) {
		_value = value;
	}

	public int PerformOperation(int value) {
		return value * _value;
	}

	public override string ToString() {
		return $"[*{_value}]";
	}

	public override bool Equals(object? obj) {
		return obj is MultiplyButtonOperation other && _value == other._value;
	}

	public override int GetHashCode() {
		return _value.GetHashCode();
	}
}

public class DivideButtonOperation : IButtonOperation {
	private readonly int _value;

	public DivideButtonOperation(int value) {
		_value = value;
	}

	public int PerformOperation(int value) {
		return value / _value;
	}

	public override string ToString() {
		return $"[/{_value}]";
	}

	public override bool Equals(object? obj) {
		return obj is DivideButtonOperation other && _value == other._value;
	}

	public override int GetHashCode() {
		return _value.GetHashCode();
	}
}

public class DigitSwapOperation : IButtonOperation {
	private readonly char _fromChar;
	private readonly char _toChar;

	public DigitSwapOperation(char fromChar, char toChar) {
		_fromChar = fromChar;
		_toChar = toChar;
	}

	public int PerformOperation(int value) {
		var valueString = value.ToString();
		valueString = valueString.Replace(_fromChar, _toChar);
		return int.Parse(valueString);
	}

	public override string ToString() {
		return $"[{_fromChar} -> {_toChar}]";
	}

	public override bool Equals(object? obj) {
		return obj is DigitSwapOperation other && _fromChar == other._fromChar && _toChar == other._toChar;
	}

	public override int GetHashCode() {
		return HashCode.Combine(_fromChar, _toChar);
	}
}

public class BackspaceButtonOperation : IButtonOperation {
	public int PerformOperation(int value) {
		return value / 10;
	}

	public override string ToString() {
		return "[bksp]";
	}

	public override bool Equals(object? obj) {
		return obj is BackspaceButtonOperation;
	}

	public override int GetHashCode() {
		return 0;
	}
}

public class OctalButtonOperation : IButtonOperation {
	public int PerformOperation(int value) {
		var octalRep = Convert.ToString(value, 8);
		return int.Parse(octalRep);
	}

	public override string ToString() {
		return "[oct]";
	}

	public override bool Equals(object? obj) {
		return obj is OctalButtonOperation;
	}

	public override int GetHashCode() {
		return 0;
	}
}
