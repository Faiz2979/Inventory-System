using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Main UI")]
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private GameObject hotbarUI;

    [Header("Side Panels")]
    [SerializeField] private GameObject armorUI;
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private GameObject chestUI;

    [Header("Background")]
    [SerializeField] private GameObject backgroundUI;

    [Header("Other UI")]
    [SerializeField] private GameObject[] otherUI;

    [Header("Layout")]
    [SerializeField] private RectTransform inventoryRect;
    [SerializeField] private RectTransform hotbarRect;

        [Header("Input")]
    [SerializeField] private InputActionReference openInventoryAction;
    private bool isInventoryOpen;

    private void Awake()
    {
        Instance = this;
    }

    #region Inventory

    private void OnEnable()
    {
       openInventoryAction.action.Enable();
       openInventoryAction.action.performed += ToggleInventory; 
    }

    public void OpenInventory()
    {
        isInventoryOpen = true;

        inventoryUI.SetActive(true);
        hotbarUI.SetActive(true);
        otherUI[0].SetActive(true);
        OpenArmor();

        UpdateBackground();
    }

    public void CloseInventory()
    {
        isInventoryOpen = false;

        inventoryUI.SetActive(false);
        hotbarUI.SetActive(false);

        CloseSidePanels();

        ResetLayout();

        UpdateBackground();
    }

    #endregion

    #region Armor

    public void OpenArmor()
    {
        CloseSidePanels();

        armorUI.SetActive(true);
        RectTransform armorRect = armorUI.GetComponent<RectTransform>();
        armorRect.anchoredPosition = new Vector2(-200, armorRect.anchoredPosition.y);

        ResetLayout();

        UpdateBackground();
    }

    #endregion

    #region Crafting

    public void OpenCrafting()
    {
        OpenInventory();

        CloseSidePanels();

        craftingPanel.SetActive(true);

        SetSideLayout();

        UpdateBackground();
    }

    #endregion

    #region Chest

    public void OpenChest()
    {
        OpenInventory();

        CloseSidePanels();

        chestUI.SetActive(true);

        SetSideLayout();

        UpdateBackground();
    }

    #endregion

    #region Side Panels

    private void CloseSidePanels()
    {
        armorUI.SetActive(false);
        craftingPanel.SetActive(false);
        chestUI.SetActive(false);
    }

    #endregion

    #region Layout

    private void SetSideLayout()
    {
        SetHotbarStretch(500f, 500f);

        inventoryRect.anchoredPosition =
            new Vector2(
                400f,
                inventoryRect.anchoredPosition.y
            );
    }

    private void ResetLayout()
    {
        SetHotbarStretch(500f, 500f);

        inventoryRect.anchoredPosition =
            new Vector2(
                0f,
                inventoryRect.anchoredPosition.y
            );
    }

    private void SetHotbarStretch(float left, float right)
    {
        hotbarRect.offsetMin =
            new Vector2(left, hotbarRect.offsetMin.y);

        hotbarRect.offsetMax =
            new Vector2(-right, hotbarRect.offsetMax.y);
    }

    #endregion

    #region Background

    private void UpdateBackground()
    {
        bool anyUIOpen =
            inventoryUI.activeSelf ||
            hotbarUI.activeSelf ||
            armorUI.activeSelf ||
            craftingPanel.activeSelf ||
            chestUI.activeSelf;

        backgroundUI.SetActive(anyUIOpen);
    }

    #endregion

    #region Global

    public void CloseAllUI()
    {
        isInventoryOpen = false;

        inventoryUI.SetActive(false);
        hotbarUI.SetActive(false);

        CloseSidePanels();

        ResetLayout();

        foreach (GameObject ui in otherUI)
        {
            ui.SetActive(false);
        }

        UpdateBackground();
    }

    #endregion

    #region Input

    public void ToggleInventory(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (isInventoryOpen)
        {
            CloseAllUI();
        }
        else
        {
            OpenInventory();
        }
    }

    #endregion
}