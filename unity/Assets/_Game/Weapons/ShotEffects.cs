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
        [SerializeField] AudioClip[] enemyShots, passes;
        [SerializeField] AudioClip radio;
        [SerializeField, Tooltip("Quieter than the shots, heard only nearby")] AudioSource[] stepVoices;
        [SerializeField] StepSounds steps;
        [SerializeField, Tooltip("Concrete, metal, wood, snow, rock")] AudioClip[] impacts;
        [SerializeField, Tooltip("Concrete, metal, wood, snow, rock")] Color[] dustColours;

        [SerializeField] AudioClip explosion;

        int next, nextStep;

        /// <summary>Grenade: bright core, thrown dirt, smoke and sparks.</summary>
        public void Explosion(Vector3 at)
        {
            for (int i = 0; i < 6; i++) flash.Emit(new ParticleSystem.EmitParams { position = at + Vector3.up * 0.4f + Random.insideUnitSphere * 0.5f, startSize = Random.Range(1.2f, 2.8f), startLifetime = Random.Range(0.06f, 0.16f), rotation = Random.Range(0f, 360f) }, 1);
            for (int i = 0; i < 34; i++)
            {
                Vector3 way = Random.onUnitSphere; way.y = Mathf.Abs(way.y) + 0.35f;
                float shade = Random.Range(0.14f, 0.34f);
                dust.Emit(new ParticleSystem.EmitParams { position = at + way * 0.3f, startColor = new Color(shade, shade, shade * 1.05f, 0.8f), startSize = Random.Range(0.6f, 1.7f), startLifetime = Random.Range(0.6f, 1.7f), velocity = way * Random.Range(1.5f, 6f) }, 1);
            }
            for (int i = 0; i < 26; i++) sparks.Emit(new ParticleSystem.EmitParams { position = at + Vector3.up * 0.2f, velocity = (Random.onUnitSphere + Vector3.up * 0.6f) * Random.Range(5f, 13f) }, 1);
            Say(explosion, at, 1f);
        }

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

        public void EnemyShot(Vector3 at) => Say(enemyShots[Random.Range(0, enemyShots.Length)], at, 0.9f);

        /// <summary>A bullet that flies close by the ear.</summary>
        public void Pass(Vector3 from, Vector3 to, Vector3 ear)
        {
            Vector3 path = to - from;
            float along = Vector3.Dot(ear - from, path) / Mathf.Max(0.01f, path.sqrMagnitude);
            Vector3 nearest = from + path * Mathf.Clamp01(along);
            if ((nearest - ear).sqrMagnitude < 9f) Say(passes[Random.Range(0, passes.Length)], nearest, 0.8f);
        }

        public void Radio(Vector3 at) => Say(radio, at, 0.55f);

        public void Step(Vector3 feet, bool run)
        {
            AudioSource voice = stepVoices[nextStep];
            nextStep = (nextStep + 1) % stepVoices.Length;
            voice.transform.position = feet;
            voice.pitch = Random.Range(0.92f, 1.04f);
            voice.PlayOneShot(steps.Pick(feet), run ? 0.75f : 0.4f);
        }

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
