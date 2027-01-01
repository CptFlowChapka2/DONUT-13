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
            if (StateMachine.instance.t != stateDatas.framesDatas.anticipation + stateDatas.framesDatas.execution +
                stateDatas.framesDatas.recovery) return;
            player.cumulState.currentAction = ActionState.None;
            StateMachine.instance.CheckForChange();
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}