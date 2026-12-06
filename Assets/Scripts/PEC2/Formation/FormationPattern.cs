using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.PEC2.Formation
{
    public abstract class FormationPattern : ScriptableObject
    {
        [SerializeField] protected Vector3 offsetFromLeader;
        
        protected readonly List<Vector3> _spots = new List<Vector3>();
        
        public IReadOnlyList<Vector3> Spots => _spots;
        public int Count => _spots.Count;

        public void RebuildFormation(int memberCount)
        {
            if (memberCount < 0)
            {
                Debug.LogError($"{nameof(memberCount)} should be greater than or equal to zero");
                return;
            }
            
            _spots.Clear();
            if (_spots.Capacity < memberCount)
            {
                _spots.Capacity = memberCount;
            }
            
            BuildSpots(memberCount);
        }

        public Vector3 GetSpot(int index)
        {
            if (index < 0 || index >= _spots.Count)
            {
                Debug.LogWarning($"Formation slot index {index} is out of range (Count: {_spots.Count}).");
                return offsetFromLeader;
            }

            return _spots[index];
        }
        
        protected abstract void BuildSpots(int memberCount);
    }
}