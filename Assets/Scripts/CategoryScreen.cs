// CategoryScreen.cs - CORREGIDO
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CategoryScreen : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI categoryNameText;
    public TextMeshProUGUI iconText;
    public Button continueButton;
    public Button scanAgainButton;
    
    void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("❌ GameManager no encontrado");
            return;
        }
        
        DisplayCategory();
        
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);
            
        if (scanAgainButton != null)
            scanAgainButton.onClick.AddListener(OnScanAgainClicked);
    }
    
    void DisplayCategory()
    {
        string category = GameManager.Instance.CurrentCategory;
        CategoryInfo info = GameManager.Instance.GetCategoryInfo(category);
        
        if (info != null)
        {
            if (categoryNameText != null)
                categoryNameText.text = info.DisplayName;
                
            if (iconText != null)
                iconText.text = info.Icon;
                
            Debug.Log($"✓ Mostrando categoría: {info.DisplayName}");
        }
        else
        {
            Debug.LogWarning($"⚠️ No se encontró info para: {category}");
        }
    }
    
    void OnContinueClicked()
    {
        SceneManager.LoadScene("RoomSelectionScene");
    }
    
    void OnScanAgainClicked()
    {
        SceneManager.LoadScene("QRScannerScene");
    }
}