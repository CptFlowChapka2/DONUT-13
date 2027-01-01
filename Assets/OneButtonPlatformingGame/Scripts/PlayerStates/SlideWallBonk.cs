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

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (ReadFrameState() != FrameState.Relachement) return;
            player.cumulState.currentAction = ActionState.None;
            StateMachine.instance.CheckForChange();

        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}