using UnityEngine;
using TMPro;
using DG.Tweening;

public class ProgressUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI counterText;

    private int _totalCount;
    private bool _isCompleted;

    public void BindTo(IProgressSource progressSource)
    {
        if (progressSource == null)
            return;
        _totalCount = progressSource.TotalCount;
        _isCompleted = false;
        progressSource.OnProgressChanged += HandleProgressChanged;
        progressSource.OnCompleted += HandleCompleted;
        if (panel != null)
            panel.SetActive(true);
        HandleProgressChanged(progressSource.CurrentCount);
    }

    private void HandleProgressChanged(int current)
    {
        if (counterText == null) return;

        if (_isCompleted)
        {
            counterText.text = "COMPLETED!";
        }
        else
        {
            int remaining = Mathf.Max(0, _totalCount - current);
            counterText.text = remaining.ToString();
        }
    }

    private void HandleCompleted()
    {
        _isCompleted = true;

        if (counterText != null)
        {
            counterText.text = "COMPLETED!";
        }
    }
    

    public void Hide() => panel?.SetActive(false);
    public void Show() => panel?.SetActive(true);

    private void OnDestroy()
    {
        counterText?.transform.DOKill();
    }
}
