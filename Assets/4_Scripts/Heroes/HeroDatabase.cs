using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HeroInfo
{
    public string heroName;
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

[CreateAssetMenu(fileName = "NewHeroDatabase", menuName = "Database/Hero Database")]
public class HeroDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Hero Data List")]
    public List<HeroInfo> heroList = new List<HeroInfo>();
}
