using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boid : MonoBehaviour
{
    // movement properties
    public Vector3 velocity;
    public Vector3 acceleration;

    // trail system
    private TrailRenderer trail;

    // bird body parts
    private GameObject body;
    private GameObject head;
    private GameObject beak;
    private GameObject leftWing;
    private GameObject rightWing;

    // wing flapping animation
    private float flapTimer = 0f;
    private float flapSpeed = 8f;
    private float flapAmount = 60f;

    void Start()
    {
        CreateBirdGeometry();
        SetupTrail();
    }

    // creating the bird
    void CreateBirdGeometry() {
        // clearing existing
        MeshRenderer existingMR = GetComponent<MeshRenderer>();
        MeshFilter existingMF = GetComponent<MeshFilter>();
        if (existingMR != null) {
            Destroy(existingMR);
        }
        if (existingMF != null) { 
            Destroy(existingMF);
        }

        Collider existingCollider = GetComponent<Collider>();
        if (existingCollider != null) { 
            Destroy(existingCollider);
        }

        // bird body
        body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.parent = transform;
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(0.15f, 0.3f, 0.15f);
        body.transform.localRotation = Quaternion.Euler(90, 0, 0);
        Destroy(body.GetComponent<Collider>());

        // head
        head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.transform.parent = transform;
        head.transform.localPosition = new Vector3(0, 0, 0.25f);
        head.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);
        Destroy(head.GetComponent<Collider>());

        // beak
        beak = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beak.transform.parent = transform;
        beak.transform.localPosition = new Vector3(0.0f, -0.03f, 0.35f);
        beak.transform.localScale = new Vector3(0.04f, 0.03f, 0.1f);
        Destroy(beak.GetComponent<Collider>());

        // left eye
        GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leftEye.transform.parent = head.transform;
        leftEye.transform.localPosition = new Vector3(-0.25f, 0.1f, 0.4f);
        leftEye.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        leftEye.GetComponent<Renderer>().material.color = Color.white;
        Destroy(leftEye.GetComponent<Collider>());

        // left pupil
        GameObject leftPupil = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leftPupil.transform.parent = leftEye.transform;
        leftPupil.transform.localPosition = new Vector3(0.1f, 0.0f, 0.3f);
        leftPupil.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        leftPupil.GetComponent<Renderer>().material.color = Color.black;
        Destroy(leftPupil.GetComponent<Collider>());

        // right eye
        GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rightEye.transform.parent = head.transform;
        rightEye.transform.localPosition = new Vector3(0.25f, 0.1f, 0.4f);
        rightEye.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        rightEye.GetComponent<Renderer>().material.color = Color.white;
        Destroy(rightEye.GetComponent<Collider>());

        // right pupil
        GameObject rightPupil = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rightPupil.transform.parent = rightEye.transform;
        rightPupil.transform.localPosition = new Vector3(0.1f, 0.0f, 0.3f);
        rightPupil.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        rightPupil.GetComponent<Renderer>().material.color = Color.black;
        Destroy(rightPupil.GetComponent<Collider>());

        // wing pivot points
        // left wing
        leftWing = new GameObject("leftWing");
        leftWing.transform.parent = transform;
        leftWing.transform.localPosition = new Vector3(-0.05f, 0.0f, 0.0f);

        GameObject leftWingPart1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftWingPart1.transform.parent = leftWing.transform;
        leftWingPart1.transform.localPosition = new Vector3(-0.15f, 0.0f, 0.0f);
        leftWingPart1.transform.localScale = new Vector3(0.3f, 0.02f, 0.1f);
        leftWingPart1.transform.localRotation = Quaternion.Euler(0.0f, 10.0f, 0.0f);
        Destroy(leftWingPart1.GetComponent<Collider>());
        GameObject leftWingPart2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftWingPart2.transform.parent = leftWing.transform;
        leftWingPart2.transform.localPosition = new Vector3(-0.35f, 0.0f, -0.05f);
        leftWingPart2.transform.localScale = new Vector3(0.25f, 0.02f, 0.1f);
        leftWingPart2.transform.localRotation = Quaternion.Euler(0.0f, 15.0f, 0.0f);
        Destroy(leftWingPart2.GetComponent<Collider>());

        // right wing
        rightWing = new GameObject("rightWing");
        rightWing.transform.parent = transform;
        rightWing.transform.localPosition = new Vector3(0.05f, 0.0f, 0.0f);

        GameObject rightWingPart1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightWingPart1.transform.parent = rightWing.transform;
        rightWingPart1.transform.localPosition = new Vector3(0.15f, 0.0f, 0.0f);
        rightWingPart1.transform.localScale = new Vector3(0.3f, 0.02f, 0.1f);
        rightWingPart1.transform.localRotation = Quaternion.Euler(0.0f, -10, 0.0f);
        Destroy(rightWingPart1.GetComponent<Collider>());

        GameObject rightWingPart2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightWingPart2.transform.parent = rightWing.transform;
        rightWingPart2.transform.localPosition = new Vector3(0.35f, 0.0f, -0.05f);
        rightWingPart2.transform.localScale = new Vector3(0.25f, 0.02f, 0.1f);
        rightWingPart2.transform.localRotation = Quaternion.Euler(0.0f, -15.0f, 0.0f);
        Destroy(rightWingPart2.GetComponent<Collider>());

        // bird colors
        Color birdColor = new Color(Random.Range(0.6f, 0.9f), Random.Range(0.6f, 0.9f), Random.Range(0.6f, 0.9f));

        // wing colors
        Color wingColor = birdColor * 0.85f;

        body.GetComponent<Renderer>().material.color = birdColor;
        head.GetComponent<Renderer>().material.color = birdColor;

        // coloring wing parts
        foreach (Renderer mr in leftWing.GetComponentsInChildren<Renderer>()) {
            mr.material.color = wingColor;
        }
        foreach (Renderer mr in rightWing.GetComponentsInChildren<Renderer>()) {
            mr.material.color = wingColor;
        }

        // beak color - rgb 255/255, 123/255, 3/255
        beak.GetComponent<Renderer>().material.color = new Color(1.0f, 0.5f, 0.01f);
    }

    // making the trail
    void SetupTrail() {
        trail = gameObject.AddComponent<TrailRenderer>();
        trail.time = 2.0f;
        trail.startWidth = 0.1f;
        trail.endWidth = 0.01f;
        trail.material = new Material(Shader.Find("Sprites/Default"));
        trail.startColor = Color.white;
        trail.endColor = new Color(1.0f, 1.0f, 1.0f, 0.0f);
        trail.enabled = false;
    }

    // enabling set trail
    public void SetTrailEnabled(bool enabled) {
        if (trail != null) {
            trail.enabled = enabled;
        }
    }

    // updating position
    public void UpdatePosition(float deltaTime, float minSpeed, float maxSpeed) {
        // updating velocity
        velocity += acceleration * deltaTime;

        float speed = velocity.magnitude;
        if (speed > maxSpeed)
        {
            velocity = velocity.normalized * maxSpeed;
        }
        else if (speed < minSpeed) {
            velocity = velocity.normalized * minSpeed;
        }

        // update position
        transform.position += velocity * deltaTime;

        // updating rotation
        if (velocity.magnitude > 0.01f) {
            Quaternion targetRotation = Quaternion.LookRotation(velocity);

            Vector3 turnAxis = Vector3.Cross(transform.forward, velocity.normalized);
            float turnAmount = turnAxis.magnitude;
            float angle = turnAmount * 30f;

            if (turnAxis.y > 0)
            {
                targetRotation *= Quaternion.Euler(0.0f, 0.0f, -angle);
            }
            else {
                targetRotation *= Quaternion.Euler(0.0f, 0.0f, angle);
            }

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, deltaTime * 5.0f);
        }

        // animate wing flapping
        AnimateWings(deltaTime, speed, minSpeed, maxSpeed);

        // reset accelaration
        acceleration = Vector3.zero;
    }

    // animating wings to make the flappy
    void AnimateWings(float deltaTime, float currentSpeed, float minSpeed, float maxSpeed) {
        // flap faster when moving faster
        float speedRatio = (currentSpeed - minSpeed) / (maxSpeed - minSpeed);
        float adjustedFlapSpeed = flapSpeed * (0.8f + speedRatio * 0.4f);

        flapTimer += deltaTime * adjustedFlapSpeed;

        float flapCycle = Mathf.Sin(flapTimer);
        float flapAngle = flapCycle * flapAmount;

        // applying rotation to wings
        if (leftWing != null) {
            leftWing.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, flapAngle);
        }

        if (rightWing != null) {
            rightWing.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, -flapAngle);
        }
    }

    // applying the force
    public void ApplyForce(Vector3 force) {
        acceleration += force;
    }

    // Update is called once per frame
    //void Update()
    //{
        
    //}
}
