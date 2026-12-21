using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    // boid settings
    public int numBoids = 40;
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    // force toggles
    public bool flockCentering = true;
    public bool velocityMatching = true;
    public bool collisionAvoidance = true;
    public bool wandering = true;

    // force weights
    public float centeringWeight = 1f;
    public float velocityWeight = 1f;
    public float avoidanceWeight = 1.5f;
    public float wanderWeight = 0.5f;
    public float obstacleAvoidanceWeight = 2.0f;

    // perception
    public float neighborRadius = 6.0f;
    public float avoidanceRadius = 2.0f;
    public float obstacleAvoidanceRadius = 4.5f;

    // world boudns
    public Vector3 worldSize = new Vector3(10f, 10f, 10f);
    public float boundaryForce = 2f;

    // visual settings
    public bool showTrails = false;

    // cliud obstacle
    public int numClouds = 5;
    public GameObject cloudPrefab;

    private List<Boid> boids = new List<Boid>();
    private List<CloudObstacle> clouds = new List<CloudObstacle>();
    private int previousBoidCount;

    void Start()
    {
        previousBoidCount = numBoids;
        CreateBoids(numBoids);
        CreateClouds();
    }

    void Update()
    {
        // press spacebar to rescatter the boids
        if (Input.GetKeyDown(KeyCode.Space)) {
            ScatterBoids();
        }

        // checking if boid count changed
        if (numBoids != previousBoidCount) {
            UpdateBoidCount();
            previousBoidCount = numBoids;
        }

        // updating trail visbility
        foreach (Boid boid in boids) {
            boid.SetTrailEnabled(showTrails);
        }

        // calculating forces for each boid
        foreach (Boid boid in boids) {
            Vector3 force = Vector3.zero;

            if (flockCentering) {
                force += CalculateCenteringForce(boid) * centeringWeight;
            }
            if (velocityMatching) {
                force += CalculateVelocityMatchingForce(boid) * velocityWeight;
            }
            if (collisionAvoidance) {
                force += CalculateAvoidanceForce(boid) * avoidanceWeight;
            }
            if (wandering) {
                force += CalculateWanderForce() * wanderWeight;
            }

            // avoid the obstacles
            force += CalculateObstacleAvoidanceForce(boid) * obstacleAvoidanceWeight;

            // keep boid in bounds
            force += CalculateBoundaryForce(boid);

            boid.ApplyForce(force);
        }

        // update boids
        foreach (Boid boid in boids) {
            boid.UpdatePosition(Time.deltaTime, minSpeed, maxSpeed);
        }
    }

    // calcualting the centering force
    Vector3 CalculateCenteringForce(Boid boid) {
        Vector3 centerOfMass = Vector3.zero;
        int count = 0;

        foreach (Boid b in boids) {
            if (b == boid) {
                continue;
            }

            float distance = Vector3.Distance(boid.transform.position, b.transform.position);
            if (distance < neighborRadius) {
                centerOfMass += b.transform.position;
                count++;
            }
        }

        if (count == 0) {
            return Vector3.zero;
        }

        centerOfMass /= count;
        Vector3 direction = centerOfMass - boid.transform.position;
        return direction.normalized;
    }

    // calculting the velocity mathcing forec
    Vector3 CalculateVelocityMatchingForce(Boid boid) {
        Vector3 avgVelocity = Vector3.zero;
        int count = 0;

        foreach (Boid b in boids) {
            if (b == boid) {
                continue;
            }

            float distance = Vector3.Distance(boid.transform.position, b.transform.position);
            if (distance < neighborRadius) {
                avgVelocity += b.velocity;
                count++;
            }
        }

        if (count == 0) {
            return Vector3.zero;
        }

        avgVelocity /= count;
        return (avgVelocity - boid.velocity).normalized;
    }

    // calcualting the avoidance force
    Vector3 CalculateAvoidanceForce(Boid boid) {
        Vector3 avoidanceVector = Vector3.zero;

        foreach (Boid b in boids) {
            if (b == boid) {
                continue;
            }

            float distance = Vector3.Distance(boid.transform.position, b.transform.position);
            if (distance < avoidanceRadius && distance > 0) {
                Vector3 difference = boid.transform.position - b.transform.position;
                avoidanceVector += difference.normalized / distance;
            }
        }
        return avoidanceVector;
    }

    // calculating the obstacle avoiding force so it avoids clouds
    Vector3 CalculateObstacleAvoidanceForce(Boid boid) {
        Vector3 avoidanceVector = Vector3.zero;

        foreach (CloudObstacle cloud in clouds) {
            float distance = Vector3.Distance(boid.transform.position, cloud.transform.position);

            if (distance < obstacleAvoidanceRadius) { 
                // pushingaw ay from cloud
                Vector3 difference = boid.transform.position - cloud.transform.position;
                float strength = 1.0f - (distance / obstacleAvoidanceRadius);
                avoidanceVector += difference.normalized * strength * 2.0f;
            }
        }

        return avoidanceVector;
    }

    // calculating the wander force
    Vector3 CalculateWanderForce() {
        return new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
    }

    // calculating the boundary force
    Vector3 CalculateBoundaryForce(Boid boid) {
        Vector3 force = Vector3.zero;
        Vector3 pos = boid.transform.position;

        // checking each axis an dpushing away from boundaries
        if (pos.x > worldSize.x / 2) {
            force.x -= boundaryForce;
        }
        if (pos.x < -worldSize.x / 2) {
            force.x += boundaryForce;
        }

        if (pos.y > worldSize.y / 2) { 
            force.y -= boundaryForce;
        }
        if (pos.y < -worldSize.y / 2) { 
            force.y += boundaryForce;
        }

        if (pos.z > worldSize.z / 2) { 
            force.z -= boundaryForce;
        }
        if (pos.z < -worldSize.z / 2) { 
            force.z += boundaryForce;
        }

        return force;
    }

    // creating the boids
    void CreateBoids(int count) {
        for (int i = 0; i < count; i++) {
            CreateSingleBoid();
        }
    }

    // creating a single boid
    void CreateSingleBoid() {
        // creating boid gameobject
        GameObject boidObj = new GameObject("bird");
        boidObj.transform.position = new Vector3(Random.Range(-worldSize.x / 2, worldSize.x / 2), Random.Range(-worldSize.y / 4, worldSize.y / 2), Random.Range(-worldSize.z / 2, worldSize.z / 2));

        // adding boid component
        Boid boid = boidObj.AddComponent<Boid>();
        boid.velocity = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-0.2f, 0.2f), Random.Range(-1.0f, 1.0f)).normalized * minSpeed;
        boids.Add(boid);
    }

    // creating hte clouds
    void CreateClouds() {
        for (int i = 0; i < numClouds; i++) {
            GameObject cloudObj = new GameObject("cloud");
            CloudObstacle cloud = cloudObj.AddComponent<CloudObstacle>();

            // positioning clouds randomly
            cloudObj.transform.position = new Vector3(Random.Range(-worldSize.x / 3, worldSize.x / 3), Random.Range(-worldSize.y / 4, worldSize.y / 3), Random.Range(-worldSize.z / 3, worldSize.z / 3));

            clouds.Add(cloud);
        }
    }

    // updating the boid count
    void UpdateBoidCount() {
        // ensurng at least 1 boid
        if (numBoids < 1) {
            numBoids = 1;
        }

        if (numBoids > boids.Count)
        {
            // adding more boids
            int add = numBoids - boids.Count;
            CreateBoids(add);
        }
        else if (numBoids < boids.Count) {
            // removing excess boids
            while (numBoids < boids.Count) {
                Boid toRemove = boids[boids.Count - 1];
                boids.RemoveAt(boids.Count - 1);
                Destroy(toRemove.gameObject);
            }
        }
    }

    // scattering the boids
    void ScatterBoids() {
        foreach (Boid boid in boids) {
            boid.transform.position = new Vector3(Random.Range(-worldSize.x / 2, worldSize.x / 2), Random.Range(-worldSize.y / 4, worldSize.y / 2), Random.Range(-worldSize.z / 2, worldSize.z / 2));

            boid.velocity = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-0.2f, 0.2f), Random.Range(-1.0f, 1.0f)).normalized * Random.Range(minSpeed, maxSpeed);
        }
    }

    // visualizing world bounds
    void OnDrawGizmos() {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(Vector3.zero, worldSize);
    }
}