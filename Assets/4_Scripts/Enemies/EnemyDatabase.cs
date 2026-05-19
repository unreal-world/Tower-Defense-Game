using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyInfo
{
    //public int id;                     
    public string enemyName;           
    public int currencyReward;        
    public EnemyType enemyType;        
    public float maxHealth;              
    public float minDamage;             
    public float maxDamage;              
    public float attackSpeed;          
    public float physicalResistance;   
    public float magicResistance;      
}

// Tạo Menu để tạo file Asset lưu trữ
[CreateAssetMenu(fileName = "NewEnemyDatabase", menuName = "Database/Enemy Database")]
public class EnemyDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl; 

    [Header("Enemy Data List")]
    public List<EnemyInfo> enemyList = new List<EnemyInfo>();
}