using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class RoomSelectionScreen : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField roomNumberInput;
    public Button submitButton;
    public Transform suggestedRoomsContainer;
    public GameObject roomButtonPrefab;
    public TextMeshProUGUI titleText;
    
    void Start()
    {
        // Verificar que GameManager existe
        if (GameManager.Instance == null)
        {
            Debug.LogError("❌ GameManager no encontrado. Asegúrate de tener un GameObject con GameManager.cs en la escena anterior.");
            return;
        }
        
        if (titleText != null)
            titleText.text = "Ingresa el número de salón";
        
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnSubmitClicked);
            submitButton.interactable = false;
        }
        
        if (roomNumberInput != null)
        {
            roomNumberInput.onValueChanged.AddListener(OnInputChanged);
        }
        
        CreateSuggestedRoomButtons();
    }
    
    void CreateSuggestedRoomButtons()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("❌ GameManager.Instance es null");
            return;
        }
        
        string category = GameManager.Instance.CurrentCategory;
        
        if (string.IsNullOrEmpty(category))
        {
            Debug.LogWarning("⚠️ No hay categoría seleccionada");
            return;
        }
        
        CategoryInfo info = GameManager.Instance.GetCategoryInfo(category);
        
        if (info != null && info.SuggestedRooms != null)
        {
            foreach (string room in info.SuggestedRooms)
            {
                if (roomButtonPrefab != null && suggestedRoomsContainer != null)
                {
                    GameObject buttonObj = Instantiate(roomButtonPrefab, suggestedRoomsContainer);
                    Button button = buttonObj.GetComponent<Button>();
                    TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                    
                    if (buttonText != null)
                        buttonText.text = room;
                    
                    string roomNumber = room; // Capturar valor para el closure
                    if (button != null)
                        button.onClick.AddListener(() => OnSuggestedRoomClicked(roomNumber));
                }
            }
            
            Debug.Log($"✓ {info.SuggestedRooms.Count} botones de salones creados");
        }
        else
        {
            Debug.LogWarning($"⚠️ No hay información para la categoría: {category}");
        }
    }
    
    void OnSuggestedRoomClicked(string roomNumber)
    {
        if (roomNumberInput != null)
        {
            roomNumberInput.text = roomNumber;
        }
    }
    
    void OnInputChanged(string value)
    {
        if (submitButton != null)
        {
            submitButton.interactable = !string.IsNullOrEmpty(value.Trim());
        }
    }
    
    void OnSubmitClicked()
    {
        if (roomNumberInput == null)
            return;
            
        string roomNumber = roomNumberInput.text.Trim();
        
        if (!string.IsNullOrEmpty(roomNumber))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetRoomNumber(roomNumber);
                SceneManager.LoadScene("RouteScene");
            }
            else
            {
                Debug.LogError("❌ GameManager no disponible");
            }
        }
    }
}