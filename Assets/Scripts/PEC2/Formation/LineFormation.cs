using UnityEngine;

namespace Assets.Scripts.PEC2.Formation
{
    [CreateAssetMenu(fileName = "LineFormation", menuName = "PEC2/Formations/Line Formation")]
    public sealed class LineFormation : FormationPattern
    {
        [SerializeField] private float spacing = 0.5f;

        protected override void BuildSpots(int memberCount)
        {
            if (memberCount <= 0)
            {
                return;
            }

            float lineWidth = (memberCount - 1) * spacing;
            float startX = -lineWidth * 0.5f;

            for (int i = 0; i < memberCount; i++)
            {
                Vector3 spot = new Vector3(startX + i * spacing, 0f, 0f);
                _spots.Add(offsetFromLeader + spot);
            }
        }

    }
}