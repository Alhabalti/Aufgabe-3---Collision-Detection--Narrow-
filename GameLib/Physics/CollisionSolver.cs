using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public static class CollisionSolver
{
    // حل التصادم باستخدام Contact من الـ Narrow Phase وحساب دفعة الارتداد (لجسم واحد أو جسمين متحركين)
    public static void Resolve(Contact contact)
    {
        var incident = contact.Incident;
        var reference = contact.Reference;
        var normal = contact.Normal;
        var incidentBody = incident.RigidBody;
        var referenceBody = reference.RigidBody;
        if (incidentBody == null && referenceBody == null)
           return;

        //var incidentBounds = incident.GetAABB();
        //var referenceBounds = reference.GetAABB();
        //var normal = CollisionDetection.GetAABBContactNormal(
        //    new Vector2(incidentBounds.MinX, incidentBounds.MinY),
        //    new Vector2(referenceBounds.MinX, referenceBounds.MinY),
        //    new Vector2(incidentBounds.MaxX, incidentBounds.MaxY),
        //    new Vector2(referenceBounds.MaxX, referenceBounds.MaxY));

        var separatingVelocity = CalculateSeparatingVelocity(incident, reference, normal);
        if (separatingVelocity >= 0f)
            return;

        var elasticity = incident.Elasticity * reference.Elasticity;
        var targetSeparatingVelocity = -separatingVelocity * elasticity;
        var totalInverseMass = (incidentBody == null ? 0f : 1f / incidentBody.Mass)
            + (referenceBody == null ? 0f : 1f / referenceBody.Mass);
        var impulse = normal * ((targetSeparatingVelocity - separatingVelocity) / totalInverseMass);

        incidentBody?.AddImpulse(impulse);
        referenceBody?.AddImpulse(-impulse);

        incident.TriggerCollisionWith(reference);
        reference.TriggerCollisionWith(incident);
    }

    public static float CalculateSeparatingVelocity(Collider incident, Collider reference, Vector2 normal)
    {
        var incidentVelocity = incident.RigidBody?.Velocity ?? Vector2.Zero;
        var referenceVelocity = reference.RigidBody?.Velocity ?? Vector2.Zero;
        var relativeVelocity = incidentVelocity - referenceVelocity;

        return Vector2.Dot(relativeVelocity, normal);
    }
}
