// GameManager.cs
using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    public string CurrentCategory { get; private set; }
    public string CurrentRoomNumber { get; private set; }
    
    // Información de categorías
    private Dictionary<string, CategoryInfo> categoryData;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeCategoryData();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void InitializeCategoryData()
    {
        categoryData = new Dictionary<string, CategoryInfo>
        {
            // Coincide con "basicas"
            { "basicas", new CategoryInfo("Materias Básicas", "📚", 
                new List<string> { "101", "102", "103", "104", "105" }) },

            // Coincide con "ingenieria"
            { "ingenieria", new CategoryInfo("Ingeniería", "⚙️", 
                new List<string> { "201", "202", "203", "204", "205" }) },

            // Coincide con "culturales"
            { "culturales", new CategoryInfo("Culturales", "🎭", 
                new List<string> { "301", "302", "303", "304", "305" }) },

            // Coincide con "gobierno"
            { "gobierno", new CategoryInfo("Gobierno", "🏛️", 
                new List<string> { "401", "402", "403" }) },

            // FALTABA ESTA: Coincide con "sociales"
            { "sociales", new CategoryInfo("Ciencias Sociales", "⚖️", 
                new List<string> { "S01", "S02", "S03" }) }, 

            // CORREGIDO: Coincide con "laboratorio de pesados" (el nombre del target)
            { "laboratorio de pesados", new CategoryInfo("Lab. Pesados", "🏋️", 
                new List<string> { "B01", "B02", "B03", "B04" }) },

            // CORREGIDO: Coincide con "laboratorio de ligeros" (el nombre del target)
            { "laboratorio de ligeros", new CategoryInfo("Lab. Ligeros", "🎈", 
                new List<string> { "C01", "C02", "C03", "C04" }) }
        };
    }
    
    public void SetCategory(string category)
    {
        CurrentCategory = category;
    }
    
    public void SetRoomNumber(string roomNumber)
    {
        CurrentRoomNumber = roomNumber;
    }
    
    public CategoryInfo GetCategoryInfo(string category)
    {
        if (categoryData.ContainsKey(category))
            return categoryData[category];
        return null;
    }
}

[System.Serializable]
public class CategoryInfo
{
    public string DisplayName;
    public string Icon;
    public List<string> SuggestedRooms;
    
    public CategoryInfo(string displayName, string icon, List<string> suggestedRooms)
    {
        DisplayName = displayName;
        Icon = icon;
        SuggestedRooms = suggestedRooms;
    }
}