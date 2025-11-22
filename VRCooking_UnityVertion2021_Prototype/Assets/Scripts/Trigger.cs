using System.Buffers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Trigger : MonoBehaviour
{
    [SerializeField] UnityEvent onTriggerEnter;
    [SerializeField] UnityEvent onTriggerEnterNoAction;
    [SerializeField] UnityEvent onTriggerStay;
    [SerializeField] UnityEvent onTriggerExit;
    
    [SerializeField] string tagFilter;
    [SerializeField] float SpawnCooldown = 3.0f;
    [Header("XR Input Action")]
    public InputActionProperty spawnAction;

    private float spawnTime;
    

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagFilter)){
            onTriggerEnterNoAction.Invoke();
        }
        else
        {
            return;
        }


         if (other.CompareTag(tagFilter) && spawnAction.action.IsPressed())
        {
            onTriggerEnter.Invoke();
        }
        else
        {
            return;
        }  
    }
    void OnTriggerStay(Collider other) 
    {

        if (spawnTime > 0) spawnTime -= Time.deltaTime;
        if (spawnTime <= 0)
        {
            if (other.CompareTag(tagFilter) && spawnAction.action.IsPressed())
            {
                onTriggerStay.Invoke();
                spawnTime = SpawnCooldown;
            }
        }
        else
        {
           return;
        }

    }
    void OnTriggerExit(Collider other)
    {
        
            if (other.CompareTag(tagFilter) && spawnAction.action.IsPressed())
            {
                onTriggerExit.Invoke();
                spawnTime = SpawnCooldown;
            }
        else
        {
            return;
        }

    }
}
