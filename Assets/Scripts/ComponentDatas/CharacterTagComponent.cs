using Unity.Entities;

namespace Assets.Scripts.ComponentDatas
{
    // Component data for character tags
    public enum CharacterTag
    {
        Player = 0,
        Friendly = 1,
        Hostile = 2,
        Companion = 3
    }

    public interface ICharacterTag : IComponentData { }

    public struct PlayerUnitTag : ICharacterTag { }

    public struct FriendlyUnitTag : ICharacterTag { }

    public struct HostileUnitTag : ICharacterTag { }

    public struct CompanionUnitTag : ICharacterTag { }
}
