using System.Dynamic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingController : MonoBehaviour
{
    public Transform firePoint;
    public GameObject electricPrefab;
    private GameObject currentBeam;
    public void StartShooting()
    {  
        if (currentBeam == null && firePoint != null && electricPrefab != null)
        {
            currentBeam = Instantiate(electricPrefab, firePoint.position, firePoint.rotation);
            currentBeam.transform.SetParent(firePoint);
            currentBeam.transform.localPosition = Vector3.zero;
            currentBeam.transform.localRotation = Quaternion.identity;
        }
    }
    public void StopShooting()
    {
        if(currentBeam != null)
        {
            Destroy(currentBeam);
            currentBeam = null;
        }

    }
}
