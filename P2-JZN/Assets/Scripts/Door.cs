using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : Interactable
{
    [SerializeField] string targetScene = "SampleScene";
    public override void Interact()
    {
        SceneManager.LoadScene(targetScene);
        base.Interact();
    }
}
