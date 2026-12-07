namespace UiUxMaxxing.Models;

public sealed record DynamicMotionSpecimen(
    string Slug,
    string Title,
    string Description,
    string Category,
    string TriggerType,
    string DemoKey,
    string Platform,
    string CssSnippet);

public static class DynamicMotionCatalog
{
    public static IReadOnlyList<DynamicMotionSpecimen> All { get; } =
    [
        new(
            Slug: "magnetic-action-pill",
            Title: "Magnetic Action Pill",
            Description: "Cursor-tracking button that pulls smoothly toward the pointer with spring snapback on leave and an instant press detent.",
            Category: "Pointer",
            TriggerType: "pointer",
            DemoKey: "magnetic-pill",
            Platform: "web",
            CssSnippet: @".dyn-magnetic-btn {
  position: relative;
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 10px 18px;
  border-radius: 999px;
  border: 1px solid color-mix(in srgb, var(--ink) 18%, transparent);
  background: var(--ink);
  color: var(--bg);
  font-weight: 600;
  will-change: transform;
}"),
        new(
            Slug: "morphing-segmented-tabs",
            Title: "Morphing Segmented Tabs",
            Description: "Three-tab segmented control where a shared indicator pill glides smoothly to the selected tab via spring physics.",
            Category: "Navigation",
            TriggerType: "click",
            DemoKey: "morphing-tabs",
            Platform: "web",
            CssSnippet: @".dyn-tabs {
  position: relative;
  display: inline-grid;
  grid-auto-flow: column;
  padding: 4px;
  border-radius: 8px;
  background: var(--bg);
  border: 1px solid color-mix(in srgb, var(--ink) 12%, transparent);
}
.dyn-tabs__pill {
  position: absolute;
  top: 4px;
  left: 4px;
  height: calc(100% - 8px);
  border-radius: 6px;
  background: var(--ink);
  will-change: transform, width;
}"),
        new(
            Slug: "perspective-tilt-card",
            Title: "3D Perspective Tilt Card",
            Description: "Interactive specimen card with pointer-driven rotateX/rotateY tilt and a subtle specular sheen tracking pointer angle.",
            Category: "Pointer",
            TriggerType: "pointer",
            DemoKey: "tilt-card-3d",
            Platform: "web",
            CssSnippet: @".dyn-tilt-card {
  position: relative;
  padding: 16px 18px;
  border-radius: 8px;
  border: 1px solid color-mix(in srgb, var(--ink) 14%, transparent);
  background: var(--bg);
  transform-style: preserve-3d;
  will-change: transform;
}"),
        new(
            Slug: "kinetic-word-reveal",
            Title: "Kinetic Word Reveal",
            Description: "Masked multi-word headline where each word rises into view with staggered spring timing and crisp ease-out settle.",
            Category: "Typography",
            TriggerType: "replay",
            DemoKey: "kinetic-word-reveal",
            Platform: "web",
            CssSnippet: @".dyn-word-mask {
  display: inline-block;
  overflow: hidden;
  vertical-align: bottom;
}
.dyn-word {
  display: inline-block;
  will-change: transform, opacity;
}"),
        new(
            Slug: "magnification-dock",
            Title: "Magnification Dock",
            Description: "Five-item dock where the hovered item scales up and immediate neighbors cascade proportionally with spring return.",
            Category: "Navigation",
            TriggerType: "hover",
            DemoKey: "magnification-dock",
            Platform: "app",
            CssSnippet: @".dyn-dock {
  display: inline-flex;
  align-items: flex-end;
  gap: 8px;
  padding: 8px 12px;
  border-radius: 12px;
  background: var(--bg);
  border: 1px solid color-mix(in srgb, var(--ink) 14%, transparent);
}
.dyn-dock__item {
  width: 34px;
  height: 34px;
  border-radius: 8px;
  transform-origin: bottom center;
  will-change: transform;
}"),
        new(
            Slug: "expanding-notification-stack",
            Title: "Expanding Notification Stack",
            Description: "Three layered cards that fan out on click with staggered spring offsets and collapse cleanly on second click.",
            Category: "Surfaces",
            TriggerType: "click",
            DemoKey: "expanding-stack",
            Platform: "app",
            CssSnippet: @".dyn-stack {
  position: relative;
  width: 230px;
  height: 152px;
  cursor: pointer;
}
.dyn-stack__card {
  position: absolute;
  inset: 0 auto auto 0;
  width: 100%;
  border-radius: 8px;
  will-change: transform, opacity;
}"),
        new(
            Slug: "rolling-metric-counter",
            Title: "Rolling Metric Counter",
            Description: "Tabular-numeral metric ticker that animates numeric increments with a crisp spring settle on click or replay.",
            Category: "Feedback",
            TriggerType: "click",
            DemoKey: "rolling-counter",
            Platform: "web",
            CssSnippet: @".dyn-counter__val {
  display: inline-block;
  font-variant-numeric: tabular-nums;
  font-weight: 700;
  will-change: transform, opacity;
}"),
        new(
            Slug: "morphing-command-pill",
            Title: "Morphing Command Pill",
            Description: "Compact status pill that expands into an interactive action bar with staggered child fade-in and spring settle.",
            Category: "Surfaces",
            TriggerType: "click",
            DemoKey: "morphing-command-pill",
            Platform: "web",
            CssSnippet: @".dyn-command-pill {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 6px 10px;
  border-radius: 999px;
  background: var(--bg);
  border: 1px solid color-mix(in srgb, var(--ink) 14%, transparent);
}")
    ];
}
