using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    #region Singleton

    public static CollisionHandler instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion
    [Serializable]
    public struct CategorGroupePair
    {
        public Vector3[] group;
        [SerializeField]public Dictionary<ActionState, int[]> mask;
        public bool groundOrWall;
        public Vector3 dirToCheck;

    }
    [Serializable]
    public struct ValidNbr
    {
        public int grounded;
        public int walled;

    }
    //Manifesto plus bas

    [SerializeField] private CategorGroupePair[] groups = new CategorGroupePair[]{};
    [SerializeField] private int defaultValideForGround = 2;
    [SerializeField] private int defaultValideForWall = 2;
    [SerializeField] private Dictionary<ActionState, ValidNbr> _validNbrsOverride;
    

    [Tooltip("puttin this value to 0 will make the value Epsilon")] [SerializeField]
    private float distToCheck = 0;


    private void OnCollisionEnter()
    {
        ReverifyCumulState(out var hits);
        StateMachine.instance.CheckForChange();
    }

    public void ReverifyCumulState(out (RaycastHit hit, bool hasValue)[][] hits)//export 2 valeurs optionel,aurait put être un simple returnType
    //todo faire une copie de cette fonction qui retourne rien pour évité des opération inutile
    {
        //initialisation pour le check
        Player.instance.cumulState.isGrounded = false;
        Player.instance.cumulState.isOnWall = false;
        if (distToCheck == 0) distToCheck = Mathf.Epsilon;//complétement useless btw

        (int grounded, int wall) validpoint = (0, 0);
        hits = new (RaycastHit hit, bool hasValue)[groups.Length][];
        //
        
        //La boucle de Check
       
        for (var i = 0; i < groups.Length; i++)
        {
            //Pour chaque groupe dans groupe on initalise le bloc de retour
            //C'est un array d'un structAnonyme (tuple) représentant chaque point de check : si il ont touché et quoi et comment.
            hits[i] = new (RaycastHit hit, bool hasValue)[groups[i].group.Length];
            
            //La Methode pour vérifié un groupe entié (théoriquement paralalisable en multi-core et tout mais c'est deja largement overkill comme ça
            ref var cache = ref (groups[i].groundOrWall ? ref validpoint.grounded : ref validpoint.wall);
            //la méthode attend une ref, hors l'information de quoi lui envoé est dans le groupe, ptit ternaire qui renvoi la bonne valeur
            //On utilise le ternaire car ça permet de mettre une condition simple(qui supporte les ref) de manniére rapide
            
            //check combien de point de source de raycast sont positif ...
            CheckGroup(groups[i], i, ref cache, hits);
        }
        
        //...pour au final determiné si on est effectivement au sol ou au wall
        if (validpoint.grounded >= (_validNbrsOverride.TryGetValue(Player.instance.cumulState.currentAction, out var value1) ?
            value1.grounded : defaultValideForGround))
            Player.instance.cumulState.isGrounded = true;
        if (validpoint.wall >= (_validNbrsOverride.TryGetValue(Player.instance.cumulState.currentAction, out var value) ?
                value.walled : defaultValideForWall))
            Player.instance.cumulState.isOnWall = true;
    }

    
    private void CheckGroup(CategorGroupePair group, int associatedIndex,ref int categorie ,
        (RaycastHit hit, bool hasValue)[][] hits)
    {
        for (int i = 0; i < group.group.Length; i++)
        {
            
            //initialisation du bloc de retour n°3
            hits[associatedIndex][i].hit = new RaycastHit();
            hits[associatedIndex][i].hasValue = false;
            //
            if(group.mask.ContainsKey(Player.instance.cumulState.currentAction)&&group.mask[Player.instance.cumulState.currentAction].Contains(i)) continue;
            if (!Physics.Raycast(group.group[i]+transform.position, group.dirToCheck, out var hit, distToCheck)) continue;
            categorie++;//c'est par ref ducoups on modifie directment la valeur sans avoir à la retourné
            hits[associatedIndex][i].hit = hit;
            hits[associatedIndex][i].hasValue = true;
        }
    }
    
#if UNITY_EDITOR
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color=Color.red;
        foreach (var categorGroupePair in groups)       
        {
            foreach (var transform1 in categorGroupePair.group)
            {
                Gizmos.DrawCube(transform1+transform.position,new Vector3(0.01f,0.01f,0.6f));
                Gizmos.DrawLine(transform1+transform.position,transform.position+transform1+categorGroupePair.dirToCheck*distToCheck);
                
            }
        }
    }


#endif

}



//J'ai tout écris mains (les fautes attestent) ,
//pk un ternaire ?
//pk par ref ?
//pk un out et pas un simple return ? 
//pk diable un systéme pratiquement prés à étre opti sur la lune pour un check de collision occurant chaque frame (voir plus)?
//aucune idée ,j'ai ut la vision je suppose .
//Je crois que je deviens fluent en C# c'est terrible