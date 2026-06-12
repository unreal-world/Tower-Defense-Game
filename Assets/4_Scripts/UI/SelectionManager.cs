using System;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; private set; }

    public static event Action<IStatsProvider> OnSelectionChanged;

    private IStatsProvider _selectedUnit;
    public IStatsProvider SelectedUnit => _selectedUnit;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        // Check if selected unit is no longer active (e.g. killed, sold)
        if (_selectedUnit != null && !_selectedUnit.IsActive())
        {
            Deselect();
        }

        // Detect mouse click in world to select/deselect
        if (Input.GetMouseButtonDown(0))
        {
            // If clicking on UI, ignore selection change
            if (UIManager.Instance != null && UIManager.Instance.IsHoveringUI())
                return;

            // If BuildManager is placing a tower or setting a rally point, don't interrupt selection
            if (BuildManager.Instance != null && BuildManager.Instance.IsPlacingOrRallying)
                return;

            if (Camera.main != null)
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);

                IStatsProvider clickedUnit = null;

                foreach (var hit in hits)
                {
                    // Check if it's directly a selectable (Enemy, Troop, Hero)
                    IStatsProvider provider = hit.GetComponent<IStatsProvider>();
                    if (provider != null)
                    {
                        clickedUnit = provider;
                        break;
                    }

                    // Check if it's a PlaceForTower that contains a tower
                    PlaceForTower place = hit.GetComponent<PlaceForTower>();
                    if (place != null && place.HasTower)
                    {
                        BaseTower tower = place._towerObj.GetComponent<BaseTower>();
                        if (tower != null)
                        {
                            clickedUnit = tower;
                            break;
                        }
                    }
                }

                if (clickedUnit != null)
                {
                    Select(clickedUnit);
                }
                else
                {
                    // If we clicked on empty space, deselect
                    Deselect();
                }
            }
        }
    }

    public void Select(IStatsProvider unit)
    {
        if (_selectedUnit == unit)
            return;

        _selectedUnit = unit;
        OnSelectionChanged?.Invoke(_selectedUnit);
    }

    public void Deselect()
    {
        if (_selectedUnit == null)
            return;

        _selectedUnit = null;
        OnSelectionChanged?.Invoke(null);
    }
}
