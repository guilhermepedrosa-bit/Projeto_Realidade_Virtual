using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Delivery : MonoBehaviour
{
    [SerializeField] string tagFilter;
     GameObject ParentObject;
    public GameObject[] allChidren;
    int BreadID = 0;



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagFilter))
        {

            ParentObject = other.gameObject;

            allChidren = new GameObject[ParentObject.transform.childCount];

            for (int i = 0; i < allChidren.Length; i++)
            {
                allChidren[i] = ParentObject.transform.GetChild(i).gameObject;
            }

            if (allChidren[1].GetComponent<IngredientId>() != null)
            {
                if (allChidren[1].GetComponent<IngredientId>().ingredientID == BreadID && allChidren[allChidren.Length - 1].GetComponent<IngredientId>().ingredientID == BreadID) // got a TWO piece of Bread
                {
                    Debug.Log("bREAD");
                    destroyItens(ParentObject);
                }
            }
            else
            {
                return;
            }
        }
    }



    void isSandwich()
    {
    }

    void destroyItens(GameObject ParentToDestry)
    {
        Destroy(ParentToDestry);
    }

    private void OnTriggerExit(Collider other)
    {
       
    }
    // Update is called once per frame
 
}
