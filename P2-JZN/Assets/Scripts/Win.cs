using UnityEngine;

public class Win : Interactable
{
    [SerializeField]GameObject winScreen;
    public override void Interact()
    {
        if (GameManager.Instance.coins >= price)
        {
            GameManager.Instance.coins = GameManager.Instance.coins - price;
            winScreen.SetActive(true);
        }
        else { Debug.Log("Nao tem dinheiro"); }

        base.Interact();
    }
}
