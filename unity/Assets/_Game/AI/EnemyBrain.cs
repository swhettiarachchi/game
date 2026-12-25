using Game.Player;
using Game.Weapons;
using UnityEngine;
using UnityEngine.AI;

namespace Game.AI
{
    /// <summary>
    /// A rifleman. Stands guard until he sees, hears or is told about the player. Then: run to cover, hide, stand up, shoot a burst, hide again,
    /// and change to another cover, often from the side.
    /// </summary>
    public sealed class EnemyBrain : MonoBehaviour
    {
        public enum State { Guard, Search, Run, Hide, Shoot, Dead }

        [SerializeField] EnemySettings settings;
        [SerializeField] NavMeshAgent agent;
        [SerializeField] EnemyBody body;
        [SerializeField] EnemyHealth health;
        [SerializeField] EnemyGun gun;
        [SerializeField] Squad squad;
        [SerializeField, Tooltip("On guard he walks between his post and this place")] Vector3 patrolTo;
        [SerializeField] bool patrols;

        float nextThink, notice, seenFor, sinceSeen = 100f, until, leaveAt, nextShot, reloadEnd, nextFlinch;
        int place = -1, burst, shot;
        bool told, reloading, onTheWay;
        Vector3 known, post, postFacing;
        bool away;
        float walked;

        public State Current { get; private set; }
        public bool SeesPlayer { get; private set; }
        /// <summary>Saw the player in the last seconds.</summary>
        public bool InContact => health.Alive && sinceSeen < 6f;
        /// <summary>Knows that somebody is there.</summary>
        public bool Alarmed => health.Alive && Current != State.Guard;
        public bool Alive => health.Alive;
        /// <summary>The cover he goes to or uses, or where he stands.</summary>
        public Vector3 WantedPlace => place >= 0 ? squad.Cover[place].hide : transform.position;
        /// <summary>His rounds were taken.</summary>
        public bool Searched { get; set; }
        /// <summary>Stands or crouches at his hiding place.</summary>
        public bool InCover => Current == State.Hide && place >= 0 && Near(squad.Cover[place].hide, 0.5f);
        public Vector3 Eye => transform.position + Vector3.up * (body.Low ? 1.02f : 1.55f);
        PlayerMotor Player => squad.Player;
        Vector3 PlayerChest => Player.transform.position + Vector3.up * Player.BodyHeight * 0.68f;
        Vector3 PlayerHead => Player.transform.position + Vector3.up * (Player.BodyHeight - 0.14f);

        void Awake()
        {
            agent.updateRotation = false;
            post = transform.position;
            postFacing = transform.forward;
            health.Died += OnDied; // also while the brain is switched off
            nextThink = Time.time + Random.value * settings.thinkInterval;
        }

        void OnEnable() => health.Hurt += OnHurt;

        void OnDisable() => health.Hurt -= OnHurt;
        void OnDestroy() => health.Died -= OnDied;

        /// <summary>Somebody called, or a shot was heard.</summary>
        public void Learn(Vector3 playerPlace)
        {
            if (Current == State.Dead || SeesPlayer) return;
            known = playerPlace;
            told = true;
            if (Current == State.Guard || Current == State.Search) { sinceSeen = Mathf.Max(sinceSeen, 6f); leaveAt = Time.time + settings.loseTime; FindCover(); }
        }

        void Update()
        {
            if (Current == State.Dead)
            {
                if (Time.time > until) { body.Rest(); enabled = false; }
                return;
            }
            float dt = Time.deltaTime;
            sinceSeen += dt;
            if (Time.time >= nextThink)
            {
                nextThink = Time.time + settings.thinkInterval;
                Look(settings.thinkInterval);
            }
            health.Fighting = InContact;
            health.Notice = Current == State.Guard || Current == State.Search ? Mathf.Clamp01(notice) : 0f;
            if (reloading && Time.time >= reloadEnd) { reloading = false; gun.Refill(); }
            switch (Current)
            {
                case State.Guard: UpdateGuard(); break;
                case State.Search: UpdateSearch(); break;
                case State.Run: UpdateRun(); break;
                case State.Hide: UpdateHide(); break;
                case State.Shoot: UpdateShoot(); break;
            }
        }

        void Look(float interval)
        {
            SeesPlayer = squad.PlayerAlive && CanSee();
            if (!SeesPlayer) { notice = Mathf.Max(0f, notice - interval * 0.5f); seenFor = Mathf.Max(0f, seenFor - interval); return; }
            if (Current == State.Guard || Current == State.Search)
            {
                float far = Mathf.InverseLerp(6f, settings.sightRange, Vector3.Distance(transform.position, Player.transform.position));
                float time = Mathf.Lerp(settings.noticeNear, settings.noticeFar, far) * (Player.Current == PlayerMotor.Stance.Crouch ? 1.6f : 1f);
                notice += interval / time;
                if (notice < 1f) return;
            }
            seenFor += interval;
            sinceSeen = 0f;
            known = Player.transform.position;
            told = true;
            if (squad.Call(known, settings.callDelay) && (Current == State.Guard || Current == State.Search)) gun.Effects.Radio(Eye);
            if (Current == State.Guard || Current == State.Search) FindCover();
        }

