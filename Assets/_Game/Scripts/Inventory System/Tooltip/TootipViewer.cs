using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TooltipViewer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image backgroundImage;

    [SerializeField] private Vector2 offset;

    public static TooltipViewer Instance { get; private set; }

    private bool isShowing;

    private void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        HideTooltip();
    }

    public void ShowTooltip(string title, string description, PointerEventData eventData)
    {
        titleText.text = title;
        descriptionText.text = description;

        backgroundImage.enabled = true;
        titleText.enabled = true;
        descriptionText.enabled = true;

        // Hanya set posisi saat pertama kali muncul
        if (!isShowing)
        {
            transform.position = eventData.position + offset;
            isShowing = true;
        }
    }

    public void HideTooltip()
    {
        backgroundImage.enabled = false;
        titleText.enabled = false;
        descriptionText.enabled = false;

        isShowing = false;
    }
}