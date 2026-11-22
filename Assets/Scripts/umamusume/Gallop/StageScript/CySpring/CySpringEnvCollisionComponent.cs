namespace Gallop
{
    // October TypeDefIndex25339. Existing global DereScript component remains untouched.
    public sealed class CySpringEnvCollisionComponent : CySpringCollisionComponent
    {
        public CharacterSpringWindPart TargetParts;
        public override bool IsWorldCollision() => true;
    }
}
