using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.AI
{
    // Each state = one small class. They read/write the brain; transitions that depend on
    // perception globally (suspicion, noise, team alerts) live in SentinelBrain.

    internal abstract class SentinelState : IState
    {
        protected readonly SentinelBrain Brain;
        protected SentinelState(SentinelBrain brain) => Brain = brain;
        public abstract string Name { get; }
        public virtual void Enter() { }
        public virtual void Tick(float dt) { }
        public virtual void Exit() { }

        /// <summary>Slow left-right head sweep while standing (looks alive, widens the cone).</summary>
        protected void LookAround(float speedDegrees = 50f)
        {
            Brain.transform.Rotate(0f, Mathf.Sin(Brain.TimeInState * 1.3f) * speedDegrees * Time.deltaTime, 0f);
        }
    }

    /// <summary>Stands at a waypoint and scans, then continues the patrol.</summary>
    internal sealed class SentinelIdleState : SentinelState
    {
        public SentinelIdleState(SentinelBrain b) : base(b) { }
        public override string Name => "Idle";
        public override void Enter() => Brain.Motor.Stop();

        public override void Tick(float dt)
        {
            LookAround();
            if (Brain.PatrolPoints.Length > 0 && Brain.TimeInState >= Brain.Profile.waypointWait)
                Brain.ChangeState(Brain.Patrol);
        }
    }

    /// <summary>Walks the patrol loop point by point.</summary>
    internal sealed class SentinelPatrolState : SentinelState
    {
        public SentinelPatrolState(SentinelBrain b) : base(b) { }
        public override string Name => "Patrol";

        public override void Enter()
        {
            Brain.Motor.SetSpeed(Brain.Profile.patrolSpeed);
            var point = Brain.PatrolPoints[Brain.PatrolIndex % Brain.PatrolPoints.Length];
            if (point != null) Brain.Motor.MoveTo(point.position);
        }

        public override void Tick(float dt)
        {
            if (!Brain.Motor.HasArrived || Brain.TimeInState < 0.3f) return;
            Brain.PatrolIndex = (Brain.PatrolIndex + 1) % Brain.PatrolPoints.Length;
            Brain.ChangeState(Brain.Idle);
        }
    }

    /// <summary>Goes to a noise / glimpse / team alert position and looks around.</summary>
    internal sealed class SentinelInvestigateState : SentinelState
    {
        private float lookTimer;
        public SentinelInvestigateState(SentinelBrain b) : base(b) { }
        public override string Name => "Investigate";

        public override void Enter()
        {
            lookTimer = 0f;
            Brain.Motor.SetSpeed(Brain.Profile.investigateSpeed);
            Brain.Motor.MoveTo(Brain.PointOfInterest);
        }

        public override void Tick(float dt)
        {
            if (!Brain.Motor.HasArrived) return;
            lookTimer += dt;
            LookAround(90f);
            if (lookTimer >= Brain.Profile.investigateLookTime) Brain.ChangeState(Brain.Return);
        }
    }

    /// <summary>Runs after the player; tells the team; loses them after a grace period.</summary>
    internal sealed class SentinelChaseState : SentinelState
    {
        private float lostTimer;
        private float repathTimer;
        public SentinelChaseState(SentinelBrain b) : base(b) { }
        public override string Name => "Chase";

        public override void Enter()
        {
            lostTimer = 0f;
            repathTimer = 0f;
            Brain.Motor.SetSpeed(Brain.Profile.chaseSpeed);
            Brain.BroadcastAlert();
        }

        public override void Tick(float dt)
        {
            var p = Brain.Perception;
            if (p.CanSeePlayer) lostTimer = 0f;
            else lostTimer += dt;

            repathTimer -= dt;
            if (repathTimer <= 0f)
            {
                repathTimer = 0.2f;
                Vector3 target = p.CanSeePlayer ? PlayerLocator.Position : p.LastSeenPosition;
                Brain.Motor.MoveTo(target);
            }

            bool inReach = p.CanSeePlayer && !PlayerLocator.IsDriving &&
                           Vector3.Distance(Brain.transform.position, PlayerLocator.Position) <= Brain.Profile.captureDistance;
            if (inReach) { Brain.ChangeState(Brain.Capture); return; }

            if (lostTimer >= Brain.Profile.lostSightGrace)
            {
                Brain.PointOfInterest = p.LastSeenPosition;
                Brain.ChangeState(Brain.Search);
            }
        }
    }

    /// <summary>Short wind-up next to the player; if they are still in reach, they are caught.</summary>
    internal sealed class SentinelCaptureState : SentinelState
    {
        private const float SecondGrabPause = 1.1f;   // time to break free
        private bool done;
        public SentinelCaptureState(SentinelBrain b) : base(b) { }
        public override string Name => "Capture";

        public override void Enter()
        {
            done = false;
            Brain.Motor.Stop();
            BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Capture, Brain.transform.position);
            BelowTheCity.CameraSystem.CameraShake.Shake(Brain.transform.position, 0.6f);
        }

        public override void Tick(float dt)
        {
            Brain.Motor.FaceTowards(PlayerLocator.Position, 540f);
            float distance = Vector3.Distance(Brain.transform.position, PlayerLocator.Position);
            if (distance > Brain.Profile.captureDistance * 1.5f) { Brain.ChangeState(Brain.Chase); return; }

            if (!done && Brain.TimeInState >= Brain.Profile.captureTime)
            {
                done = true;
                Brain.CatchPlayer();
            }
            // PART 18: the player survived the first grab and did not run: grab again instead of standing still
            else if (done && Brain.TimeInState >= Brain.Profile.captureTime + SecondGrabPause) Brain.ChangeState(Brain.Capture, reenter: true);
        }
    }

    /// <summary>Checks random spots around the last known position, then gives up.</summary>
    internal sealed class SentinelSearchState : SentinelState
    {
        public SentinelSearchState(SentinelBrain b) : base(b) { }
        public override string Name => "Search";

        public override void Enter()
        {
            Brain.Motor.SetSpeed(Brain.Profile.investigateSpeed);
            Brain.Motor.MoveTo(Brain.PointOfInterest);
        }

        public override void Tick(float dt)
        {
            if (Brain.TimeInState >= Brain.Profile.searchDuration) { Brain.ChangeState(Brain.Return); return; }
            if (!Brain.Motor.HasArrived) return;

            LookAround(120f);
            if (NPCMotor.RandomPointNear(Brain.PointOfInterest, Brain.Profile.searchRadius, out var next))
                Brain.Motor.MoveTo(next);
        }
    }

    /// <summary>Walks back to the nearest patrol point (or home) and resumes the routine.</summary>
    internal sealed class SentinelReturnState : SentinelState
    {
        public SentinelReturnState(SentinelBrain b) : base(b) { }
        public override string Name => "Return";

        public override void Enter()
        {
            Brain.Motor.SetSpeed(Brain.Profile.patrolSpeed);
            if (Brain.PatrolPoints.Length > 0)
            {
                Brain.PatrolIndex = Brain.NearestPatrolIndex();
                Brain.Motor.MoveTo(Brain.PatrolPoints[Brain.PatrolIndex].position);
            }
            else
            {
                Brain.Motor.MoveTo(Brain.HomePosition);
            }
        }

        public override void Tick(float dt)
        {
            if (!Brain.Motor.HasArrived || Brain.TimeInState < 0.3f) return;
            Brain.ChangeState(Brain.PatrolPoints.Length > 0 ? (IState)Brain.Patrol : Brain.Idle);
        }
    }

    /// <summary>Shot down for a while: stands still, then reboots and goes back to its round.</summary>
    internal sealed class SentinelStunnedState : SentinelState
    {
        public SentinelStunnedState(SentinelBrain b) : base(b) { }
        public override string Name => "Stunned";
        public override void Enter() => Brain.Motor.Stop();

        public override void Tick(float dt)
        {
            if (Brain.TimeInState >= Brain.Profile.stunTime) Brain.ChangeState(Brain.Return);
        }
    }

    /// <summary>No power: stands still, deaf and blind (energy system hook).</summary>
    internal sealed class SentinelOfflineState : SentinelState
    {
        public SentinelOfflineState(SentinelBrain b) : base(b) { }
        public override string Name => "Offline";
        public override void Enter() => Brain.Motor.Stop();
    }
}
