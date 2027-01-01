using System.Collections.Generic;
using UnityEngine;

namespace OneButtonPlatformingGame.Tool_StateConnector_ET.ScriptableOBject
{
    [CreateAssetMenu(fileName = "CollisionHandlerData", menuName = "CollisionHandlerData", order = 0)]
    public class CollisionHandlerData : ScriptableObject
    {
        [SerializeField] public CollisionHandler.CategorGroupePair[] groups = new CollisionHandler.CategorGroupePair[]{};
        [SerializeField] public int defaultValideForGround = 2;
        [SerializeField] public int defaultValideForWall = 2;
        [SerializeField] public Dictionary<ActionState, CollisionHandler.ValidNbr> _validNbrsOverride;
        public float distToCheck = 0;

        public void Create(
            CollisionHandler.CategorGroupePair[] gs,
            int dVFG,
            int dVFW,
            Dictionary<ActionState, CollisionHandler.ValidNbr> _vNBRover,
            float dtc)
        {
            groups = new CollisionHandler.CategorGroupePair[gs.Length];
            gs.CopyTo(groups,0);
            defaultValideForGround = dVFG;
            defaultValideForWall = dVFW;
            _validNbrsOverride = new Dictionary<ActionState, CollisionHandler.ValidNbr>(_vNBRover);
            distToCheck = dtc;
        }
    }
}