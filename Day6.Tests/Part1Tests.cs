using Xunit.Abstractions;

namespace Day6.Tests;

public class Part1Tests {
	private readonly ITestOutputHelper _testOutputHelper;
	private readonly InputParser _inputParser;
	private readonly Part1 _target;

	public Part1Tests(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;

		_inputParser = new InputParser();
		_target = new Part1(_testOutputHelper);
	}

	// Example 1:
	// 4--9--2
	// |  |  |
	// 1--6--5
	// |  |  |
	// 3--8--7

	[Fact]
	public void Example1_3x3_Parser() {
		// Arrange
		var input = @"
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
";

		var expected = new Dictionary<int, List<int>> {
			[7] = [8],
			[6] = [9, 8],
			[1] = [4, 6],
			[5] = [7, 6, 2],
			[9] = [2, 4],
			[3] = [1],
			[8] = [3],
		};

		// Act
		var parsedInput = _inputParser.ParseInput(input);

		// Assert
		Assert.Equal(expected, parsedInput);
	}

	[Fact]
	public void Example1_3x3_FillDistances() {
		// Arrange
		var input = new Dictionary<int, List<int>> {
			[7] = [8],
			[6] = [9, 8],
			[1] = [4, 6],
			[5] = [7, 6, 2],
			[9] = [2, 4],
			[3] = [1],
			[8] = [3],
		};

		var expected = new Dictionary<int, int> {
			[4] = 0,
			[9] = 0,
			[2] = 0,
			[5] = 0,
			[7] = 0,
			[8] = 0,
			[3] = 0,
			[1] = 0,
			[6] = 1,
		};
		var adjacencyList = AdjacencyListContainer.BuildAdjacencyList(input);

		// Act
		var actual = _target.FillDistances(adjacencyList);

		var expectedString = string.Join(" ", expected.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));
		var actualString = string.Join(" ", actual.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));

		_testOutputHelper.WriteLine("Expected:");
		_testOutputHelper.WriteLine(expectedString);

		_testOutputHelper.WriteLine("Actual:");
		_testOutputHelper.WriteLine(actualString);

		// Assert
		Assert.Equal(expectedString, actualString);
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Example1_3x3_Result() {
		// Arrange
		var input = @"
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
";
		var parsedInput = _inputParser.ParseInputToAdjacencyList(input);

		const int expected = 6;

		// Act
		var actual = _target.Solve(parsedInput);

		// Assert
		Assert.Equal(expected, actual);
	}


	// Example 2:
	// 1--2--3--4--5
	// |  |  |  |  |
	// 16-17-18-19-6
	// |  |  |  |  |
	// 15-24-25-20-7
	// |  |  |  |  |
	// 14-23-22-21-8
	// |  |  |  |  |
	// 13-12-11-10-9

	[Fact]
	public void Example2_5x5_Result() {
		// Arrange
		var input = @"
1-2,16
2-3,17
3-4,18
4-5,19
5-6

16-17,15
17-18,24
18-19,25
19-6,20
6-7

15-24,14
24-25,23
25-20,22
20-7,21
7-8

14-23,13
23-22,12
22-21,11
21-8,10
8-9

13-12
12-11
11-10
10-9
";
		var parsedInput = _inputParser.ParseInputToAdjacencyList(input);

		const int expected = 25;

		// Act
		var actual = _target.Solve(parsedInput);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Example2_5x5_FillDistances() {
		// Arrange

		var input = new Dictionary<int, List<int>> {
			// Row 1
			[1] = [2, 16],
			[2] = [3, 17],
			[3] = [4, 18],
			[4] = [5, 19],
			[5] = [6],

			// Row 2
			[16] = [17,15],
			[17] = [18,24],
			[18] = [19,25],
			[19] = [6,20],
			[6] = [7],

			// Row 3
			[15] = [24,14],
			[24] = [25,23],
			[25] = [20,22],
			[20] = [7,21],
			[7] = [8],

			// Row 4
			[14] = [23,13],
			[23] = [22,12],
			[22] = [21,11],
			[21] = [8,10],
			[8] = [9],

			// Row 5
			[13] = [12],
			[12] = [11],
			[11] = [10],
			[10] = [9],
		};
		var adjacencyList = AdjacencyListContainer.BuildAdjacencyList(input);

		var expected = new Dictionary<int, int>();
		// Vertices at the edge are distance 0
		for (var i = 1; i <= 16; i++) {
			expected[i] = 0;
		}
		// First row in is distance 1
		for (var i = 17; i <= 24; i++) {
			expected[i] = 1;
		}
		// Centre vertex is distance 2
		expected[25] = 2;

		// Act
		var actual = _target.FillDistances(adjacencyList);

		var expectedString = string.Join(" ", expected.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));
		var actualString = string.Join(" ", actual.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));

		_testOutputHelper.WriteLine("Expected:");
		_testOutputHelper.WriteLine(expectedString);

		_testOutputHelper.WriteLine("Actual:");
		_testOutputHelper.WriteLine(actualString);

		// Assert
		Assert.Equal(expectedString, actualString);
		Assert.Equal(expected, actual);
	}

	// Example 3:
	// 01-02-03-04-05-06-07
	// |  |  |  |  |  |  |
	// 24-25-26-27-28-29-08
	// |  |  |  |  |  |  |
	// 23-40-41-42-43-30-09
	// |  |  |  |  |  |  |
	// 22-39-48-49-44-31-10
	// |  |  |  |  |  |  |
	// 21-38-47-46-45-32-11
	// |  |  |  |  |  |  |
	// 20-37-36-35-34-33-12
	// |  |  |  |  |  |  |
	// 19-18-17-16-15-14-13

	[Fact]
	public void Example3_7x7_Result() {
		// Arrange
		var input = @"
1-2,24
2-3,25
3-4,26
4-5,27
5-6,28
6-7,29
7-8

24-25,23
25-26,40
26-27,41
27-28,42
28-29,43
29-8,30
8-9

23-40,22
40-41,39
41-42,48
42-43,49
43-30,44
30-9,31
9-10

22-39,21
39-48,38
48-49,47
49-44,46
44-31,45
31-10,32
10-11

21-38,20
38-47,37
47-46,36
46-45,35
45-32,34
32-11,33
11-12

20-37,19
37-36,18
36-35,17
35-34,16
34-33,15
33-12,14
12-13

19-18
18-17
17-16
16-15
15-14
14-13
";
		var parsedInput = _inputParser.ParseInputToAdjacencyList(input);

		const int expected = 49;

		// Act
		var actual = _target.Solve(parsedInput);

		// Assert
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Example3_7x7_FillDistances() {
		// Arrange

		var input = new Dictionary<int, List<int>> {
			// Row 1
			[1] = [2,24],
			[2] = [3,25],
			[3] = [4,26],
			[4] = [5,27],
			[5] = [6,28],
			[6] = [7,29],
			[7] = [8],

			// Row 2
			[24] = [25,23],
			[25] = [26,40],
			[26] = [27,41],
			[27] = [28,42],
			[28] = [29,43],
			[29] = [8,30],
			[8] = [9],

			// Row 3
			[23] = [40,22],
			[40] = [41,39],
			[41] = [42,48],
			[42] = [43,49],
			[43] = [30,44],
			[30] = [9,31],
			[9] = [10],

			// Row 4
			[22] = [39,21],
			[39] = [48,38],
			[48] = [49,47],
			[49] = [44,46],
			[44] = [31,45],
			[31] = [10,32],
			[10] = [11],

			// Row 5
			[21] = [38,20],
			[38] = [47,37],
			[47] = [46,36],
			[46] = [45,35],
			[45] = [32,34],
			[32] = [11,33],
			[11] = [12],

			// Row 6
			[20] = [37,19],
			[37] = [36,18],
			[36] = [35,17],
			[35] = [34,16],
			[34] = [33,15],
			[33] = [12,14],
			[12] = [13],

			// Row 7
			[19] = [18],
			[18] = [17],
			[17] = [16],
			[16] = [15],
			[15] = [14],
			[14] = [13],
		};
		var adjacencyList = AdjacencyListContainer.BuildAdjacencyList(input);

		var expected = new Dictionary<int, int>();
		// Vertices at the edge are distance 0
		for (var i = 1; i <= 24; i++) {
			expected[i] = 0;
		}
		// First row in is distance 1
		for (var i = 25; i <= 40; i++) {
			expected[i] = 1;
		}
		// Second row in is distance 2
		for (var i = 41; i <= 48; i++) {
			expected[i] = 2;
		}
		// Centre vertex is distance 3
		expected[49] = 3;

		// Act
		var actual = _target.FillDistances(adjacencyList);

		var expectedString = string.Join(" ", expected.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));
		var actualString = string.Join(" ", actual.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));

		_testOutputHelper.WriteLine("Expected:");
		_testOutputHelper.WriteLine(expectedString);

		_testOutputHelper.WriteLine("Actual:");
		_testOutputHelper.WriteLine(actualString);

		// Assert
		Assert.Equal(expectedString, actualString);
		Assert.Equal(expected, actual);
	}

	[Fact]
	public void Input() {
		var input = File.ReadAllText("input.txt");
		var parsedInput = _inputParser.ParseInputToAdjacencyList(input);

		var actual = _target.Solve(parsedInput);

		_testOutputHelper.WriteLine(actual.ToString());

		// Failed answers :(
		Assert.True(actual < 1449);
		Assert.True(actual < 1216);
		Assert.True(actual > 325);
	}
}
