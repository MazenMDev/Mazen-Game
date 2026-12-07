import json
import sys
import time
from collections import deque


def get_neighbors(r, c, size, walls):
    result = []
    for dr, dc in [(-1, 0), (0, 1), (1, 0), (0, -1)]:
        nr, nc = r + dr, c + dc
        if 0 <= nr < size and 0 <= nc < size and (nr, nc) not in walls:
            result.append((nr, nc))
    return result


def bfs(start, goals, size, walls):
    queue = deque([(start, [start])])
    visited = {start}
    explored = []
    frontier_added = []

    while queue:
        cell, path = queue.popleft()
        explored.append(cell)

        if cell in goals:
            frontier_added.append([])
            return {
                "explored": explored,
                "frontier_added": frontier_added,
                "path": path,
                "goal_reached": cell,
                "path_cost": len(path) - 1,
                "expanded": len(explored),
            }

        added = []
        for n in get_neighbors(cell[0], cell[1], size, walls):
            if n not in visited:
                visited.add(n)
                queue.append((n, path + [n]))
                added.append(n)
        frontier_added.append(added)
  
    return {
        "explored": explored,
        "frontier_added": frontier_added,
        "path": [],
        "goal_reached": None,
        "path_cost": 0, 
        "expanded": len(explored),
    }


def main():
    with open(sys.argv[1]) as f:
        data = json.load(f)

    size = data["size"]
    walls = {tuple(w) for w in data["walls"]}
    start = tuple(data["start"])
    goals = [tuple(g) for g in data["goals"]]

    t0 = time.perf_counter()
    result = bfs(start, goals, size, walls)
    result["time_ms"] = round((time.perf_counter() - t0) * 1000, 3)

    print(json.dumps(result))


if __name__ == "__main__":
    main()