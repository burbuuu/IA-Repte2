using UnityEngine;

namespace Assets.Scripts.PEC2.Formation
{
    [CreateAssetMenu(fileName = "TriangleFormation", menuName = "PEC2/Formations/Triangle Formation")]
    public sealed class TriangleFormation : FormationPattern
    {
        [SerializeField] private float spacing = 0.5f;
        [SerializeField] private float rowSpacing = 0.5f;

        protected override void BuildSpots(int memberCount)
        {
            if (memberCount <= 0)
            {
                return;
            }

            int row = 1;
            while (_spots.Count < memberCount)
            {
                int rowCount = row + 1;
                float startX = -(rowCount - 1) * spacing * 0.5f;

                for (int i = 0; i < rowCount && _spots.Count < memberCount; i++)
                {
                    Vector3 spot = new Vector3(startX + i * spacing, 0f, -row * rowSpacing);
                    _spots.Add(offsetFromLeader + spot);
                }

                row++;
            }
        }
    }
}
