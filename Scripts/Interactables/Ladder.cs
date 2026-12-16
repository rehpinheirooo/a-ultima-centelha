using UnityEngine;

namespace ChronoSpark.Interactables
{
    /// <summary>
    /// Escada ou cipó (layer Climbable). A base do trigger deve ficar no nível do chão
    /// e o topo no nível da superfície da plataforma onde a escada chega.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Ladder : MonoBehaviour
    {
        private BoxCollider2D area;

        private BoxCollider2D Area => area != null ? area : area = GetComponent<BoxCollider2D>();

        public float CenterX => Area.bounds.center.x;
        public float TopY => Area.bounds.max.y;
        public float BottomY => Area.bounds.min.y;

        private void Reset() => GetComponent<BoxCollider2D>().isTrigger = true;
    }
}
