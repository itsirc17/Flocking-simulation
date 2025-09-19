using UnityEngine;

public class ParticleAttractor : MonoBehaviour
{
    public ParticleSystem particleSystem;
    private ParticleSystem.Particle[] particles;

    public float maxStrength = 10f; // Maximum attraction strength
    public float sigma = 2f; // Spread of the bell curve
    public float offset = 0.5f;

    void Update()
    {
        if (particleSystem == null) return;

        Vector3 targetPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));

        int numParticles = particleSystem.particleCount;
        if (particles == null || particles.Length < numParticles)
            particles = new ParticleSystem.Particle[numParticles];

        particleSystem.GetParticles(particles);

        for (int i = 0; i < numParticles; i++)
        {
            float distance = Vector3.Distance(particles[i].position, targetPos);

            // Bell curve function for strength
            //float attractionStrength = maxStrength * Mathf.Exp(-Mathf.Pow(distance, 2) / (2 * Mathf.Pow(sigma, 2)));

            // A * e^(-x/A^2) ----- A = maxStrenght
            // float attractionStrength = maxStrength * Mathf.Exp(-Mathf.Pow(distance, 2) / Mathf.Pow(maxStrength, 2));

            // A * e^(-x/A) ----- A = maxStrenght
            // float attractionStrength1 = maxStrength * Mathf.Exp(-Mathf.Pow(distance, 2) / maxStrength);

            // A^2 * ( 1 - e^(-x/A^2)) ----- A = maxStrenght
            // float attractionStrength2 = maxStrength * (1 - Mathf.Exp(-Mathf.Pow(distance, 2) / Mathf.Pow(maxStrength, 2)));

            // float attractionStrength = Mathf.Max(attractionStrength1, attractionStrength2);
            // attractionStrength *= attractionStrength;

            // 1/x^2 ----- A = maxStrenght
            // float attractionStrength = 1 / Mathf.Pow(distance, 2);

            Vector3 direction = (targetPos - particles[i].position).normalized;


            distance = direction.magnitude + offset; // Add offset to prevent extreme forces at zero
            float attractionStrength = maxStrength / (distance * distance);


            particles[i].velocity += direction * attractionStrength * Time.deltaTime;
        }

        particleSystem.SetParticles(particles, numParticles);
    }
}
