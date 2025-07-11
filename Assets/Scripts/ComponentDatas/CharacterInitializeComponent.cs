using Unity.Entities;

namespace Assets.Scripts.ComponentDatas
{
    // Component data for character initialization
    public struct InitializeCharacterFlag : IComponentData, IEnableableComponent { }

    // Component data for randomization
    public struct Randomizer : IComponentData
    {
        public Unity.Mathematics.Random randomizer;
    }
}
