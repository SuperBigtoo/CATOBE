using Unity.Entities;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    // Component data for character tags
    public enum CharacterTag
    {
        Player = 0,
        Friendly = 1,
        Enemy = 2,
        Companion = 3
    }

    public interface ICharacterTag : IComponentData { }

    public struct PlayerUnitTag : ICharacterTag { }

    public struct FriendlyUnitTag : ICharacterTag { }

    public struct EnemyUnitTag : ICharacterTag { }

    public struct CompanionUnitTag : ICharacterTag { }
}
