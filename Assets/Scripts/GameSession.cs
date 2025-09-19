using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    [SerializeField] public Flock flock;
    void Start()
    {
        //return;
        for (int i = 0; i < flock.lenght; i++)
        {
            Boid boid = Instantiate(flock.Prefab, new Vector2(Random.Range(-4, 4), Random.Range(-4, 4)), Quaternion.identity);
            flock.boids.Add(boid);
        }
    }
    void Update()
    {
        //return;
        if (Input.GetMouseButton(0))
        {
            flock.doMouse = true;
        }
        else
        {
            flock.doMouse = false;
        }

        // flock.quadTree = new QuadTree<Boid>(new Rect(-15, -10, 30, 20));
        flock.quadTree = new QuadTree<Boid>(new Rect(-30, -20, 60, 40));
        foreach (Boid boid in flock.boids)
        {
            flock.quadTree.Insert(boid);
        }
    }
}