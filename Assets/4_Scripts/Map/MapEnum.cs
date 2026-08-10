using System;

namespace TowerDefense.Map
{
    public enum NodeType
    {
        Start,
        Enemy,
        Elite,
        RestSite,
        Shop,
        MysteryEvent,
        Boss
    }

    public enum NodeState
    {
        Locked,     // Tầng chưa tới lượt
        Available,  // Có thể click chọn
        Visited,    // Đã vượt qua
        Disabled    // Bị khóa (do chọn node khác cùng tầng hoặc không chung nhánh)
    }
}
