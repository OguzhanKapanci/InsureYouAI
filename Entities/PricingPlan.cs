namespace InsureYouAI.Entities;

public class PricingPlan
{
    public int PricingPlanId { get; set; }
    public string PricingPlanName { get; set; } = null!;
    public decimal  Price { get; set; }
    public bool IsFeature { get; set; }
    public List<PricingPlanItem> PricingPlanItems { get; set; } = new();

}

