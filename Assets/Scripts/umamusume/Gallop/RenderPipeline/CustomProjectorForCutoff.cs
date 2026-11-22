namespace Gallop.RenderPipeline
{
    // Exact native component identity, not a renamed generic projector shim.
    public sealed class CustomProjectorForCutoff : CustomProjector
    {
        public override bool SupportsCutoff => true;
    }
}
