using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FPSCamera : MonoBehaviour
{
    public bool startshake = false;
    [SerializeField] private float duration = 1f;
    public AnimationCurve shakeCurve;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (startshake)
        {
            startshake = false;
            StartShake();
        }
    }

    public void StartShake()
    {
        StartCoroutine(ImpulseShake());
    }

    public IEnumerator ImpulseShake()
    {

        // Store the camera rotation in a quaternion. Rotation is already a quat.
        Quaternion startRotation = transform.localRotation;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            // Curve graph in editor
            float strength = shakeCurve.Evaluate(elapsedTime / duration);

            Vector3 randomRotation = Random.insideUnitSphere * strength;
            // Quaternify the vector3
            transform.localRotation = startRotation * Quaternion.Euler(randomRotation);
            yield return null;
        }

        transform.localRotation = startRotation;
    }

}
