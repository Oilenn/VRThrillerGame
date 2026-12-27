using System.Collections.Generic;
using UnityEngine;

// Each fighter owns a place on the attack ring and reserves its next physics step.
internal sealed class SkeletonFormation
{
    private const int SlotCount = 8;
    private const float JoinDistance = 5f;
    private const float Spacing = 0.04f;
    private const float PlayerClearance = 0.95f;

    private readonly EnemyMovement self;
    private readonly List<EnemyMovement> fighters;
    private int slot = -1;
    private double stepTime = -1;
    private Vector3 reservedStep;

    public SkeletonFormation(EnemyMovement self, List<EnemyMovement> fighters)
    {
        this.self = self;
        this.fighters = fighters;
    }

    public void Release()
    {
        slot = -1;
        reservedStep = Vector3.zero;
    }

    public bool TryFlank(Vector3 start, Vector3 toPlayer, float reach, out Vector3 travel)
    {
        travel = Vector3.zero;
        if (toPlayer.sqrMagnitude > JoinDistance * JoinDistance || !HasPartner(start + toPlayer))
        {
            slot = -1;
            return false;
        }

        float radius = reach * 0.92f;
        Vector3 target = start + toPlayer;
        if (slot < 0 || !self.CanStandAt(target, Offset(slot, radius)))
            slot = ChooseSlot(start, target, radius);

        if (slot < 0)
            return false;

        AvoidCrossing(target, radius);
        Vector3 offset = Offset(slot, radius);
        float angle = Vector3.SignedAngle(-toPlayer, offset, Vector3.up);
        if (Mathf.Abs(angle) > 40f)
        {
            // Pass behind fighters already in melee range, then close in from the side.
            Vector3 radial = Quaternion.AngleAxis(Mathf.Sign(angle) * 30f, Vector3.up) * -toPlayer.normalized;
            Vector3 around = toPlayer + radial * (radius + 2.5f * self.Radius);
            if (self.CanReachSlot(start, around))
            {
                travel = around;
                return true;
            }
        }

        travel = toPlayer + offset;
        return self.CanReachSlot(start, travel);
    }

    private void AvoidCrossing(Vector3 target, float radius)
    {
        foreach (EnemyMovement other in fighters)
        {
            if (!IsPartner(other))
                continue;

            SkeletonFormation partner = other.Formation;
            if (partner.slot < 0)
                continue;

            Vector3 mine = target + Offset(slot, radius);
            Vector3 theirs = target + Offset(partner.slot, radius);
            if ((self.Center - theirs).sqrMagnitude + 0.1f < (self.Center - mine).sqrMagnitude &&
                (other.Center - mine).sqrMagnitude + 0.1f < (other.Center - theirs).sqrMagnitude)
                (slot, partner.slot) = (partner.slot, slot);
        }
    }

    private bool IsPartner(EnemyMovement other)
    {
        return other != null && other != self && other.IsLiving && other.Target == self.Target;
    }

    private bool HasPartner(Vector3 target)
    {
        foreach (EnemyMovement other in fighters)
        {
            if (!IsPartner(other))
                continue;

            if ((other.Center - target).sqrMagnitude <= JoinDistance * JoinDistance)
                return true;
        }
        return false;
    }

    private static Vector3 Offset(int index, float radius)
    {
        float angle = index * (2f * Mathf.PI / SlotCount);
        return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
    }

    private int ChooseSlot(Vector3 start, Vector3 target, float radius)
    {
        int best = -1;
        float bestScore = float.NegativeInfinity;
        for (int i = 0; i < SlotCount; i++)
        {
            int separation = SlotCount / 2;
            foreach (EnemyMovement other in fighters)
            {
                if (!IsPartner(other))
                    continue;

                int taken = other.Formation.slot;
                if (taken < 0)
                    continue;

                int gap = Mathf.Abs(i - taken);
                separation = Mathf.Min(separation, Mathf.Min(gap, SlotCount - gap));
            }

            // Spread attackers first. Break ties in favour of the shorter approach.
            Vector3 offset = Offset(i, radius);
            float score = separation * 3f - (target + offset - start).magnitude;
            if (separation == 0 || score <= bestScore || !self.CanStandAt(target, offset))
                continue;

            best = i;
            bestScore = score;
        }
        return best;
    }

    public Vector3 ReserveStep(Vector3 desired, Vector3 toPlayer)
    {
        stepTime = Time.fixedTimeAsDouble;
        reservedStep = FindStep(desired, toPlayer);
        return reservedStep;
    }

    private Vector3 FindStep(Vector3 desired, Vector3 toPlayer)
    {
        if (Fits(desired, toPlayer))
            return desired;

        // If the player stepped into the group, slide out of the gap between them.
        if (toPlayer.sqrMagnitude < PlayerClearance * PlayerClearance)
        {
            Vector3 tangent = new Vector3(toPlayer.z, 0f, -toPlayer.x).normalized * desired.magnitude;
            if (Vector3.Dot(tangent, desired) < 0f)
                tangent = -tangent;

            if (Fits(tangent, toPlayer) && self.CanSidestep(tangent))
                return tangent;
        }

        // Both fighters prefer their own right when meeting head-on.
        for (int angle = 30; angle <= 90; angle += 30)
        {
            for (int side = 1; side >= -1; side -= 2)
            {
                Vector3 alternative = Quaternion.AngleAxis(angle * side, Vector3.up) * desired;
                if (Fits(alternative, toPlayer) && self.CanSidestep(alternative))
                    return alternative;
            }
        }
        return Vector3.zero;
    }

    private bool Fits(Vector3 step, Vector3 toPlayer)
    {
        if (Approaches(toPlayer, step, PlayerClearance))
            return false;

        foreach (EnemyMovement other in fighters)
        {
            if (other == self || other == null || !other.IsLiving)
                continue;

            Vector3 delta = other.Center - self.Center;
            delta.y = 0;
            SkeletonFormation plan = other.Formation;
            Vector3 otherStep = plan.stepTime == stepTime ? plan.reservedStep : Vector3.zero;
            if (Approaches(delta, step - otherStep, self.Radius + other.Radius + Spacing))
                return false;
        }
        return true;
    }

    // Test the whole relative motion, allowing already touching bodies to separate.
    private static bool Approaches(Vector3 delta, Vector3 step, float clearance)
    {
        float projection = Vector3.Dot(delta, step);
        if (projection <= 0f)
            return false;

        float t = Mathf.Min(1f, projection / step.sqrMagnitude);
        return (delta - step * t).sqrMagnitude < clearance * clearance;
    }

    public bool BlocksStrike(Vector3 toPlayer)
    {
        foreach (EnemyMovement other in fighters)
        {
            if (other == self || other == null || !other.IsLiving)
                continue;

            Vector3 delta = other.Center - self.Center;
            delta.y = 0;
            if (Approaches(delta, toPlayer, other.Radius))
                return true;
        }
        return false;
    }
}