        bool CanSee()
        {
            Vector3 to = PlayerHead - Eye;
            float distance = to.magnitude;
            bool calm = Current == State.Guard || Current == State.Search;
            if (distance > (calm && !told ? settings.calmRange : settings.sightRange)) return false;
            if (calm && Vector3.Angle(transform.forward, Vector3.ProjectOnPlane(to, Vector3.up)) > settings.sightAngle * 0.5f) return false;
            return Clear(Eye, PlayerHead) || Clear(Eye, PlayerChest);
        }

        static bool Clear(Vector3 a, Vector3 b) => !Physics.Linecast(a, b, GameLayers.WorldMask, QueryTriggerInteraction.Ignore);

        void UpdateGuard()
        {
            if (agent.pathPending) return;
            if (!patrols) { if (away) WalkBack(); return; }
            if (Time.time < until) { body.Hold(); return; }
            if (!agent.hasPath)
            {
                onTheWay = !onTheWay;
                agent.speed = body.WalkSpeed;
                agent.SetDestination(onTheWay ? patrolTo : post);
            }
            else if (agent.remainingDistance > 0.4f)
            {
                Face(agent.desiredVelocity);
                Walk(false);
            }
            else
            {
                Halt();
                until = Time.time + Random.Range(2.5f, 7f);
            }
        }

        /// <summary>A guard without a patrol returns to his post after a search.</summary>
        void WalkBack()
        {
            if (Near(post, 0.5f))
            {
                Halt();
                Face(postFacing);
                body.Hold();
                away = Vector3.Angle(transform.forward, postFacing) > 3f;
                return;
            }
            if (!agent.hasPath)
            {
                agent.speed = body.WalkSpeed;
                agent.SetDestination(post);
                return;
            }
            Face(agent.desiredVelocity);
            Walk(false);
        }

        /// <summary>Moves the legs and makes the steps heard.</summary>
        void Walk(bool run)
        {
            body.Walk(agent.velocity, run);
            walked += agent.velocity.magnitude * Time.deltaTime;
            if (walked < (run ? 1.35f : 0.78f)) return;
            walked = 0f;
            if ((transform.position - Player.transform.position).sqrMagnitude < 625f) gun.Effects.Step(transform.position, run);
        }

        void UpdateSearch()
        {
            if (agent.pathPending) return;
            if (agent.remainingDistance > 1.2f)
            {
                Face(agent.desiredVelocity);
                Walk(false);
                return;
            }
            Halt();
            Face(known - transform.position);
            body.Hold();
            if (Time.time > until) { Current = State.Guard; told = false; away = true; }
        }

        void UpdateRun()
        {
            Vector3 threat = known - transform.position;
            bool close = SeesPlayer && agent.hasPath && agent.remainingDistance < 7f;
            Face(close ? threat : agent.desiredVelocity.sqrMagnitude > 0.1f ? agent.desiredVelocity : threat);
            if (agent.pathPending || (agent.remainingDistance > 0.25f && Time.time < until))
            {
                if (agent.velocity.sqrMagnitude > 0.2f) Walk(true); else body.Hold();
                return;
            }
            leaveAt = Time.time + Random.Range(settings.stayMin, settings.stayMax);
            Hide(Random.Range(0.2f, 0.6f));
        }

        void Hide(float seconds)
        {
            squad.StopShooting(this);
            Halt();
            Current = State.Hide;
            until = Time.time + seconds;
        }

        void UpdateHide()
        {
            Face(known - transform.position);
            if (place >= 0 && !body.Busy && !StepTo(squad.Cover[place].hide)) return;
            bool low = place >= 0 && squad.Cover[place].low;
            if (!body.Busy) body.Crouch(low);
            if (!reloading && gun.Rounds < settings.burstMax)
            {
                reloading = true;
                reloadEnd = Time.time + settings.reloadTime;
                body.Reload(settings.reloadTime);
            }
            body.Hold();
            if (reloading || Time.time < until || body.Busy) return;
            if (sinceSeen > settings.loseTime && Time.time > leaveAt) { StartSearch(); return; }
            // Cover that the player can see behind is no cover
            bool open = place >= 0 && SeesPlayer && Clear(PlayerHead, transform.position + Vector3.up * (low ? 0.7f : 1.4f));
            if (Time.time > leaveAt || open) { FindCover(); return; }
            if (!squad.PlayerAlive || !squad.MayShoot(this)) { until = Time.time + 0.3f; return; }
            Current = State.Shoot;
            body.Crouch(false);
            burst = Random.Range(settings.burstMin, settings.burstMax + 1);
            shot = 0;
            nextShot = Time.time + settings.aimDelay;
            until = Time.time + 3.2f;
        }

