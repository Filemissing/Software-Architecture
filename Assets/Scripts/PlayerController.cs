using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed;
    public LayerMask walkableMask;
    public float proximityMargin;

    Vector3 targetPosition;
    Vector3[] currentPath;
    int currentStep;
    Rigidbody rb;

    [HideInInspector] public Vector3 moveDir;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Enable()
    {
        Vector2 pos = DungeonGenerator.instance.graph.GetNodes()[0].center;
        transform.position = new Vector3(pos.x, .4f, pos.y);
        targetPosition = transform.position;
        rb.isKinematic = false;
        enabled = true;
    }
    public void Disable()
    {
        if (!enabled) return;

        transform.position = Vector3.zero;
        targetPosition = Vector3.zero;
        currentPath = null;
        currentStep = 0;
        rb.isKinematic = true;
        enabled = false;
    }

    public void Move(Vector3 position)
    {
        currentPath = FindShortestPath(position);
        currentStep = 0;
    }

    private void FixedUpdate()
    {
        if (currentPath == null || currentStep >= currentPath.Length)
        {
            moveDir = Vector3.zero;
            return;
        }

        Vector3 target = currentPath[currentStep] + Vector3.up * transform.position.y; // keep y position
        moveDir = (target - transform.position).normalized;

        if (Vector3.Distance(transform.position, target) < proximityMargin)
        {
            currentStep++;
        }
        else
        {
            rb.MovePosition(transform.position + moveDir * speed * Time.fixedDeltaTime);
        }

        if (currentStep < currentPath.Length - 1)
        {
            DebugExtension.DebugArrow(transform.position, currentPath[currentStep] - transform.position, Color.red);
            for (int i = currentStep; i < currentPath.Length - 2; i++)
            {
                DebugExtension.DebugArrow(currentPath[i], currentPath[i + 1] - currentPath[i], Color.red);
            } 
        }
    }

    Vector3[] FindShortestPath(Vector3 target)
    {
        Vector3 adjustedTarget = Vector3.ProjectOnPlane(Vector3Int.FloorToInt(target), Vector3.up) + new Vector3(.5f, 0, .5f); // adjust position for grid

        // key - position, values - distance from start(g), Heuristic distance(h), f = g + h, previous position
        // every position that is in open or closed has an entry here, so it doubles as the "already seen" check
        Dictionary<Vector3, (int, int, int, Vector3)> storedData = new();

        MinHeap<Vector3> open = new(); // ordered by f, gives the lowest f in O(log n)

        Vector3 startPos = Vector3.ProjectOnPlane(Vector3Int.FloorToInt(transform.position), Vector3.up) + new Vector3(.5f, 0, .5f);

        Vector3 current = startPos;

        int g = 0;
        int h = Mathf.RoundToInt(Mathf.Abs((target.x - current.x)) + Mathf.Abs((target.z - current.z))); // estimate manhattan distance
        int f = g + h;

        storedData.Add(current, (g, h, f, default));

        while (current != adjustedTarget)
        {
            foreach(Vector3 pos in DungeonGenerator.instance.navigationGraph.GetNeighbors(current))
            {
                if (!storedData.ContainsKey(pos)) // not in open or closed yet
                {
                    g = storedData[current].Item1 + Mathf.RoundToInt(Mathf.Abs(pos.x - current.x) + Mathf.Abs(pos.z - current.z));
                    h = Mathf.RoundToInt(Mathf.Abs(adjustedTarget.x - pos.x) + Mathf.Abs(adjustedTarget.z - pos.z));
                    f = g + h;

                    storedData.Add(pos, (g, h, f, current));
                    open.Push(pos, f);
                }
            }

            if (open.Count == 0)
            {
                Debug.LogWarning($"No path found for Target: {adjustedTarget}");
                return Array.Empty<Vector3>();
            }

            // get the node with lowest f value
            current = open.Pop();
        }

        List<Vector3> path = new();
        Vector3 backTrackCurrent = adjustedTarget;
        while (storedData[backTrackCurrent].Item4 != default)
        {
            path.Add(backTrackCurrent);
            backTrackCurrent = storedData[backTrackCurrent].Item4;
        }

        path.Reverse();

        path.Add(target); // add the final precise position

        return path.ToArray();
    }
}
