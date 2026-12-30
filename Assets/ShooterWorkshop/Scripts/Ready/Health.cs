using System.Collections;
using UnityEngine;

// READY: used by the hero and by the enemies
public class Health : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public bool isPlayer;

    Renderer[] renderers;
    MaterialPropertyBlock flashColor;

    void Awake()
    {
        currentHealth = maxHealth;
        renderers = GetComponentsInChildren<Renderer>();
        flashColor = new MaterialPropertyBlock();
        flashColor.SetColor("_BaseColor", new Color(1f, 0.25f, 0.2f));
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;

        if (currentHealth > 0)
        {
            StopAllCoroutines();
            StartCoroutine(Flash());
            return;
        }

        currentHealth = 0;

        if (isPlayer)
        {
            GameManager.Instance.Lose();
        }
        else
        {
            GameManager.Instance.EnemyKilled();
            Destroy(gameObject);
        }
    }

    IEnumerator Flash()
    {
        foreach (Renderer r in renderers) r.SetPropertyBlock(flashColor);
        yield return new WaitForSeconds(0.1f);
        foreach (Renderer r in renderers) r.SetPropertyBlock(null);
    }
}
