using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boid : MonoBehaviour, IQuadTreeObject
{
    Camera cam;
    Vector2 mousePos = new Vector2(0, 0);
    Vector2 InitialVelocity;
    Rigidbody2D body;
    Flock flock;

    public float moveSpeed;

    float individualSeparationFactor;

    public Vector2 Position => body.position;

    void Start()
    {
        cam = GameObject.Find("Main Camera").GetComponent<Camera>();
        InitialVelocity = new Vector2(Random.Range(-1, 2), Random.Range(-1, 2));
        body = GetComponent<Rigidbody2D>();
        body.velocity = InitialVelocity;
        flock = GameObject.Find("Flock").GetComponent<Flock>();
        moveSpeed = flock.boidSpeed + Random.Range(-0.5f, 0.5f);
        individualSeparationFactor = flock.separationFactor;

        flock.quadTree.Insert(this);
    }
    void Update()
    {
        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        // Check_Walls_Teleport();
        Check_Walls_Richochet();
        if (flock.useQuad)
        {
            alignmentQuad();
            cohesionQuad();
            separationQuad();
        }
        else
        {
            alignment();
            cohesion();
            separation();
        }

        flock.quadTree.Update(this);
    }
    void FixedUpdate()
    {
        Vector2 mouseDirection = (mousePos - body.position);
        if (flock.doMouse)
        {
            //Debug.Log(" " + mouseDirection.magnitude);
            if (mouseDirection.magnitude < flock.mouseDistance)
            {
                body.AddForce(mouseDirection * flock.MouseFactor);
                // body.AddForce(mouseDirection * moveSpeed * flock.MouseFactor);
                individualSeparationFactor = flock.separationFactor * 2;
            }
            else
            {
                individualSeparationFactor = flock.separationFactor;
            }
        }
        else
        {
            individualSeparationFactor = flock.separationFactor;
        }

        body.velocity = body.velocity.normalized * moveSpeed;
        float angle = Mathf.Atan2(-body.velocity.x, body.velocity.y) * Mathf.Rad2Deg;
        if (body.velocity != Vector2.zero)
        {
            body.MoveRotation(angle);
        }
    }
    void Check_Walls_Teleport()
    {
        Vector2 pos = this.transform.position;
        if (this.transform.position.x > 3 * flock.boxFactor)
        {
            pos.x = -3 * flock.boxFactor;
        }
        if (this.transform.position.x < -3 * flock.boxFactor)
        {
            pos.x = 3 * flock.boxFactor;
        }
        if (this.transform.position.y > 2 * flock.boxFactor)
        {
            pos.y = -2 * flock.boxFactor;
        }
        if (this.transform.position.y < -2 * flock.boxFactor)
        {
            pos.y = 2 * flock.boxFactor;
        }
        this.transform.position = pos;
    }
    void Check_Walls_Richochet()
    {
        if (this.transform.position.x > 3 * flock.boxFactor * 0.8)
        {
            this.body.AddForce(new Vector2(-flock.boxForce, 0));
        }
        if (this.transform.position.x < -3 * flock.boxFactor * 0.8)
        {
            this.body.AddForce(new Vector2(flock.boxForce, 0));
        }
        if (this.transform.position.y > 2 * flock.boxFactor * 0.8)
        {
            this.body.AddForce(new Vector2(0, -flock.boxForce));
        }
        if (this.transform.position.y < -2 * flock.boxFactor * 0.8)
        {
            this.body.AddForce(new Vector2(0, flock.boxForce));
        }
    }
    float distance(Vector2 pos1, Vector2 pos2)
    {
        float deltaX = Mathf.Abs(pos1.x - pos2.x);
        float deltaY = Mathf.Abs(pos1.y - pos2.y);
        return Mathf.Sqrt(deltaX * deltaX + deltaY * deltaY);
    }
    void alignment()
    {
        int totalVelocities = 0;
        Vector2 avarageVelocity = new Vector2(0, 0);
        foreach (Boid boid in flock.boids)
        {
            if (totalVelocities > flock.maxNeighbours)
            {
                break;
            }
            float dist = distance(this.transform.position, boid.transform.position);
            if (this != boid && dist < flock.someDistance)
            {
                avarageVelocity += boid.body.velocity;
                totalVelocities++;
            }
        }
        if (totalVelocities > 0)
        {
            avarageVelocity /= totalVelocities;
            this.body.AddForce(avarageVelocity * flock.alignmentFactor);
        }
    }
    void cohesion()
    {
        int totalPosition = 0;
        Vector2 avaragePosition = new Vector2(0, 0);
        foreach (Boid boid in flock.boids)
        {
            if (totalPosition > flock.maxNeighbours)
            {
                break;
            }
            float dist = distance(this.transform.position, boid.transform.position);
            if (this != boid && dist < flock.someDistance)
            {
                avaragePosition += (Vector2)boid.transform.position;
                totalPosition++;
            }
        }
        if (totalPosition > 0)
        {
            avaragePosition /= totalPosition;
            this.body.AddForce((avaragePosition - (Vector2)this.transform.position) * flock.cohesionFactor);
        }
    }
    void separation()
    {
        int totalVelocities = 0;
        Vector2 avarageVelocity = new Vector2(0, 0);
        foreach (Boid boid in flock.boids)
        {
            if (totalVelocities > flock.maxNeighbours)
            {
                break;
            }
            float dist = distance(this.transform.position, boid.transform.position);
            if (this != boid && dist < flock.someDistance)
            {
                if (dist != 0f)
                {
                    avarageVelocity += (Vector2)(this.transform.position - boid.transform.position) / dist;
                }
                totalVelocities++;
            }
        }
        if (totalVelocities > 0)
        {
            avarageVelocity /= totalVelocities;
            if (!flock.useIndividualSeparationFactor)
            {
                this.body.AddForce(avarageVelocity * flock.separationFactor);
            }
            else
            {
                this.body.AddForce(avarageVelocity * individualSeparationFactor);
            }
        }
    }

    void alignmentQuad()
    {
        List<Boid> neighbors = flock.quadTree.Query(new Rect(Position - new Vector2(flock.someDistance, flock.someDistance), new Vector2(flock.someDistance * 2, flock.someDistance * 2)));

        int totalVelocities = 0;
        Vector2 averageVelocity = Vector2.zero;

        foreach (Boid boid in neighbors)
        {
            if (totalVelocities > flock.maxNeighbours) break;
            if (this != boid)
            {
                averageVelocity += boid.body.velocity;
                totalVelocities++;
            }
        }

        if (totalVelocities > 0)
        {
            averageVelocity /= totalVelocities;
            this.body.AddForce(averageVelocity * flock.alignmentFactor);
        }
    }

    void cohesionQuad()
    {
        List<Boid> neighbors = flock.quadTree.Query(new Rect(Position - new Vector2(flock.someDistance, flock.someDistance), new Vector2(flock.someDistance * 2, flock.someDistance * 2)));

        int totalPosition = 0;
        Vector2 averagePosition = Vector2.zero;

        foreach (Boid boid in neighbors)
        {
            if (totalPosition > flock.maxNeighbours) break;
            if (this != boid)
            {
                averagePosition += (Vector2)boid.transform.position;
                totalPosition++;
            }
        }

        if (totalPosition > 0)
        {
            averagePosition /= totalPosition;
            this.body.AddForce((averagePosition - (Vector2)this.transform.position) * flock.cohesionFactor);
        }
    }

    void separationQuad()
    {
        List<Boid> neighbors = flock.quadTree.Query(new Rect(Position - new Vector2(flock.someDistance, flock.someDistance), new Vector2(flock.someDistance * 2, flock.someDistance * 2)));

        int totalVelocities = 0;
        Vector2 averageVelocity = Vector2.zero;

        foreach (Boid boid in neighbors)
        {
            if (totalVelocities > flock.maxNeighbours) break;
            if (this != boid)
            {
                float dist = Vector2.Distance(this.Position, boid.Position);
                if (dist != 0f)
                {
                    averageVelocity += (this.Position - boid.Position) / dist;
                }
                totalVelocities++;
            }
        }

        if (totalVelocities > 0)
        {
            averageVelocity /= totalVelocities;
            if (!flock.useIndividualSeparationFactor)
            {
                this.body.AddForce(averageVelocity * flock.separationFactor);
            }
            else
            {
                this.body.AddForce(averageVelocity * individualSeparationFactor);
            }
        }
    }

}
