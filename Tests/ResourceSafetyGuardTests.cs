using RimMind.Actions.Policies;
using Xunit;

namespace RimMind.Actions.Tests
{
    public class ResourceSafetyGuardTests
    {
        [Fact]
        public void ResourceSafetyPolicy_Constants_Match_RFC_Specifications()
        {
            Assert.Equal(80, ResourceSafetyPolicy.MinWoodReserve);
            Assert.Equal(50, ResourceSafetyPolicy.MinSteelReserve);
            Assert.Equal(2, ResourceSafetyPolicy.MaxConcurrentBlueprints);
        }

        [Theory]
        [InlineData(79, "WoodLog", false)]
        [InlineData(80, "WoodLog", false)] // spending 1 wood would leave 79 < MinWoodReserve (80)
        [InlineData(81, "WoodLog", true)]  // spending 1 wood leaves exactly 80 == MinWoodReserve
        [InlineData(150, "WoodLog", true)]
        [InlineData(49, "Steel", false)]
        [InlineData(50, "Steel", false)]   // spending 1 steel would leave 49 < MinSteelReserve (50)
        [InlineData(51, "Steel", true)]    // spending 1 steel leaves exactly 50 == MinSteelReserve
        [InlineData(100, "Steel", true)]
        [InlineData(0, "Plasteel", true)]
        public void EvaluateReserves_Enforces_Hard_Baselines(int availableAmount, string stuff, bool shouldPass)
        {
            int wood = stuff == "WoodLog" ? availableAmount : 500;
            int steel = stuff == "Steel" ? availableAmount : 500;

            var result = ResourceSafetyPolicy.EvaluateReserves(wood, steel, stuff);

            if (shouldPass)
            {
                Assert.True(result.IsOk, $"Expected OK for {stuff} with amount {availableAmount}");
            }
            else
            {
                Assert.False(result.IsOk, $"Expected Error for {stuff} with amount {availableAmount}");
                Assert.Contains("[Safety Guard]", result.Error.Message);
            }
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(2, false)]
        [InlineData(3, false)]
        public void EvaluateBlueprintCapacity_Enforces_Max_Two_Concurrent_Blueprints(int activeBlueprints, bool shouldPass)
        {
            var result = ResourceSafetyPolicy.EvaluateBlueprintCapacity(activeBlueprints);

            if (shouldPass)
            {
                Assert.True(result.IsOk);
            }
            else
            {
                Assert.False(result.IsOk);
                Assert.Contains("[Safety Guard]", result.Error.Message);
                Assert.Contains("concurrency limit (2)", result.Error.Message);
            }
        }

        [Theory]
        [InlineData(79, 500, 50, 0, false)]   // Below MinWoodReserve + requiredWood (130)
        [InlineData(85, 500, 80, 0, false)]   // Regression: 85 available - 80 required = 5 < 80 reserve floor (must block)
        [InlineData(129, 500, 50, 0, false)]  // Spending 50 wood would leave 79 < 80 reserve floor
        [InlineData(130, 500, 50, 0, true)]   // Spending 50 wood leaves exactly 80 == MinWoodReserve
        [InlineData(160, 500, 80, 0, true)]   // Spending 80 wood leaves exactly 80 == MinWoodReserve
        [InlineData(199, 500, 120, 0, false)] // Multi-blueprint room project (120) breaches reserve floor with 199 wood
        [InlineData(200, 500, 120, 0, true)]  // Enough wood for multi-blueprint room project while preserving 80 floor
        [InlineData(500, 49, 0, 20, false)]   // Fixed-cost Steel building below MinSteelReserve
        [InlineData(500, 69, 0, 20, false)]   // Spending 20 steel would leave 49 < 50 reserve floor
        [InlineData(500, 70, 0, 20, true)]    // Spending 20 steel leaves exactly 50 == MinSteelReserve
        [InlineData(500, 90, 0, 90, false)]   // Regression: spending 90 of 90 steel leaves 0 < 50 reserve floor (must block)
        [InlineData(500, 139, 0, 90, false)]  // Spending 90 steel would leave 49 < 50 reserve floor
        [InlineData(500, 140, 0, 90, true)]   // Spending 90 steel leaves exactly 50 == MinSteelReserve
        [InlineData(10, 10, 0, 0, true)]      // Zero wood/steel requirements (e.g. stone-only structure)
        public void EvaluateMaterialRequirements_Enforces_FixedCost_And_Project_Thresholds(
            int availableWood,
            int availableSteel,
            int requiredWood,
            int requiredSteel,
            bool shouldPass)
        {
            var result = ResourceSafetyPolicy.EvaluateMaterialRequirements(
                availableWood, availableSteel, requiredWood, requiredSteel);

            if (shouldPass)
            {
                Assert.True(result.IsOk);
            }
            else
            {
                Assert.False(result.IsOk);
                Assert.Contains("[Safety Guard]", result.Error.Message);
            }
        }
    }
}
