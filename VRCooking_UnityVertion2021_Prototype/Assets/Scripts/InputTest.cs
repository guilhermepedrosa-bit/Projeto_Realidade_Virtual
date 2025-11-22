using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnIngredient : MonoBehaviour
{
    [Header("XR Input Action")]
    public InputActionProperty spawnAction; // XR button/trigger action

    [Header("Ingredient Prefab")]
    public GameObject ingredientPrefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint; // where to spawn (optional)
    public float spawnForce = 2f; // optional push force

    private bool canSpawn = false; 


    private void OnEnable()
    {
        spawnAction.action.performed += OnSpawnPerformed;
    }

    private void OnDisable()
    {
        spawnAction.action.performed -= OnSpawnPerformed;
    }

    private void OnSpawnPerformed(InputAction.CallbackContext context)
    {
        // Only spawn when inside trigger
        if (!canSpawn || ingredientPrefab == null)
            return;

        Transform point = spawnPoint != null ? spawnPoint : transform;

        GameObject newIngredient = Instantiate(ingredientPrefab, point.position, point.rotation);

        // Optionally add physics force
        Rigidbody rb = newIngredient.GetComponent<Rigidbody>();
        if (rb != null)
        {
            
        }

        Debug.Log($"Spawned ingredient: {newIngredient.name}");
    }

    // Detect entering a trigger area
    private void OnTriggerEnter(Collider other)
    {
        // You can check for specific tags if you want, e.g.:
        // if (other.CompareTag("SpawnZone")) canSpawn = true;
        canSpawn = true;
        Debug.Log("Entered spawn zone — can spawn now");
    }

    // Detect leaving the trigger area
    private void OnTriggerExit(Collider other)
    {
        canSpawn = false;
        Debug.Log("Left spawn zone — cannot spawn");
    }
}
