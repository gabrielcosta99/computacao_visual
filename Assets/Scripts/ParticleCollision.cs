using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleCollision : MonoBehaviour
{
    [SerializeField] private LayerMask particleLayer;
    public PuzzleTrigger puzzleTrigger;

    private ParticleSystem ps;
    private List<ParticleCollisionEvent> collisionEvents;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();

        // Enable collision module
        var collision = ps.collision;
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision3D;
        collision.sendCollisionMessages = true;
    }

    void OnParticleCollision(GameObject other)
    {
        // Check if the collided object is NOT on the specified layer
        if (((1 << other.layer) & particleLayer) == 0)
        {
            // Get collision events
            int numCollisionEvents = ps.GetCollisionEvents(other, collisionEvents);

            // Get all particles
            ParticleSystem.Particle[] particles = new ParticleSystem.Particle[ps.main.maxParticles];
            int numParticles = ps.GetParticles(particles);

            // Check if particle system is in local or world space
            bool isWorldSpace = (ps.main.simulationSpace == ParticleSystemSimulationSpace.World);

            //Debug.Log("Collision detected with " + other.name + ". Number of collision events: " + numCollisionEvents);
            if(other.name == "Goal")
            {
                puzzleTrigger.OnPuzzleSolved();
            }
            // Mark particles for removal by setting their lifetime to 0
            for (int i = 0; i < numCollisionEvents; i++)
            {
                Vector3 collisionPoint = collisionEvents[i].intersection;

                // Find and kill the colliding particle
                for (int j = 0; j < numParticles; j++)
                {
                    Vector3 particleWorldPos;

                    if (isWorldSpace)
                    {
                        particleWorldPos = particles[j].position;
                    }
                    else
                    {
                        // Convert local particle position to world space
                        particleWorldPos = transform.TransformPoint(particles[j].position);
                    }

                    //Debug.Log($"Particle Position: {particleWorldPos}, Collision Point: {collisionPoint}, Diff: "+ Vector3.Distance(particleWorldPos, collisionPoint));

                    // Check if particle position is close to collision point
                    if (Vector3.Distance(particleWorldPos, collisionPoint) < 7f)
                    {
                        particles[j].remainingLifetime = 0f;
                    }
                }
            }

            // Apply the modified particles back to the system
            ps.SetParticles(particles, numParticles);
        }
    }
}