        void UpdateShoot()
        {
            Face(known - transform.position);
            if (!squad.PlayerAlive) { Hide(1f); return; }
            if (place >= 0 && shot == 0 && !body.Busy && !StepTo(squad.Cover[place].shoot)) { nextShot = Time.time + settings.aimDelay; return; }
            if (shot == 0 || body.Busy) body.Hold();
            if (Time.time < nextShot || body.Busy) return;
            if (!SeesPlayer || Vector3.Angle(transform.forward, Vector3.ProjectOnPlane(PlayerChest - transform.position, Vector3.up)) > 12f)
            {
                if (Time.time < until) return;
                leaveAt = Mathf.Min(leaveAt, Time.time + (sinceSeen > 3f ? 0f : 3f)); // nothing to shoot at from here
                Hide(0.4f);
                return;
            }
            float chance = EnemyAim.HitChance(settings, shot, Vector3.Distance(Eye, PlayerChest), Player.PlanarSpeed, Player.Current == PlayerMotor.Stance.Crouch, seenFor);
            if (shot == 0) body.Fire();
            gun.Shoot(Eye, PlayerChest, Random.value < chance);
            nextShot = Time.time + 60f / settings.roundsPerMinute;
            if (++shot >= burst || gun.Empty) Hide(Random.Range(settings.pauseMin, settings.pauseMax));
        }

        /// <summary>Walks the last step to a point near him. True when he is there.</summary>
        bool StepTo(Vector3 point)
        {
            if (Near(point, 0.22f)) { Halt(); return true; }
            if (!agent.hasPath && !agent.pathPending) agent.SetDestination(point);
            agent.speed = body.WalkSpeed * 1.3f;
            if (agent.velocity.sqrMagnitude > 0.1f) Walk(false);
            return false;
        }

        bool Near(Vector3 point, float distance)
        {
            Vector3 to = point - transform.position;
            to.y = 0f;
            return to.sqrMagnitude < distance * distance;
        }

        void StartSearch()
        {
            LeaveCover();
            Current = State.Search;
            agent.speed = body.WalkSpeed;
            if (NavMesh.SamplePosition(known, out NavMeshHit near, 3f, NavMesh.AllAreas)) agent.SetDestination(near.position);
            until = Time.time + settings.searchTime;
        }

        /// <summary>Looks for cover that hides him from the known place of the player but lets him shoot over it or around its corner.</summary>
        void FindCover()
        {
            squad.StopShooting(this);
            CoverMap cover = squad.Cover;
            Vector3 threat = known + Vector3.up * 1.6f, me = transform.position, side = squad.FreeSide(this, known);
            int best = -1;
            float bestScore = float.MaxValue;
            for (int i = 0; i < cover.Count; i++)
            {
                ref readonly CoverMap.Place spot = ref cover[i];
                Vector3 p = spot.hide;
                float walk = Vector3.Distance(p, me), away = Vector3.Distance(p, known);
                if (i == place || Mathf.Abs(p.y - me.y) > 2f || walk > settings.coverSearch || away < settings.closest || away > settings.farthest || !cover.Free(i, this)) continue;
                float score = walk + Mathf.Abs(away - 18f) * 0.5f + Random.value * 4f + Vector3.Angle(p - known, side) / 180f * settings.flanking;
                if (score >= bestScore || Clear(threat, p + Vector3.up * (spot.low ? 0.75f : 1.5f)) || !Clear(threat, spot.shoot + Vector3.up * 1.5f)) continue;
                bestScore = score;
                best = i;
            }
            LeaveCover();
            leaveAt = Time.time + Random.Range(settings.stayMin, settings.stayMax);
            if (best < 0) { Hide(0.3f); return; } // stand and fight in the open
            place = best;
            cover.Take(best, this);
            Current = State.Run;
            body.Crouch(false);
            agent.speed = body.RunSpeed;
            agent.SetDestination(cover[best].hide);
            until = Time.time + 8f;
        }

        void LeaveCover()
        {
            squad.Cover.Leave(place, this);
            place = -1;
        }

        void Halt()
        {
            if (agent.enabled && agent.hasPath) agent.ResetPath();
        }

        void Face(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), settings.turnSpeed * Time.deltaTime);
        }

        void OnHurt(Hit hit)
        {
            if (!told || !SeesPlayer) known = Player.transform.position;
            told = true;
            sinceSeen = Mathf.Min(sinceSeen, 3f);
            squad.Call(known, settings.callDelay);
            if (Time.time > nextFlinch && !reloading) { nextFlinch = Time.time + 1.3f; body.Flinch(); nextShot = Time.time + 0.6f; }
            if (Current == State.Guard || Current == State.Search) FindCover();
            else if (Current == State.Shoot) Hide(Random.Range(0.5f, 1.1f));
        }

        void OnDied(Hit hit)
        {
            Current = State.Dead;
            until = Time.time + 6f;
            SeesPlayer = false;
            squad.StopShooting(this);
            LeaveCover();
            agent.enabled = false;
            body.Die(hit.Direction, hit.Head);
        }
    }
}
