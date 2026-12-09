using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace OneButtonPlatformingGame.Tool_StateConnector_ET
{
    public class StateManager : MonoBehaviour
    {
        [SerializeField] private Dictionary<CumulState, Transition> allStates = new Dictionary<CumulState, Transition>();
    }

    [Serializable]
    public struct Transition
    {
        public PlayerState state;
        public AnimationClip transition;
        
        public Transition(PlayerState s, AnimationClip t)
        {
            state = s;
            transition = t;
        }
    }
}
