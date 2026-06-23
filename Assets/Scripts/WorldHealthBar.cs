using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    public Enemy enemy;
    public Image fillImage;

    private void Start()
    {
        if (enemy == null)
        {
            enemy = GetComponentInParent<Enemy>();
        }

        if (fillImage == null)
        {
            fillImage = GetComponentInChildren<Image>();
        }
    }

    private void LateUpdate()
    {
        if (enemy == null || fillImage == null) return;

        fillImage.fillAmount = enemy.GetHealthPercent();

        if (Camera.main != null)
        {
            transform.LookAt(transform.position + Camera.main.transform.forward);
        }
    }
}