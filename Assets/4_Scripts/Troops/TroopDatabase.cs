using System;
using System.Collections.Generic;
using UnityEngine;

// Tạo Menu để tạo file Asset lưu trữ
[CreateAssetMenu(fileName = "NewTroopDatabase", menuName = "Database/Troop Database")]
public class TroopDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl; 

    [Header("Troop Data List")]
    public List<TroopInfo> troopList = new List<TroopInfo>();
}

[Serializable]
public class TroopInfo
{                    
    public string troopName;                        
    public float minDamage;             
    public float maxDamage;              
    public float attackSpeed;          
    public float physicalResistance;   
    public float magicResistance;      
    public float maxHealth;     
    public float critRate;
    public float critDamage;     
    public float moveSpeed;
    public DamageType damageType;    
}
