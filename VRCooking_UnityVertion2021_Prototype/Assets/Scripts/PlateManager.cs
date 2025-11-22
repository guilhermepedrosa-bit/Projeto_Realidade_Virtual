using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class PlateManager : MonoBehaviour
{
    private XRGrabInteractable xRGrabInteractable;

    [SerializeField] string tagFilter;
    [SerializeField] GameObject plate;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagFilter))
        {
            other.transform.position = transform.position;
            other.transform.parent = plate.transform;

            xRGrabInteractable = other.GetComponent<XRGrabInteractable>();
            xRGrabInteractable.enabled = false;
        }
 
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(tagFilter))
        {
            
            other.transform.parent = null;

            xRGrabInteractable = other.GetComponent<XRGrabInteractable>();
            xRGrabInteractable.enabled = true;
        }
    }
}
