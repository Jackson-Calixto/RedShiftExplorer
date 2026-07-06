using UnityEngine;

namespace RedShift.Visual
{
    public class ShipThrusterVfx : MonoBehaviour
    {
        ParticleSystem leftThruster;
        ParticleSystem rightThruster;
        ParticleSystem.EmissionModule leftEmission;
        ParticleSystem.EmissionModule rightEmission;

        void Start()
        {
            leftThruster = CreateThruster("Thruster L", new Vector3(-0.35f, 0f, -1.1f));
            rightThruster = CreateThruster("Thruster R", new Vector3(0.35f, 0f, -1.1f));
            leftEmission = leftThruster.emission;
            rightEmission = rightThruster.emission;
        }

        ParticleSystem CreateThruster(string name, Vector3 localPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.4f, 0.75f, 1f, 0.9f),
                new Color(1f, 0.5f, 0.15f, 0.7f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 200;

            var emission = ps.emission;
            emission.rateOverTime = 8f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12f;
            shape.radius = 0.08f;

            var colorOverLife = ps.colorOverLifetime;
            colorOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.3f, 0.5f, 1f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLife.color = grad;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = SpaceVisuals.CreateParticleMaterial();

            return ps;
        }

        void Update()
        {
            float thrust = Mathf.Clamp01(Input.GetAxis("Vertical"));
            if (thrust < 0f) thrust = 0f;
            float rate = 10f + thrust * 80f;
            leftEmission.rateOverTime = rate;
            rightEmission.rateOverTime = rate;
        }
    }
}
