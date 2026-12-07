using BelowTheCity.Core;
using BelowTheCity.Energy;
using UnityEngine;

namespace BelowTheCity.AI
{
    internal abstract class MenderState : IState
    {
        protected readonly MenderBrain Brain;
        protected MenderState(MenderBrain brain) => Brain = brain;
        public abstract string Name { get; }
        public virtual void Enter() { }
        public virtual void Tick(float dt) { }
        public virtual void Exit() { }
    }

    /// <summary>Dormant before waking, or waiting where the player told it to.</summary>
    internal sealed class MenderIdleState : MenderState
    {
        public MenderIdleState(MenderBrain b) : base(b) { }
        public override string Name => "Idle";
        public override void Enter() => Brain.Motor.Stop();

        public override void Tick(float dt)
        {
            if (Brain.IsAwake && PlayerLocator.Exists) Brain.Motor.FaceTowards(PlayerLocator.Position, 120f);
        }
    }

    /// <summary>Keeps close to the player; looks for faults near them; watches its battery.</summary>
    internal sealed class MenderFollowState : MenderState
    {
        private float repathTimer;
        public MenderFollowState(MenderBrain b) : base(b) { }
        public override string Name => "Follow";

        public override void Enter()
        {
            Brain.Waiting = false;
            repathTimer = 0f;
        }

        public override void Tick(float dt)
        {
            Brain.Drain(Brain.Profile.drainPerSecondFollow, dt);
            if (Brain.BatteryLow) { Brain.ChangeState(Brain.Recharge); return; }

            if (FaultRegistry.TryGetNearestFault(PlayerLocator.Position, Brain.Profile.assistRadius, out var node))
            {
                Brain.TargetNode = node;
                Brain.ChangeState(Brain.NavigateToFault);
                return;
            }

            repathTimer -= dt;
            if (repathTimer > 0f || !PlayerLocator.Exists) return;
            repathTimer = 0.25f;

            float distance = Vector3.Distance(Brain.transform.position, PlayerLocator.Position);
            if (distance <= Brain.Profile.followDistance) { Brain.Motor.Stop(); return; }
            Brain.Motor.SetSpeed(distance > Brain.Profile.followDistance * 3f ? Brain.Profile.catchUpSpeed : Brain.Profile.followSpeed);
            Brain.Motor.MoveTo(PlayerLocator.Position);
        }
    }

    /// <summary>Walks to the faulty node's repair point.</summary>
    internal sealed class MenderNavigateState : MenderState
    {
        public MenderNavigateState(MenderBrain b) : base(b) { }
        public override string Name => "NavigateToFault";

        public override void Enter()
        {
            Brain.Say(Brain.Profile.repairLine);
            Brain.Motor.SetSpeed(Brain.Profile.catchUpSpeed);
            if (Brain.TargetNode == null || !Brain.Motor.MoveTo(Brain.TargetNode.RepairPoint.position))
                Brain.ChangeState(Brain.Follow);
        }

        public override void Tick(float dt)
        {
            if (Brain.TargetNode == null || Brain.TargetNode.IsRepaired) { Brain.ChangeState(Brain.Follow); return; }
            if (Brain.Motor.HasArrived && Brain.TimeInState > 0.3f) Brain.ChangeState(Brain.Repair);
            else if (Brain.TimeInState > 40f) Brain.ChangeState(Brain.Follow); // unreachable: give up
        }
    }

    /// <summary>Repairs over time (progress is kept on the node if interrupted).</summary>
    internal sealed class MenderRepairState : MenderState
    {
        public MenderRepairState(MenderBrain b) : base(b) { }
        public override string Name => "Repair";

        public override void Enter()
        {
            Brain.Motor.Stop();
            if (Brain.RepairSparks != null) Brain.RepairSparks.Play();
        }

        public override void Exit()
        {
            if (Brain.RepairSparks != null) Brain.RepairSparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        public override void Tick(float dt)
        {
            var node = Brain.TargetNode;
            if (node == null) { Brain.ChangeState(Brain.Follow); return; }
            Brain.Motor.FaceTowards(node.transform.position, 240f);

            Brain.Drain(Brain.Profile.drainPerSecondRepair, dt);
            if (node.AddRepairProgress(dt))
            {
                Brain.Say(Brain.Profile.doneLine);
                Brain.TargetNode = null;
                Brain.ChangeState(Brain.Follow);
                return;
            }
            if (Brain.Battery <= 0f) Brain.ChangeState(Brain.Recharge);
        }
    }

    /// <summary>Goes to the charging station and refills, then resumes following.</summary>
    internal sealed class MenderRechargeState : MenderState
    {
        public MenderRechargeState(MenderBrain b) : base(b) { }
        public override string Name => "Recharge";

        public override void Enter()
        {
            Brain.Say(Brain.Profile.lowBatteryLine);
            Brain.Motor.SetSpeed(Brain.Profile.followSpeed);
            if (Brain.ChargeStation != null) Brain.Motor.MoveTo(Brain.ChargeStation.position);
        }

        public override void Tick(float dt)
        {
            bool atStation = Brain.ChargeStation == null || Brain.Motor.HasArrived;
            if (!atStation) return;
            Brain.Battery = Mathf.Min(Brain.Profile.maxBattery, Brain.Battery + Brain.Profile.rechargePerSecond * dt);
            if (Brain.Battery >= Brain.Profile.maxBattery)
                Brain.ChangeState(Brain.TargetNode != null ? (IState)Brain.NavigateToFault : Brain.Follow);
        }
    }
}
