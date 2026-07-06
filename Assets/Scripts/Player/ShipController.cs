using UnityEngine;

namespace RedShift.Player
{
    [RequireComponent(typeof(RedShift.Scanning.ShipStability))]
    public class ShipController : MonoBehaviour
    {
        public float moveSpeed = 8f;
        public float rotateSpeed = 90f;

        void Update()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            transform.Rotate(0f, h * rotateSpeed * Time.deltaTime, 0f);
            transform.position += transform.forward * v * moveSpeed * Time.deltaTime;
        }
    }
}
