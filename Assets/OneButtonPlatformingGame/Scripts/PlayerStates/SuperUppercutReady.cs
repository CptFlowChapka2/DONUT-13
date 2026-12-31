using UnityEngine;

namespace OneButtonPlatformingGame.Scripts.PlayerStates
{
    public class SuperUppercutReady : PlayerState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            player.cumulState.currentAction = ActionState.SuperUpperCutReady;
        }

        public override void OnUpdate()
        {
            
        }
    }
}