using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroManager : TroopManager
{
    [Header("Hero Settings")]
    [SerializeField] private HeroDatabase _heroDatabase;
    [SerializeField] private int _heroIndex = 0;

    protected override TroopInfo Stats
    {
        get
        {
            if (_heroDatabase == null || _heroIndex < 0 || _heroIndex >= _heroDatabase.heroList.Count)
                return null;

            var hero = _heroDatabase.heroList[_heroIndex];
            return new TroopInfo
            {
                troopName = hero.heroName,
                minDamage = hero.minDamage,
                maxDamage = hero.maxDamage,
                attackSpeed = hero.attackSpeed,
                physicalResistance = hero.physicalResistance,
                magicResistance = hero.magicResistance,
                maxHealth = hero.maxHealth,
                critRate = hero.critRate,
                critDamage = hero.critDamage,
                moveSpeed = hero.moveSpeed,
                damageType = hero.damageType
            };
        }
    }
}
