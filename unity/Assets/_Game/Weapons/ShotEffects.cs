using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Flash, tracer, shell and impact for every gun, from a few shared particle systems and sound sources.</summary>
    public sealed class ShotEffects : MonoBehaviour
    {
        const float TracerSpeed = 260f;

        [SerializeField] ParticleSystem flash;
        [SerializeField] ParticleSystem gunSmoke;
        [SerializeField] ParticleSystem tracer;
        [SerializeField] ParticleSystem shell;
        [SerializeField] ParticleSystem dust;
        [SerializeField] ParticleSystem sparks;
        [SerializeField, Tooltip("Moved to each impact or distant gun in turn")] AudioSource[] voices;
        [SerializeField] AudioClip enemyShot;
        [SerializeField, Tooltip("Concrete, metal, wood, snow, rock")] AudioClip[] impacts;
        [SerializeField, Tooltip("Concrete, metal, wood, snow, rock")] Color[] dustColours;

        int next;

        public void Muzzle(Vector3 at, Vector3 direction, float size)
        {
            var one = new ParticleSystem.EmitParams { position = at + direction * 0.05f * size, startSize = Random.Range(0.08f, 0.12f) * size, rotation = Random.Range(0f, 360f) };
            flash.Emit(one, 1);
            one.position = at + direction * 0.16f * size;
            one.startSize *= 0.6f;
            flash.Emit(one, 1);
            gunSmoke.Emit(new ParticleSystem.EmitParams { position = at + direction * 0.1f, velocity = direction * 1.2f + Vector3.up * 0.3f }, 1);
        }

        public void Tracer(Vector3 from, Vector3 to)
        {
            Vector3 path = to - from;
            float length = path.magnitude;
            if (length < 3f) return;
            tracer.Emit(new ParticleSystem.EmitParams { position = from, velocity = path / length * TracerSpeed, startLifetime = length / TracerSpeed }, 1);
        }

        public void Shell(Vector3 at, Vector3 velocity) =>
            shell.Emit(new ParticleSystem.EmitParams { position = at, velocity = velocity, rotation3D = Random.insideUnitSphere * 180f, angularVelocity3D = Random.insideUnitSphere * 900f }, 1);

        public void Impact(in RaycastHit hit)
        {
            SurfaceKind kind = Surface.Of(hit.collider);
            Color colour = dustColours[(int)kind];
            for (int i = 0; i < 4; i++)
                dust.Emit(new ParticleSystem.EmitParams
                {
                    position = hit.point + hit.normal * 0.04f, startColor = colour, startSize = Random.Range(0.10f, 0.26f),
                    velocity = hit.normal * Random.Range(0.6f, 2.2f) + Random.insideUnitSphere * 0.7f
                }, 1);
            if (kind != SurfaceKind.Snow && kind != SurfaceKind.Wood)
                for (int i = 0; i < (kind == SurfaceKind.Metal ? 7 : 2); i++)
                    sparks.Emit(new ParticleSystem.EmitParams { position = hit.point + hit.normal * 0.02f, velocity = (hit.normal + Random.insideUnitSphere * 0.8f) * Random.Range(2f, 6f) }, 1);
            Say(impacts[(int)kind], hit.point, 0.5f);
        }

        /// <summary>A small dark puff of cloth dust. No gore.</summary>
        public void BodyHit(Vector3 at, Vector3 direction)
        {
            for (int i = 0; i < 3; i++)
                dust.Emit(new ParticleSystem.EmitParams
                {
                    position = at, startColor = new Color(0.20f, 0.19f, 0.20f, 0.65f), startSize = Random.Range(0.08f, 0.18f),
                    velocity = -direction * Random.Range(0.4f, 1.2f) + Random.insideUnitSphere * 0.5f
                }, 1);
        }

        public void EnemyShot(Vector3 at) => Say(enemyShot, at, 0.9f);

        void Say(AudioClip clip, Vector3 at, float volume)
        {
            AudioSource voice = voices[next];
            next = (next + 1) % voices.Length;
            voice.transform.position = at;
            voice.pitch = Random.Range(0.94f, 1.06f);
            voice.clip = clip;
            voice.volume = volume;
            voice.Play();
        }
    }
}
