using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: the dragon circles over the city behind the main menu. Only a picture: nothing is written to the save.</summary>
    public sealed class MenuDragon : MonoBehaviour
    {
        [SerializeField] private DragonMount dragon;
        [SerializeField] private Vector3 centre = new Vector3(24f, 15f, 66f);
        [SerializeField, Min(5f)] private float radius = 20f;

        private void Start() => dragon.Circle(centre, radius);
    }
}
