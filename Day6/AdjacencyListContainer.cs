namespace Day6;

public class AdjacencyListContainer {
	private readonly Dictionary<int, HashSet<int>> _adjacencyLists;

	public static AdjacencyListContainer BuildAdjacencyList(Dictionary<int,List<int>> input) {
		var adjacencyList = new AdjacencyListContainer();

		foreach (var (vertex, adjacentVertices) in input) {
			foreach (var adjacent in adjacentVertices) {
				adjacencyList.AddEdge(vertex, adjacent);
			}
		}

		return adjacencyList;
	}

	public AdjacencyListContainer() {
		_adjacencyLists = new();
	}

	public void AddEdge(int a, int b) {
		_adjacencyLists[a] = _adjacencyLists.GetValueOrDefault(a, new HashSet<int>());
		_adjacencyLists[a].Add(b);

		_adjacencyLists[b] = _adjacencyLists.GetValueOrDefault(b, new HashSet<int>());
		_adjacencyLists[b].Add(a);
	}

	public List<int> GetAdjacentVertices(int vertex) {
		return _adjacencyLists[vertex].ToList();
	}

	public List<int> GetAllVertices() {
		return _adjacencyLists.Keys.ToList();
	}

	public IEnumerable<int> GetAdjacentVertices(int vertexA, int vertexB) {
		var adjacentVerticesA = GetAdjacentVertices(vertexA);
		var adjacentVerticesB = GetAdjacentVertices(vertexB);

		return adjacentVerticesA.Intersect(adjacentVerticesB);
	}

	public bool IsBorderVertex(int vertex) {
		return _adjacencyLists[vertex].Count == 3;
	}

	public bool IsCornerVertex(int vertex) {
		return _adjacencyLists[vertex].Count == 2;
	}

	public bool IsBorderVertexOrCorner(int vertex) {
		return IsBorderVertex(vertex) || IsCornerVertex(vertex);
	}
}
