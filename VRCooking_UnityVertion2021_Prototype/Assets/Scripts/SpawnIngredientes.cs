using UnityEngine;
using UnityEngine.InputSystem;


public class SpawnIngredientes : MonoBehaviour
{

    [SerializeField] GameObject Prefab;



    public void Spawn()
    {
        Instantiate(Prefab, transform.position, transform.rotation);
    }

}
