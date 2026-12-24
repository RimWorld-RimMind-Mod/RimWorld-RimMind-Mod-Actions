using System;
using RimMind.Actions.Actions;
using RimMind.Actions.Policies;
using RimMind.Presentation;
using RimMind.Presentation.Api;
using Verse;

namespace RimMind.Actions
{
    public class RimMindActionsMod : RimMindSubmodBase
    {
        public RimMindActionsMod(ModContentPack content) : base(content)
        {
            Actions.CompositeToolCallBase.ConfigurePermissionChecker(ActionPermissionGuard.CheckPermission);
            LongEventHandler.ExecuteWhenFinished(RegisterCompositeTools);
        }

        private static void RegisterCompositeTools()
        {
            try
            {
                CompositeToolRegistrar.RegisterAll(RimMindAPI.Tools, typeof(StabilizeRestCompositeTool).Assembly);
                Log.Message("[RimMind-Actions] Registered composite tools via reflection");
            }
            catch (Exception ex)
            {
                Log.Warning($"[RimMind-Actions] Failed to register composite tools: {ex.Message}");
            }
        }
    }
}
