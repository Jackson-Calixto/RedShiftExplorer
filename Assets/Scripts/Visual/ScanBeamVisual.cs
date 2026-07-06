using UnityEngine;
using RedShift.Scanning;

namespace RedShift.Visual
{
    [RequireComponent(typeof(RedShiftScanner))]
    public class ScanBeamVisual : MonoBehaviour
    {
        LineRenderer line;
        RedShiftScanner scanner;

        void Awake()
        {
            scanner = GetComponent<RedShiftScanner>();
            line = gameObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.08f;
            line.endWidth = 0.02f;
            line.material = ShaderCache.CreateMaterial(ShaderCache.Unlit);
            line.startColor = new Color(1f, 0.35f, 0.2f, 0.85f);
            line.endColor = new Color(1f, 0.2f, 0.1f, 0.1f);
            line.enabled = false;
        }

        void Update()
        {
            if (scanner == null || !scanner.IsScanning)
            {
                line.enabled = false;
                return;
            }

            line.enabled = true;
            line.SetPosition(0, transform.position);
            line.SetPosition(1, transform.position + transform.forward * 12f);

            float pulse = 0.5f + Mathf.Sin(Time.time * 8f) * 0.5f;
            line.startColor = Color.Lerp(new Color(1f, 0.3f, 0.15f), new Color(1f, 0.6f, 0.3f), pulse);
        }
    }
}
