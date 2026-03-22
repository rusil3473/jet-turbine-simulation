using UnityEngine;

public class MeshToggler : MonoBehaviour
{

    [SerializeField]
    GameObject target;
    private bool isActive = false;

    void Update()
    {
        
    }

   public void Toggel() { 
        isActive = !isActive;
        gameObject.SetActive(isActive);
    }
}
