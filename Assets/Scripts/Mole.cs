using UnityEngine;

public class Mole : MonoBehaviour
{
    [SerializeField] private float tempVie = 3f;

    private void OnEnable()
    {
        Invoke(nameof(Hide), tempVie);
    }

    public void OnHit()
    {
        CancelInvoke();
        gameObject.SetActive(false);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}