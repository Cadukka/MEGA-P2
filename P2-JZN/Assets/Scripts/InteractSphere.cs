using UnityEngine;
using System.Collections.Generic;

public class InteractSphere : MonoBehaviour
{
    PlayerMovement player;
    List<GameObject> interactables = new List<GameObject>();

    private void Start()
    {
        player = GetComponentInParent<PlayerMovement>();
    }

    private void Update()
    {
        if (interactables.Count != 0 && Input.GetKeyDown(KeyCode.E))
        {
            GameObject first = interactables[0];
            player.Interact(first.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        int otherLayer = other.gameObject.layer; //Verifica a layer do objeto colidido
        if (otherLayer == LayerMask.NameToLayer("Interactable")) //Se a Layer for dos Interagíveis
        {
            if (other.CompareTag("Item"))  //Se a tag for item e apertou 'E'
            {
                if (!interactables.Contains(other.gameObject)) //Se o objeto não já está na lista
                    interactables.Add(other.gameObject); //Adiciona na lista
            }
            if (other.CompareTag("Door")) //Se a Tag for Door
            {
                //Interagir
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (interactables.Contains(other.gameObject))
            interactables.Remove(other.gameObject);
    }
}
