using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TutorialHint : MonoBehaviour
{
    [SerializeField] private GameObject hintObject;
    [SerializeField] private bool hideOnExit = true;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        if(hintObject == null)
            hintObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hintObject == null) return;
        if (other.GetComponentInParent<PlayerController2D>() == null) return;

        hintObject.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(!hideOnExit || hintObject == null) return;
        if(other.GetComponentInParent<PlayerController2D>() == null) return;

        hintObject.SetActive(false);
    }
}
