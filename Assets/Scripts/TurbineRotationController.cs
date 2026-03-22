using UnityEngine;

public class TurbineRotationController : MonoBehaviour
{
    [SerializeField]
    private Vector3 rotationVector;
    void Update()
    {
        transform.Rotate(rotationVector * Time.deltaTime);
    }
}
