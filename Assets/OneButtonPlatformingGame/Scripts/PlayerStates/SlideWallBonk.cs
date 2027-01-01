using UnityEngine;

namespace OneButtonPlatformingGame.Scripts.PlayerStates
{
    public class SlideWallBonk : PlayerState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            player.cumulState.currentAction = ActionState.SlideWallBonk;
            orientationWhenEnteringState = -orientationWhenEnteringState;
        }

        public override void OnExit()
        {
            base.OnExit();
            StateMachine.instance.CheckForChange();
        }
    }
}