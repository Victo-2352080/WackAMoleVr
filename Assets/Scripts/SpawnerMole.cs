using UnityEngine;
using System.Collections.Generic;

public class SpawnerMole : MonoBehaviour
{
    [SerializeField] private Mole[] moles;
    [SerializeField] private float spawnInterval = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioClip spawnSound;

    public void StartSpawning() => InvokeRepeating(nameof(SpawnMole), 0f, spawnInterval);
    public void StopSpawning() => CancelInvoke();

    // Généré par Claude
    private void SpawnMole()
    {
        var available = new List<Mole>();

        foreach (var mole in moles)
        {
            if (!mole.gameObject.activeInHierarchy)
            {
                available.Add(mole);
            }
        }

        if (available.Count == 0)
            return;

        Mole chosen = available[Random.Range(0, available.Count)];
        chosen.gameObject.SetActive(true);

        // j'ai rajouter du son quand une mole spawn
        AudioSource audio = chosen.GetComponent<AudioSource>();
        if (audio != null && spawnSound != null)
        {
            audio.PlayOneShot(spawnSound);
        }
    }
}