using UnityEngine;

namespace ZooWorld.Game
{
    [CreateAssetMenu(fileName = "AnimalDefinition", menuName = "ZooWorld/Animal Definition")]
    public class AnimalDefinition : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private AnimalType _type;
        [SerializeField] private Animal _prefab;
        [SerializeReference] private IMovementStrategy _movement;

        public string Name => _name;
        public AnimalType Type => _type;
        public IMovementStrategy Movement => _movement;
        public Animal Prefab => _prefab;
    }
}
