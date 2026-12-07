using System;

namespace ZooWorld.Game
{
    [Serializable]
    public class StoneMovement : MovementStrategyBase
    {
        public override IMovementStrategy Clone() => new StoneMovement();

        public override void FixedUpdate() { }
    }
}
