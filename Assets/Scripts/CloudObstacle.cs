using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudObstacle : MonoBehaviour
{
    public int sphereCount = 12;
    public float cloudRadius = 1.5f;
    public Color cloudColor = new Color(1.0f, 1.0f, 1.0f);

    void Start()
    {
        CreateCloud();
    }

    void CreateCloud() {
        // creating lots of spheres to make a cloud
        for (int i = 0; i < sphereCount; i++) {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.transform.parent = transform;

            // random pos within cloud radius
            Vector3 randomOffset = Random.insideUnitSphere * cloudRadius * 0.35f;
            sphere.transform.localPosition = randomOffset;

            // larger spheres
            float size = Random.Range(0.8f, 1.4f);
            sphere.transform.localScale = Vector3.one * size;

            // cloud colors
            Renderer mr = sphere.GetComponent<Renderer>();
            mr.material.color = cloudColor * Random.Range(0.95f, 1.0f);

            Destroy(sphere.GetComponent<Collider>());
        }

        // adding center sphere as core of cloud
        GameObject coreSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coreSphere.transform.parent = transform;
        coreSphere.transform.localPosition = Vector3.zero;
        coreSphere.transform.localScale = Vector3.one * 1.2f;
        Renderer coreMr = coreSphere.GetComponent<Renderer>();
        coreMr.material.color = cloudColor;
        Destroy(coreSphere.GetComponent<Collider>());
    }

    // helper method ot check if point inside cloud
    public bool IsPointInside(Vector3 point, float buffer = 0.5f) {
        float distance = Vector3.Distance(point, transform.position);
        if (distance < (cloudRadius + buffer)) {
            return true;
        } else {
            return false;
        }
    }

    // visualizing cloud radius in editor
    void OnDrawGizmos() {
        Gizmos.color = new Color(1.0f, 1.0f, 1.0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, cloudRadius);
    }

    // Update is called once per frame
    //void Update()
    //{

    //}
}
