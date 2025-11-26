using UnityEngine;

public class BuyItems : Interactable
{
    [SerializeField] GameObject imagem;
    
    public override void Interact()
    {
        if(GameManager.Instance.coins >= price)
        {
            GameManager.Instance.coins = GameManager.Instance.coins - price;
            Comprou();
        }
        else { Debug.Log("Nao tem dinheiro"); }
        
            base.Interact();
    }
    public void Comprou()
    {
        imagem.SetActive(true);
    }
}
