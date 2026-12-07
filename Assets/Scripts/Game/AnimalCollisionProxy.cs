using UnityEngine;

namespace ZooWorld.Game
{
    public class AnimalCollisionProxy : MonoBehaviour
    {
        private Animal _animal;

        public void Initialize(Animal animal)
        {
            _animal = animal;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_animal != null)
            {
                _animal.HandleCollision(collision);
            }
        }
    }
}
