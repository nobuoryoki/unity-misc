using UnityEngine;

public class PlayerController : MonoBehaviour
{
    void Start()
    {
        Vector3 direction;
        
        direction = new Vector3(1.0f, 0.0f, 1.0f);
        Debug.Log(direction);
        Debug.Log(direction.magnitude);
        Debug.Log(direction.normalized);
        Debug.Log(direction.normalized.magnitude);

        direction = new Vector3(0.5f, 0.0f, 0.3f);
        Debug.Log(direction);
        Debug.Log(direction.magnitude);
        Debug.Log(direction.normalized);
        Debug.Log(direction.normalized.magnitude);

        direction = new Vector3(0.0f, 0.0f, 0.0f);
        Debug.Log(direction);
        Debug.Log(direction.magnitude);
        Debug.Log(direction.normalized);
        Debug.Log(direction.normalized.magnitude);
    }
}