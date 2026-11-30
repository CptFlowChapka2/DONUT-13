using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SerializedHashSet<T> : ISerializationCallbackReceiver
{
    [SerializeField] private List<T> list = new List<T>();
    public HashSet<T> set = new HashSet<T>();
    
    public void OnBeforeSerialize()
    {
        list = new List<T>(set);
    }

    public void OnAfterDeserialize()
    {
        set = new HashSet<T>(list);
    }
}
