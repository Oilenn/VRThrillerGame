using System;
using System.Collections.Generic;
using UnityEngine;

// Level is a single storey of axis-aligned floor and wall panels.
// A reverse breadth-first search gives every skeleton a route to the same player.
internal sealed class SkeletonRoutes
{
    private const float Cell = 0.5f;
    private const float SnapRadius = 1.4f;
    private const float WallClearance = 0.75f;
    private const int Unvisited = -1;

    private readonly List<MeshCollider> walls = new List<MeshCollider>();
    private readonly List<SelfMoveWall> doors = new List<SelfMoveWall>();
    private readonly bool[] floor;
    private readonly bool[] walkable;
    private readonly int[] next;
    private readonly Queue<int> frontier;
    private readonly Vector3 origin;
    private readonly int width;
    private readonly int depth;
    private int destination = Unvisited;

    public SkeletonRoutes(MeshCollider[] panels)
    {
        Bounds level = panels[0].bounds;
        foreach (MeshCollider panel in panels)
            level.Encapsulate(panel.bounds);

        // A border of empty cells keeps all four neighbours of a floor cell in bounds.
        origin = level.min - new Vector3(Cell, 0f, Cell);
        width = Mathf.CeilToInt(level.size.x / Cell) + 3;
        depth = Mathf.CeilToInt(level.size.z / Cell) + 3;
        floor = new bool[width * depth];
        walkable = new bool[floor.Length];
        next = new int[floor.Length];
        frontier = new Queue<int>(floor.Length);

        foreach (MeshCollider panel in panels)
        {
            if (!panel.enabled || panel.isTrigger)
                continue;

            Bounds bounds = panel.bounds;
            if (bounds.size.y < 1f)
            {
                if (bounds.center.y < level.center.y)
                    Paint(floor, bounds, true);
                continue;
            }

            walls.Add(panel);
            if (panel.TryGetComponent(out SelfMoveWall door))
                doors.Add(door);
        }

        RefreshWalls();
    }

    private void Paint(bool[] cells, Bounds bounds, bool value)
    {
        Vector3 min = (bounds.min - origin) / Cell;
        Vector3 max = (bounds.max - origin) / Cell;
        int left = Mathf.Max(1, Mathf.CeilToInt(min.x));
        int right = Mathf.Min(width - 2, Mathf.FloorToInt(max.x));
        int bottom = Mathf.Max(1, Mathf.CeilToInt(min.z));
        int top = Mathf.Min(depth - 2, Mathf.FloorToInt(max.z));
        for (int z = bottom; z <= top; z++)
            for (int x = left; x <= right; x++)
                cells[z * width + x] = value;
    }

    private void RefreshWalls()
    {
        Array.Copy(floor, walkable, floor.Length);
        foreach (MeshCollider wall in walls)
        {
            if (wall.TryGetComponent(out SelfMoveWall door) && door.IsOpen)
                continue;

            Bounds bounds = wall.bounds;
            bounds.Expand(2f * WallClearance);
            Paint(walkable, bounds, false);
        }
        destination = Unvisited;
    }

    public bool HasFloor(Vector3 start, Vector3 offset)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(offset.magnitude / (Cell * 0.5f)));
        for (int i = 0; i <= steps; i++)
        {
            Vector3 point = (start + offset * ((float)i / steps) - origin) / Cell;
            int x = Mathf.RoundToInt(point.x);
            int z = Mathf.RoundToInt(point.z);
            if (x < 0 || x >= width || z < 0 || z >= depth || !floor[z * width + x])
                return false;
        }
        return true;
    }

    public bool TryGetTurn(Vector3 start, Vector3 target, out Vector3 turn)
    {
        turn = start;
        for (int i = doors.Count - 1; i >= 0; i--)
        {
            if (!doors[i].IsOpen)
                continue;

            doors.RemoveAt(i);
            RefreshWalls();
        }

        int goal = NearestCell(target);
        int current = NearestCell(start);
        if (goal == Unvisited || current == Unvisited)
            return false;

        if (destination != goal)
            BuildRoutes(goal);
        if (next[current] == Unvisited)
            return false;

        int stride = next[current] - current;
        while (current != goal && next[current] - current == stride)
            current = next[current];

        turn = Position(current, start.y);
        return true;
    }

    private int NearestCell(Vector3 position)
    {
        Vector3 local = (position - origin) / Cell;
        int x = Mathf.RoundToInt(local.x);
        int z = Mathf.RoundToInt(local.z);
        if (x >= 0 && x < width && z >= 0 && z < depth && walkable[z * width + x])
            return z * width + x;

        // The player can stand closer to a wall than a skeleton can.
        int radius = Mathf.CeilToInt(SnapRadius / Cell);
        int closest = Unvisited;
        float best = SnapRadius * SnapRadius;
        for (int row = Mathf.Max(1, z - radius); row <= Mathf.Min(depth - 2, z + radius); row++)
        {
            for (int col = Mathf.Max(1, x - radius); col <= Mathf.Min(width - 2, x + radius); col++)
            {
                int cell = row * width + col;
                if (!walkable[cell])
                    continue;

                float distance = (Position(cell, position.y) - position).sqrMagnitude;
                if (distance < best)
                {
                    closest = cell;
                    best = distance;
                }
            }
        }
        return closest;
    }

    private Vector3 Position(int cell, float height)
    {
        return new Vector3(origin.x + cell % width * Cell, height, origin.z + cell / width * Cell);
    }

    private void BuildRoutes(int goal)
    {
        Array.Fill(next, Unvisited);
        destination = goal;
        next[goal] = goal;
        frontier.Enqueue(goal);
        while (frontier.Count > 0)
        {
            int cell = frontier.Dequeue();
            Visit(cell - 1, cell);
            Visit(cell + 1, cell);
            Visit(cell - width, cell);
            Visit(cell + width, cell);
        }
    }

    private void Visit(int cell, int parent)
    {
        if (!walkable[cell] || next[cell] != Unvisited)
            return;

        next[cell] = parent;
        frontier.Enqueue(cell);
    }
}
