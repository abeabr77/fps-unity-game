using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FPSCamera : MonoBehaviour
{
    public bool startshake = false;
    public float duration = 1f;
    public AnimationCurve shakeCurve;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //if (startshake)
       // {
          //  startshake = false;
           // StartCoroutine(ImpulseShake());
        //}
    }

    public void StartShake ()
    {
        StartCoroutine(ImpulseShake());
    }

    public IEnumerator ImpulseShake()
    {
        Vector3 startPosition = transform.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float strength = shakeCurve.Evaluate(elapsedTime / duration);
            transform.localPosition = startPosition + Random.insideUnitSphere * strength;
            yield return null;
        }

        transform.localPosition = startPosition;
    }

}
