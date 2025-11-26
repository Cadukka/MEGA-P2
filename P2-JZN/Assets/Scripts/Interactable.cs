using UnityEngine;

public class Interactable : MonoBehaviour
{
    public bool destroyOnInteract;
    public string interactableName;
    public int price;
    public virtual void Interact()
    {
        if (destroyOnInteract)
        {
            Destroy(gameObject);
        }
        else
        {

        }
    }
}
