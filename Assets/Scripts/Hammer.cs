using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(AudioSource))]
public class Hammer : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameManager gameManager;
    private XRGrabInteractable grabInteractable;
    private XRBaseController controller;
    private AudioSource audioSource;

    [Header("Audio")]
    [SerializeField] private AudioClip hitSound;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        audioSource = GetComponent<AudioSource>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRBaseInputInteractor interactor)
        {
            controller = interactor.xrController;
        }

        Haptic(1f, 0.10f);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        controller = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        Mole mole = other.GetComponent<Mole>();
        if (mole == null)
            return;

        mole.OnHit();
        gameManager.AddScore(10);
        uiManager.UpdateScore(gameManager.Score);

        if (hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        Haptic(0.8f, 0.2f);
    }

    private void Haptic(float amplitude, float duration)
    {
        if (controller != null)
        {
            controller.SendHapticImpulse(amplitude, duration);
        }
    }
}