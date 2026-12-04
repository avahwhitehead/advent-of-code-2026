namespace Day4;

public class Part1 {
	private const int UnknownValue = '?';

	public int Solve(string[] input) {
		var total = 0;

		foreach (var pattern in input) {
			for (int modulus = 1; modulus <= pattern.Length; modulus++) {
				if (TestPattern(pattern, modulus)) {
					total += modulus;
					break;
				}
			}
		}

		return total;
	}

	public bool TestPattern(string pattern, int modulus) {
		var arr = new char[modulus];

		for (var i = 0; i < modulus; i++) {
			arr[i] = pattern[i];
		}

		for (var i = 1; i < pattern.Length; i++) {
			if (arr[i % modulus] == pattern[i]) continue;

			if (pattern[i] == UnknownValue) {
				continue;
			}

			if (arr[i % modulus] == UnknownValue) {
				arr[i % modulus] = pattern[i];
				continue;
			}

			return false;
		}

		return true;
	}
}
