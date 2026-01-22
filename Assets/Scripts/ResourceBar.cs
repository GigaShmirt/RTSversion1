using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ResourceBar : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Image bar;
    [SerializeField] private int currentValue = 100;
    [SerializeField] private int maxValue = 100;

    [Header("Animation Speed")]
    [SerializeField, Range(0, 0.5f)] private float animationTime = 0.25f;

    private Coroutine fillRoutine;

    private void Start()
    {
        UpdateBarAndText();
    }

    private void UpdateBarAndText()
    {
        if (maxValue <= 0)
        {
            maxValue = 0;
            return;
        }

        float fillAmount = (float) currentValue / maxValue;

        bar.fillAmount = fillAmount;
        TriggerFillAnimation();
    }

    public void SetMaxValue(int newMaxValue)
    {
        maxValue = newMaxValue;
        UpdateBarAndText();
    }

    public void SetCurrentValue(int newCurrentValue)
    {
        currentValue = newCurrentValue;
        UpdateBarAndText();
    }

    private void TriggerFillAnimation()
    {
        float targetFill = (float)currentValue / maxValue;

        if (Mathf.Approximately(bar.fillAmount, targetFill))
            return;

        if (fillRoutine != null)
            StopCoroutine(fillRoutine);

        fillRoutine = StartCoroutine(SmoothBarTransition(targetFill));
    }

    private IEnumerator SmoothBarTransition(float targetFill)
    {
        float originalFill = bar.fillAmount;
        float elapsedTime = 0.0f;

        while (elapsedTime < animationTime) 
        {
            elapsedTime += Time.deltaTime;
            float time = elapsedTime / animationTime;
            bar.fillAmount = Mathf.Lerp(originalFill, targetFill, time);

            yield return null;
        }

        bar.fillAmount = targetFill;
    }
}
