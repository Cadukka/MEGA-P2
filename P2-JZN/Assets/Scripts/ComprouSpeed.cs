using UnityEngine;

public class ComprouSpeed : Interactable
{
    [SerializeField] GameObject speedImage;
    private void Start()
    {
        if (GameManager.Instance.UpgradeSp == true)
        {
            Destroy(gameObject);
        }
    }
    public override void Interact()
    {
        if (GameManager.Instance.coins >= price)
        {
            GameManager.Instance.coins = GameManager.Instance.coins - price;
            GameManager.Instance.playerspeed += 2; 
            Comprou();
            speedImage.SetActive(true);
        }
        else { Debug.Log("Nao tem dinheiro"); }

        base.Interact();
    }
    public void Comprou()
    {
        GameManager.Instance.UpgradeSp = true;
    }
}
