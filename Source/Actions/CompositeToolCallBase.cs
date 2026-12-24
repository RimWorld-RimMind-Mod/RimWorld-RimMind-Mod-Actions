using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using RimMind.Application.Common.Models.Tools;
using RimMind.Domain.Agent.Policies;
using RimMind.Domain.Common;
using RimMind.Domain.ValueObjects;

namespace RimMind.Actions.Actions
{
    /// <summary>
    /// Internal guard delegate for validating a colonist target and autonomy domain.
    /// </summary>
    internal delegate Result<Unit, RimMindError> ColonistTargetGuard(
        int pawnId,
        AutonomyDomain domain,
        ToolCallArgs args,
        string argumentKey);

    /// <summary>
    /// Internal permission-check delegate for enforcing colonist autonomy policies.
    /// </summary>
    internal delegate Result<Unit, RimMindError> ActionPermissionChecker(
        Verse.Pawn? pawn,
        string toolId,
        AutonomyDomain domain,
        ToolCallArgs? args);

    /// <summary>
    /// Actions-module base class for composite ToolCalls.
    /// Inherits Core's <see cref="RimMind.Presentation.Api.CompositeToolCallBase"/>
    /// (<c>ExecuteTemplateAsync</c>, <c>ExecuteColonistToolAsync</c>, <c>ExecuteAtomicAsync</c>,
    /// single-pass <c>TryParseArgumentsObject</c>, <c>Classify</c>, <c>Manifest</c>, and <c>ToolScopes</c>),
    /// layering Actions-specific ownership and localized permission guards on top.
    /// </summary>
    public abstract class CompositeToolCallBase : RimMind.Presentation.Api.CompositeToolCallBase
    {
        public const string ActionsOwnerModId = "RimMindActions";

        private static ActionPermissionChecker? _defaultPermissionChecker;

        public override string OwnerModId => ActionsOwnerModId;

        /// <summary>
        /// Configures the module-wide autonomy permission checker (wired to localized
        /// <c>ActionPermissionGuard.CheckPermission</c> during mod initialization).
        /// </summary>
        internal static void ConfigurePermissionChecker(ActionPermissionChecker? checker)
            => _defaultPermissionChecker = checker;

        /// <summary>
        /// Optional per-instance colonist target guard seam overriding the default Verse-backed lookup.
        /// </summary>
        internal ColonistTargetGuard? ColonistGuard { get; set; }

        /// <summary>
        /// Optional per-instance permission checker seam overriding the module default.
        /// </summary>
        internal ActionPermissionChecker? PermissionChecker { get; set; }

        protected override Result<Unit, RimMindError> GuardColonistTarget(
            int pawnId,
            AutonomyDomain domain,
            ToolCallArgs args,
            string argumentKey = "pawn_id")
        {
            if (ColonistGuard != null)
            {
                var threadGuard = EnsureMainThread(args);
                if (threadGuard.IsErr)
                    return threadGuard;
                return ColonistGuard(pawnId, domain, args, argumentKey);
            }

            return base.GuardColonistTarget(pawnId, domain, args, argumentKey);
        }

        protected override Result<Unit, RimMindError> CheckPermission(
            Verse.Pawn? pawn,
            AutonomyDomain domain,
            ToolCallArgs? args)
        {
            var checker = PermissionChecker ?? _defaultPermissionChecker;
            if (checker != null)
                return checker(pawn, Id, domain, args);

            return base.CheckPermission(pawn, domain, args);
        }

        /// <summary>
        /// Runs an Actions direct-Verse composite tool through Core's guarded execution template:
        /// cancellation check, Unity main-thread guard, single-pass JSON argument parsing, and
        /// structured exception handling.
        /// </summary>
        protected Task<Result<ToolResult, RimMindError>> ExecuteDirectToolAsync(
            ToolCallArgs? args,
            Func<JObject?, ToolCallArgs, CancellationToken, Task<Result<ToolResult, RimMindError>>> body,
            CancellationToken ct)
            => ExecuteTemplateAsync(args, body, ct, requireMainThread: true);
    }
}
