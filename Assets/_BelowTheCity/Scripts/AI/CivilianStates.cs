using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.AI
{
    internal abstract class CivilianState : IState
    {
        protected readonly CivilianBrain Brain;
        protected CivilianState(CivilianBrain brain) => Brain = brain;
        public abstract string Name { get; }
        public virtual void Enter() { }
        public virtual void Tick(float dt) { }
        public virtual void Exit() { }
    }

    /// <summary>Stands for a random time, then wanders (unless stationary).</summary>
    internal sealed class CivilianIdleState : CivilianState
    {
        private float duration;
        public CivilianIdleState(CivilianBrain b) : base(b) { }
        public override string Name => "Idle";

        public override void Enter()
        {
            Brain.Motor.Stop();
            var range = Brain.Profile.idleTimeRange;
            duration = Random.Range(range.x, range.y);
        }

        public override void Tick(float dt)
        {
            if (Brain.Profile.stationary || Brain.TimeInState < duration) return;
            float distanceHome = Vector3.Distance(Brain.transform.position, Brain.Home);
            Brain.ChangeState(distanceHome > Brain.Profile.homeRadius ? (IState)Brain.Return : Brain.Wander);
        }
    }

    /// <summary>Walks to a wander point (or a random NavMesh point) near home.</summary>
    internal sealed class CivilianWanderState : CivilianState
    {
        public CivilianWanderState(CivilianBrain b) : base(b) { }
        public override string Name => "Wander";

        public override void Enter()
        {
            Brain.Motor.SetSpeed(Brain.Profile.walkSpeed * Random.Range(0.85f, 1.15f));
            Vector3 target;
            if (!WanderPoint.TryPickNear(Brain.Home, Brain.Profile.wanderRadius, Brain.transform.position, out target))
                NPCMotor.RandomPointNear(Brain.Home, Brain.Profile.wanderRadius, out target);
            if (!Brain.Motor.MoveTo(target)) Brain.ChangeState(Brain.Idle);
        }

        public override void Tick(float dt)
        {
            if (Brain.Motor.HasArrived && Brain.TimeInState > 0.3f) Brain.ChangeState(Brain.Idle);
            else if (Brain.TimeInState > 40f) Brain.ChangeState(Brain.Idle); // safety timeout
        }
    }

    /// <summary>Stops and watches the player for a moment.</summary>
    internal sealed class CivilianObserveState : CivilianState
    {
        public CivilianObserveState(CivilianBrain b) : base(b) { }
        public override string Name => "Observe";
        public override void Enter() => Brain.Motor.Stop();

        public override void Tick(float dt)
        {
            Brain.Motor.FaceTowards(PlayerLocator.Position, 240f);
            bool lost = !Brain.Perception.CanSeePlayer && Brain.TimeInState > 1f;
            if (lost || Brain.TimeInState >= Brain.Profile.observeTime) Brain.ChangeState(Brain.Idle);
        }
    }

    /// <summary>Runs away from the danger, shouting.</summary>
    internal sealed class CivilianReactState : CivilianState
    {
        public CivilianReactState(CivilianBrain b) : base(b) { }
        public override string Name => "React";

        public override void Enter()
        {
            Brain.Say(Brain.RandomLine(panic: true), 2f);
            Brain.Motor.SetSpeed(Brain.Profile.runSpeed);
            Vector3 away = Brain.transform.position - Brain.ThreatPosition;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = -Brain.transform.forward;
            Vector3 target = Brain.transform.position + away.normalized * Brain.Profile.fleeDistance;
            // Way blocked (wall, water)? Run to any reachable point instead.
            if (!Brain.Motor.MoveTo(target) &&
                NPCMotor.RandomPointNear(Brain.transform.position, Brain.Profile.fleeDistance, out var fallback))
                Brain.Motor.MoveTo(fallback);
        }

        public override void Tick(float dt)
        {
            if (Brain.TimeInState >= Brain.Profile.reactDuration || (Brain.Motor.HasArrived && Brain.TimeInState > 1.5f))
                Brain.ChangeState(Brain.Return);
        }
    }

    /// <summary>Walks back home after fleeing or wandering too far.</summary>
    internal sealed class CivilianReturnState : CivilianState
    {
        public CivilianReturnState(CivilianBrain b) : base(b) { }
        public override string Name => "Return";

        public override void Enter()
        {
            Brain.Motor.SetSpeed(Brain.Profile.walkSpeed);
            if (!Brain.Motor.MoveTo(Brain.Home)) Brain.ChangeState(Brain.Idle);
        }

        public override void Tick(float dt)
        {
            if ((Brain.Motor.HasArrived && Brain.TimeInState > 0.3f) || Brain.TimeInState > 45f) Brain.ChangeState(Brain.Idle);
        }
    }

    /// <summary>Faces the player and says a line (mission givers say their custom line).</summary>
    internal sealed class CivilianInteractState : CivilianState
    {
        public CivilianInteractState(CivilianBrain b) : base(b) { }
        public override string Name => "Interact";

        public override void Enter()
        {
            Brain.Motor.Stop();
            Brain.Say(Brain.RandomLine(panic: false), Brain.Profile.talkTime);
        }

        public override void Tick(float dt)
        {
            if (Brain.TalkPartner != null) Brain.Motor.FaceTowards(Brain.TalkPartner.position, 300f);
            if (Brain.TimeInState >= Brain.Profile.talkTime) Brain.ChangeState(Brain.Idle);
        }
    }
}
