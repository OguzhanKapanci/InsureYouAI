namespace InsureYouAI.Entities
{
    public class PricingPlanItem
    {
        public int PricingPlanItemId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PricingPlanId { get; set; }
        public PricingPlan PricingPlan { get; set; } = null!;

    }
}
