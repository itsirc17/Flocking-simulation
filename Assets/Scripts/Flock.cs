using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flock : MonoBehaviour
{
    [SerializeField] public Boid Prefab;
    public bool doMouse = false;
    public bool useIndividualSeparationFactor = false;
    public bool useQuad = true;
    public bool shouldDraw = false;
    public float MouseFactor = 2f;
    public float mouseDistance = 5f;
    public float boidSpeed = 2f;
    public int maxNeighbours = 4;
    public float someDistance = 0.5f;
    public int lenght = 8;
    public float alignmentFactor = 1f;
    public float cohesionFactor = 1f;
    public float separationFactor = 1f;
    public float boxFactor = 1f;
    public float boxForce = 20f;
    public List<Boid> boids;

    public QuadTree<Boid> quadTree;

    public Flock()
    {
        boids = new List<Boid>();
        //quadTree = new QuadTree<Boid>(new Rect(-15, -10, 30, 20));
        quadTree = new QuadTree<Boid>(new Rect(-30, -20, 60, 40));
    }

    public Boid getPrefab()
    {
        return Prefab;
    }

    void OnDrawGizmos()
    {
        if (shouldDraw)
        {
            if (quadTree != null)
            {
                quadTree.Draw();
            }
        }
    }

}
