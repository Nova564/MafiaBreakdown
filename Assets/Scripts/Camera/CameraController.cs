using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] float duration = 1.0f;
    [SerializeField] AnimationCurve curve;
    [SerializeField] bool start;

    // Update is called once per frame
    void Update()
    {
        if (start)
        {
            start = false;
            StartCoroutine(ShakingScreen());
        }
    }
    IEnumerator ShakingScreen()
    {
        float elapsedTime = 0f;
        Vector3 startposition = transform.position;
        while(elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float strength = curve.Evaluate(elapsedTime/duration);
            transform.position = startposition + Random.insideUnitSphere * strength;
            yield return null;
        }
        startposition = transform.position;
    }
}
