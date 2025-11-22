using System.Buffers;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SandwichMaker : MonoBehaviour
{

    public GameObject[] ingredientObject;

    float x;
    float y;
    float z;

    float spacedivision = - 0.25f ;
    Vector3 ingredientPosition;

    int n;

    List<int> ingredientList = new List<int>();
    List<int> menuList = new List<int>();


    private float spawnTime;
    [SerializeField] float Cooldown = 3.0f;

    void Start()
    {
       

        x = transform.position.x;
        y = transform.position.y;
        z = transform.position.z;

        MakeMenu(2,y);
        
    }

    void SpawnIngredient()
    {
        n = Random.Range(0, ingredientObject.Length - 1);
        GameObject Item = Instantiate(ingredientObject[n], ingredientPosition, transform.rotation);

        Item.gameObject.GetComponent<XRGrabInteractable>().enabled = false;
        Item.gameObject.GetComponent<Rigidbody>().useGravity = false;
        Item.gameObject.GetComponent<BoxCollider>().enabled = false;
        int id = Item.GetComponent< IngredientId>().ingredientID;

        ingredientList.Add(id); //save to list

    }

    void MakeMenu( int quantity, float y2)
    {
        for (int i = 0; i < quantity; i++)
        {
            ingredientPosition = new Vector3(x, y2, z);
            SpawnIngredient();
            y2 = y2 + spacedivision;
        }
        saveOnList();
        z = z + (2*spacedivision);

    }

    void saveOnList()
    {
        
    }
    // Update is called once per frame
    void Update()
    {

        int i = 0;
        if (spawnTime > 0) spawnTime -= Time.deltaTime;
        if (spawnTime <= 0)
        {
            if (i < 3)
            {
                MakeMenu(3, y);
                spawnTime = Cooldown;
                i++;
            }
           
            

        }
    }
}
