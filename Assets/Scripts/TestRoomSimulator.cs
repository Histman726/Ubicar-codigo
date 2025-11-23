using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TestRoomSimulator : MonoBehaviour
{
    public TMP_InputField roomNumberInput;
    public Button submitButton;
    
    [Header("Shortcuts")]
    public KeyCode quickSubmitKey = KeyCode.Return;
    
    void Start()
    {
        Debug.Log("═══════════════════════════════════════");
        Debug.Log("🎮 SIMULADOR DE SELECCIÓN DE SALÓN");
        Debug.Log("ENTER = Enviar número de salón");
        Debug.Log("═══════════════════════════════════════");
    }
    
    void Update()
    {
        // Presionar Enter para enviar
        if (Input.GetKeyDown(quickSubmitKey))
        {
            if (submitButton && submitButton.interactable)
            {
                Debug.Log($"⌨️ Simulando click en Submit (Salón: {roomNumberInput?.text})");
                submitButton.onClick.Invoke();
            }
        }
        
        // Números rápidos
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetQuickRoom("101");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetQuickRoom("201");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetQuickRoom("301");
        }
    }
    
    void SetQuickRoom(string roomNumber)
    {
        if (roomNumberInput)
        {
            roomNumberInput.text = roomNumber;
            Debug.Log($"⌨️ Salón rápido: {roomNumber}");
        }
    }
}