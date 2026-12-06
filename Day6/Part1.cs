using Xunit.Abstractions;

namespace Day6;

public class Part1 {
	private readonly ITestOutputHelper _testOutputHelper;

	public Part1(ITestOutputHelper testOutputHelper) {
		_testOutputHelper = testOutputHelper;
	}

	public int Solve(AdjacencyListContainer adjacencyList) {
		var vertexDistances = FillDistances(adjacencyList);

		return vertexDistances.MaxBy(kvp => kvp.Value).Key;
	}

	public Dictionary<int, int> FillDistances(AdjacencyListContainer adjacencyList) {
		var vertexDistances = new Dictionary<int, int>();

		// Mark all the vertices at the border of the grid as distance 0
		FillBorderDistances(adjacencyList, vertexDistances);

		// Mark all the vertices inside the grid with their distances
		FillInnerDistances(adjacencyList, vertexDistances);

		return vertexDistances;
	}

	private void FillBorderDistances(AdjacencyListContainer adjacencyList, Dictionary<int, int> vertexDistances) {
		var toVisitQueue = new Queue<int>();
		var visitedSet = new HashSet<int>();

		// Start from any corner
		// A corner has exactly 2 adjacent vertices
		var firstCorner = adjacencyList.GetAllVertices()
			.FirstOrDefault(v => adjacencyList.GetAdjacentVertices(v).Count == 2);
		toVisitQueue.Enqueue(firstCorner);

		while (toVisitQueue.Count > 0) {
			var currentVertex = toVisitQueue.Dequeue();

			// Skip visited vertices
			if (!visitedSet.Add(currentVertex)) {
				continue;
			}

			var adjacentVertices = adjacencyList.GetAdjacentVertices(currentVertex);

			if (adjacentVertices.Count < 2) {
				throw new InvalidOperationException($"Invalid data. Vertex {currentVertex} has less than 2 adjacent vertices");
			}

			// Internal vertices have 4 adjacent vertices.
			if (adjacentVertices.Count == 4) {
				continue;
			}

			// Edges and borders have a distance of 0
			vertexDistances[currentVertex] = 0;

			foreach (var adjacent in adjacentVertices) {
				toVisitQueue.Enqueue(adjacent);
			}
		}
	}

	private void FillInnerDistances(AdjacencyListContainer adjacencyList, Dictionary<int, int> vertexDistances) {
		var toVisitQueue = new PriorityQueue<int, int>();
		var verticesWithKnownDistance = new HashSet<int>(vertexDistances.Keys);

		// Start from any corner
		// A corner has exactly 2 adjacent vertices
		var firstCorner = adjacencyList.GetAllVertices()
			.FirstOrDefault(v => adjacencyList.GetAdjacentVertices(v).Count == 2);

		var firstBorderVertex = adjacencyList.GetAdjacentVertices(firstCorner).First();

		toVisitQueue.Enqueue(firstBorderVertex, 0);

		while (toVisitQueue.Count > 0) {
			var currentVertex = toVisitQueue.Dequeue();
			var adjacentVertices = adjacencyList.GetAdjacentVertices(currentVertex);

			// Get the current vertex distance
			// This is an estimate of the distance from a border at this point
			var currentVertexDistance = vertexDistances[currentVertex];

			// Queue up adjacent vertices to visit
			foreach (var adjacent in adjacentVertices) {
				// This is the maximum distance it can be from an edge
				var existingDistance = vertexDistances.GetValueOrDefault(adjacent, int.MaxValue);

				// Skip vertices if we already know the distance
				if (existingDistance < currentVertexDistance + 1) continue;
				// if (verticesWithKnownDistance.Contains(adjacent)) continue;

				// Enqueue with the distance to the current vertex
				// Lower values are higher priority
				// So this will explore border edges before interior edges
				toVisitQueue.Enqueue(adjacent, currentVertexDistance);

				vertexDistances[adjacent] = Math.Min(
					// If it's already known, don't overwrite it
					// This will be a border vertex
					existingDistance,
					// It can be at most one more than the current vertex distance
					currentVertexDistance + 1
				);
			}

			// Skip visited vertices
			if (verticesWithKnownDistance.Contains(currentVertex)) {
				continue;
			}

			// Get the known distances of adjacent vertices
			var adjacentVerticesDistances = adjacentVertices
				.Where(vertexDistances.ContainsKey)
				.Select(v => vertexDistances[v])
				.ToList();

			// This distance is one more than the minimum adjacent distance
			if (adjacentVerticesDistances.Count < 2) {
				// We don't have enough data points to definitively determine the distance
				// Enqueue the vertex to visit it again later
				toVisitQueue.Enqueue(currentVertex, vertexDistances[currentVertex] + 1);
				continue;
			}

			var existingCurrentVertexDistance = vertexDistances.GetValueOrDefault(currentVertex, int.MaxValue);
			vertexDistances[currentVertex] = Math.Min(
				// If it's already known, don't overwrite it
				// This will be a border vertex
				existingCurrentVertexDistance,
				// It can be at most one more than the current vertex distance
				adjacentVerticesDistances.Min() + 1
			);

			// vertexDistances[currentVertex] = adjacentVerticesDistances.Min() + 1;
			verticesWithKnownDistance.Add(currentVertex);
		}
	}
}
