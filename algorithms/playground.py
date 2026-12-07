from collections import deque

maze = [
    "S..#",
    ".#..",
    ".#.G",
    "....",
]

blocked = {(0, 3), (1, 1), (2, 1)}

def getNeighbors(r, c):
    directions = [
        (-1, 0),
        (0, 1),
        (1, 0),
        (0, -1)
    ]

    max_rows = len(maze)
    max_cols = len(maze[0])

    valid_neighbors = []

    for dr, dc in directions:
        nr, nc = r + dr, c + dc

        if 0 <= nr < max_rows and 0 <= nc < max_cols:      
            if (nr, nc) not in blocked:
                valid_neighbors.append((nr, nc))

    return valid_neighbors

current_r = -1
for row in maze:
    current_r += 1
    current_c = -1
    for cell in row:
        current_c += 1
        neighbors = getNeighbors(current_r, current_c)
        print(f"Valid URDL neighbors for ({current_r}, {current_c}) are: {neighbors}")

def BFS(start, goal):
    queue = deque([(start, [start])])
    visited = {start}

    while queue:
        (r, c), path = queue.popleft()

        if (r, c) == goal:
            return path

        for nr, nc in getNeighbors(r, c):
            if (nr, nc) not in visited:
                visited.add((nr, nc))
                queue.append(((nr, nc), path + [(nr, nc)]))

    return None    

start_node = (0, 0)
goal_node = (2, 3)
shortest_path = BFS(start_node, goal_node)

print(f"Shortest path from {start_node} to {goal_node}:")
print(shortest_path)