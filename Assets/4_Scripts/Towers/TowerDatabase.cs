using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class TowerInfo
{                  
    public string towerName;   
    public int nextLvUpgradeCost;     
    public int costWhenSelling; 
    public float attackRange;        
    public DamageType damageType;
    public float minDamage;     
    public float maxDamage;                
    public float attackSpeed;          
    public float critRate;
    public float critDamage;  
}

// Tạo Menu để tạo file Asset lưu trữ
[CreateAssetMenu(fileName = "NewTowerDatabase", menuName = "Database/Tower Database")]
public class TowerDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl; 

    [Header("Tower Data List")]
    public List<TowerInfo> towerList = new List<TowerInfo>();
}
