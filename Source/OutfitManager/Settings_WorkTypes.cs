using System;
using System.Collections.Generic;
using System.Linq;
using LordKuper.Common;
using LordKuper.Common.UI.Widgets;
using UnityEngine;
using Verse;

namespace LordKuper.OutfitManager;

public partial class Settings
{
    /// <summary>
    ///     The currently selected work type rule. Null when no rule is selected.
    /// </summary>
    private static WorkTypeThingRule? _selectedWorkTypeRule;

    /// <summary>
    ///     The list of work type thing rules.
    ///     Declared nullable because <c>Scribe_Collections.Look</c> writes null back
    ///     on an empty load; the <see cref="InitializeWorkTypesSettings" /> path restores it via
    ///     the null-coalescing assignment before any caller accesses it.
    /// </summary>
    private static List<WorkTypeThingRule>? _workTypeRules = [];

    /// <summary>
    ///     The height of the work types content area.
    /// </summary>
    private static float _workTypesContentHeight;

    /// <summary>
    ///     The scroll position for the work types thing box.
    /// </summary>
    private static Vector2 _workTypesThingBoxScrollPosition;

    /// <summary>
    ///     The scroll position for the work types map thing icon box.
    ///     OutfitManager does not use map things, so this is always at the origin.
    /// </summary>
    private static Vector2 _workTypesMapThingIconBoxScrollPosition;

    /// <summary>
    ///     The list of available items for the selected work type.
    /// </summary>
    private static readonly List<ThingDef> WorkTypesAvailableItems = [];

    /// <summary>
    ///     Gets or sets the currently selected work type rule.
    ///     Updates the available items when the selection changes. Null when nothing is selected.
    /// </summary>
    private static WorkTypeThingRule? SelectedWorkTypeRule
    {
        get => _selectedWorkTypeRule;
        set
        {
            _selectedWorkTypeRule = value;
            UpdateWorkTypesAvailableItems();
        }
    }

    /// <summary>
    ///     Gets the read-only list of work type thing rules.
    ///     Ensures initialization before returning the rules.
    /// </summary>
    public static IReadOnlyList<WorkTypeThingRule> WorkTypeRules
    {
        get
        {
            Initialize();
            // _workTypeRules is guaranteed non-null after Initialize() runs
            // InitializeWorkTypesSettings() because that method uses ??= to restore it
            // when Scribe wrote null back on an empty save load.
            return _workTypeRules ??= [];
        }
    }

    /// <summary>
    ///     Draws the work types tab UI.
    /// </summary>
    /// <param name="rect">The rectangle area to draw the tab in.</param>
    private static void DoWorkTypesTab(Rect rect)
    {
        WorkTypeThingRuleWidget.DoWidgetTab(rect, ref _workTypesContentHeight, ref _scrollPosition, 2, WorkTypeRules,
            SelectedWorkTypeRule, rule => { SelectedWorkTypeRule = rule; }, UpdateWorkTypesAvailableItems,
            ref _workTypesThingBoxScrollPosition, WorkTypesAvailableItems,
            ref _workTypesMapThingIconBoxScrollPosition);
    }

    /// <summary>
    ///     Exposes the work type rules data for saving/loading.
    /// </summary>
    private static void ExposeWorkTypesData()
    {
        Scribe_Collections.Look(ref _workTypeRules, nameof(WorkTypeRules), LookMode.Deep);
    }

    /// <summary>
    ///     Initializes the work types settings, ensuring default rules are present.
    /// </summary>
    private static void InitializeWorkTypesSettings()
    {
        _workTypeRules ??= [];
        var existingRules = new HashSet<string>();
        foreach (var rule in _workTypeRules.ToList())
        {
            // WorkTypeDefName may be null on a corrupt save entry; skip rather than crash
            if (rule.WorkTypeDefName == null || !existingRules.Add(rule.WorkTypeDefName))
            {
                _workTypeRules.Remove(rule);
                continue;
            }

            foreach (var statWeight in rule.StatWeights)
            {
                statWeight.Protected = false;
            }
        }

        foreach (var workType in WorkTypeDefsUtility.WorkTypeDefsInPriorityOrder)
        {
            if (existingRules.Contains(workType.defName)) continue;
            _workTypeRules.Add(new WorkTypeThingRule(workType.defName));
        }

        foreach (var defaultRule in WorkTypeThingRule.DefaultRules)
        {
            var rule = _workTypeRules.FirstOrDefault(r =>
                string.Equals(r.WorkTypeDefName, defaultRule.WorkTypeDefName, StringComparison.OrdinalIgnoreCase));
            if (rule == null)
                _workTypeRules.Add(defaultRule);
            else
                foreach (var defaultStatWeight in defaultRule.StatWeights)
                {
                    var statWeight = rule.StatWeights.FirstOrDefault(sw =>
                        string.Equals(sw.StatDefName, defaultStatWeight.StatDefName,
                            StringComparison.OrdinalIgnoreCase));
                    if (statWeight == null)
                    {
                        // Only apply the default weight when the backing StatDef resolved successfully
                        if (defaultStatWeight.StatDef != null)
                            rule.SetStatWeight(defaultStatWeight.StatDef, defaultStatWeight.Weight);
                    }
                    else
                    {
                        statWeight.Protected = defaultStatWeight.Protected;
                    }
                }
        }
#if DEBUG
        Logger.LogMessage("Initializing work type rules...");
        foreach (var rule in _workTypeRules)
        {
            Logger.LogMessage(
                $"{rule.Label} - {string.Join(", ", rule.StatWeights.Select(sw => $"{(sw.Protected ? "*" : string.Empty)}{sw.StatDefName}={sw.Weight:F2}"))}");
        }
#endif
    }

    /// <summary>
    ///     Updates the list of available items for the currently selected work type rule.
    /// </summary>
    private static void UpdateWorkTypesAvailableItems()
    {
        WorkTypesAvailableItems.Clear();
        if (SelectedWorkTypeRule == null) return;
        WorkTypesAvailableItems.AddRange(SelectedWorkTypeRule.GetGloballyAvailableItems());
    }
}