using System.Collections.Generic;
using UnityEngine;

public class QuadTree<T> where T : IQuadTreeObject
{
    private class QuadNode
    {
        public Rect Bounds;
        public List<T> Objects;
        public QuadNode[] Children;
        private int capacity;
        public bool divided;

        public QuadNode(Rect bounds, int capacity)
        {
            Bounds = bounds;
            Objects = new List<T>();
            this.capacity = capacity;
            divided = false;
        }

        public void Subdivide()
        {
            float x = Bounds.x;
            float y = Bounds.y;
            float w = Bounds.width / 2f;
            float h = Bounds.height / 2f;

            Children = new QuadNode[4];
            Children[0] = new QuadNode(new Rect(x, y, w, h), capacity); // Top-left
            Children[1] = new QuadNode(new Rect(x + w, y, w, h), capacity); // Top-right
            Children[2] = new QuadNode(new Rect(x, y + h, w, h), capacity); // Bottom-left
            Children[3] = new QuadNode(new Rect(x + w, y + h, w, h), capacity); // Bottom-right

            divided = true;
        }

        public void Draw()
        {
            // Draw the current node boundary
            Debug.DrawLine(new Vector3(Bounds.xMin, Bounds.yMin, 0), new Vector3(Bounds.xMax, Bounds.yMin, 0), Color.green);
            Debug.DrawLine(new Vector3(Bounds.xMax, Bounds.yMin, 0), new Vector3(Bounds.xMax, Bounds.yMax, 0), Color.green);
            Debug.DrawLine(new Vector3(Bounds.xMax, Bounds.yMax, 0), new Vector3(Bounds.xMin, Bounds.yMax, 0), Color.green);
            Debug.DrawLine(new Vector3(Bounds.xMin, Bounds.yMax, 0), new Vector3(Bounds.xMin, Bounds.yMin, 0), Color.green);

            // Recursively draw child nodes
            if (divided)
            {
                foreach (var child in Children)
                {
                    child.Draw();
                }
            }
        }
    }

    private QuadNode root;
    private int maxCapacity;

    public QuadTree(Rect bounds, int maxCapacity = 4)
    {
        root = new QuadNode(bounds, maxCapacity);
        this.maxCapacity = maxCapacity;
    }

    public void Insert(T obj)
    {
        Insert(root, obj);
    }

    private bool Insert(QuadNode node, T obj)
    {
        if (!node.Bounds.Contains(obj.Position)) return false;

        if (node.Objects.Count < maxCapacity)
        {
            node.Objects.Add(obj);
            return true;
        }

        if (!node.divided)
        {
            node.Subdivide();
        }

        foreach (var child in node.Children)
        {
            if (Insert(child, obj)) return true;
        }

        return false;
    }

    public bool Remove(T obj)
    {
        return Remove(root, obj);
    }

    private bool Remove(QuadNode node, T obj)
    {
        if (!node.Bounds.Contains(obj.Position)) return false;

        if (node.Objects.Remove(obj)) return true;

        if (node.divided)
        {
            foreach (var child in node.Children)
            {
                if (Remove(child, obj)) return true;
            }
        }
        return false;
    }

    public void Update(T obj)
    {
        if (Remove(obj))
        {
            Insert(obj);
        }
    }

    public List<T> Query(Rect range)
    {
        List<T> found = new List<T>();
        Query(root, range, found);
        return found;
    }

    private void Query(QuadNode node, Rect range, List<T> found)
    {
        if (!node.Bounds.Overlaps(range)) return;

        foreach (var obj in node.Objects)
        {
            if (range.Contains(obj.Position))
            {
                found.Add(obj);
            }
        }

        if (node.divided)
        {
            foreach (var child in node.Children)
            {
                Query(child, range, found);
            }
        }
    }
    public void Draw()
    {
        root.Draw(); // Calls recursive drawing method
    }
}

public interface IQuadTreeObject
{
    Vector2 Position { get; }
}
