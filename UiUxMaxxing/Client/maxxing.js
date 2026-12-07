import { animate, hover, inView, stagger } from "motion";
import { toPng } from "html-to-image";

const loadedFonts = new Set();
let activeCleanups = [];
let hoverCleanups = [];
let crossfadeTimer = null;

function prefersReducedMotion() {
  return window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
}

function canHover() {
  return window.matchMedia && window.matchMedia("(hover: hover) and (pointer: fine)").matches;
}

export function loadGoogleFont(family, stylesheetUrl) {
  if (!stylesheetUrl || loadedFonts.has(stylesheetUrl)) return;
  loadedFonts.add(stylesheetUrl);

  const link = document.createElement("link");
  link.rel = "stylesheet";
  link.href = stylesheetUrl;
  link.dataset.dynamicFont = family || "";
  document.head.appendChild(link);
}

export async function copyToClipboard(text) {
  if (navigator.clipboard && navigator.clipboard.writeText) {
    await navigator.clipboard.writeText(text);
    return true;
  }
  const ta = document.createElement("textarea");
  ta.value = text;
  ta.style.position = "fixed";
  ta.style.opacity = "0";
  document.body.appendChild(ta);
  ta.select();
  const ok = document.execCommand("copy");
  ta.remove();
  return ok;
}

export function downloadTextFile(filename, content, mimeType = "text/html;charset=utf-8") {
  const blob = new Blob([content], { type: mimeType });
  const url = URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = filename;
  document.body.appendChild(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

export async function exportElementToPng(elementId, filename) {
  const node = document.getElementById(elementId);
  if (!node) return false;
  let dataUrl;
  try {
    dataUrl = await toPng(node, { pixelRatio: 2, cacheBust: true });
  } catch {
    dataUrl = await toPng(node, { pixelRatio: 2, cacheBust: true, skipFonts: true });
  }
  const a = document.createElement("a");
  a.href = dataUrl;
  a.download = filename;
  document.body.appendChild(a);
  a.click();
  a.remove();
  return true;
}

export function getResolvedColorScheme() {
  const meta = document.querySelector('meta[name="color-scheme"]');
  const stored = (() => {
    try {
      return localStorage.getItem("color-scheme");
    } catch {
      return null;
    }
  })();
  if (stored === "dark" || stored === "light") return stored;
  if (meta && (meta.content === "dark" || meta.content === "light")) return meta.content;
  return window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
}

export function toggleColorScheme() {
  const current = getResolvedColorScheme();
  const target = current === "dark" ? "light" : "dark";
  const systemIsDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
  const systemScheme = systemIsDark ? "dark" : "light";

  const meta = document.querySelector('meta[name="color-scheme"]');
  if (target === systemScheme) {
    try {
      localStorage.removeItem("color-scheme");
    } catch {}
    if (meta) meta.content = "light dark";
  } else {
    try {
      localStorage.setItem("color-scheme", target);
    } catch {}
    if (meta) meta.content = target;
  }
  return target;
}

export function scrollToSection(id) {
  const el = document.getElementById(id);
  if (!el) return;
  el.scrollIntoView({ behavior: prefersReducedMotion() ? "auto" : "smooth", block: "start" });
}

export function playMotionDemo(element, demoKey, speed = 1) {
  if (!element || prefersReducedMotion()) return;
  const durScale = speed > 0 ? 1 / speed : 1;

  switch (demoKey) {
    case "spring-card":
    case "spring-card-lift":
      animate(
        element,
        { transform: ["translateY(0px) scale(1)", "translateY(-8px) scale(1.06)", "translateY(0px) scale(1)"] },
        { type: "spring", bounce: 0.25, duration: 0.45 * durScale }
      );
      break;
    case "shutter-reveal":
    case "shutter-clip":
      animate(
        element,
        { clipPath: ["inset(0 0 100% 0)", "inset(0 0 0% 0)"], opacity: [0.35, 1] },
        { duration: 0.52 * durScale, ease: [0.76, 0, 0.24, 1] }
      );
      break;
    case "tab-slide":
    case "pill-tab-glide":
      animate(
        element,
        { transform: ["translateX(0px)", "translateX(56px)", "translateX(0px)"] },
        { type: "spring", bounce: 0.18, duration: 0.6 * durScale }
      );
      break;
    case "magnetic-nudge":
      animate(
        element,
        { transform: ["translateX(0px)", "translateX(14px)", "translateX(0px)"] },
        { type: "spring", bounce: 0.22, duration: 0.42 * durScale }
      );
      break;
    case "skeleton-shimmer":
      animate(
        element,
        { transform: ["translateX(-36px)", "translateX(36px)", "translateX(0px)"], opacity: [0.45, 1, 0.75, 1] },
        { duration: 0.85 * durScale, ease: [0.4, 0, 0.2, 1] }
      );
      break;
    case "modal-rise":
      animate(
        element,
        { transform: ["translateY(14px) scale(0.95)", "translateY(0px) scale(1)"], opacity: [0.25, 1] },
        { duration: 0.38 * durScale, ease: [0.22, 1, 0.36, 1] }
      );
      break;
    case "sheet-snap":
      animate(
        element,
        { transform: ["translateY(26px)", "translateY(0px)"], opacity: [0.5, 1] },
        { duration: 0.44 * durScale, ease: [0.32, 0.72, 0, 1] }
      );
      break;
    case "refresh-orb":
      animate(
        element,
        { transform: ["scale(0.84) rotate(0deg)", "scale(1.14) rotate(180deg)", "scale(1) rotate(360deg)"] },
        { duration: 0.72 * durScale, ease: [0.22, 1, 0.36, 1] }
      );
      break;
    case "toggle-detent":
      animate(
        element,
        { transform: ["translateX(0px)", "translateX(34px)", "translateX(0px)"] },
        { type: "spring", bounce: 0.28, duration: 0.5 * durScale }
      );
      break;
    case "stagger-cascade":
      animate(
        element,
        { transform: ["translateY(12px)", "translateY(-4px)", "translateY(0px)"], opacity: [0.3, 1] },
        { duration: 0.46 * durScale, ease: [0.22, 1, 0.36, 1] }
      );
      break;
    case "press-detent":
      animate(
        element,
        { transform: ["scale(1)", "scale(0.92)", "scale(1)"] },
        { type: "spring", bounce: 0.2, duration: 0.32 * durScale }
      );
      break;
    default: // toast-settle, toast-stack
      animate(
        element,
        { transform: ["translateY(16px) scale(0.96)", "translateY(0px) scale(1)"], opacity: [0.25, 1] },
        { duration: 0.36 * durScale, ease: [0.22, 1, 0.36, 1] }
      );
      break;
  }
}

export function initHoverIcons(scopeElement) {
  if (prefersReducedMotion() || !canHover()) return;
  const root = scopeElement || document;
  const icons = root.querySelectorAll("svg[data-hover-icon]");

  icons.forEach((svg) => {
    if (svg.dataset.hoverBound === "1") return;
    const trigger = svg.closest("button, a") || svg;
    svg.dataset.hoverBound = "1";
    const name = svg.dataset.hoverIcon;

    const stop = hover(trigger, () => {
      if (name === "arrow-right") {
        const head = svg.querySelector('[data-part="head"]');
        const shaft = svg.querySelector('[data-part="shaft"]');
        if (head) animate(head, { transform: "translateX(3px)" }, { type: "spring", bounce: 0.25, duration: 0.3 });
        if (shaft) animate(shaft, { transform: "translateX(2px)" }, { type: "spring", bounce: 0.25, duration: 0.3 });
        return () => {
          if (head) animate(head, { transform: "translateX(0px)" }, { type: "spring", bounce: 0.15, duration: 0.25 });
          if (shaft) animate(shaft, { transform: "translateX(0px)" }, { type: "spring", bounce: 0.15, duration: 0.25 });
        };
      }

      if (name === "sun") {
        const rays = svg.querySelector('[data-part="rays"]');
        const core = svg.querySelector('[data-part="core"]');
        if (rays) animate(rays, { transform: "rotate(45deg)" }, { type: "spring", bounce: 0.2, duration: 0.38 });
        if (core) animate(core, { transform: "scale(1.1)" }, { type: "spring", bounce: 0.2, duration: 0.3 });
        return () => {
          if (rays) animate(rays, { transform: "rotate(0deg)" }, { type: "spring", bounce: 0.15, duration: 0.3 });
          if (core) animate(core, { transform: "scale(1)" }, { type: "spring", bounce: 0.15, duration: 0.25 });
        };
      }

      if (name === "moon") {
        const crescent = svg.querySelector('[data-part="crescent"]');
        if (crescent) animate(crescent, { transform: "rotate(-14deg)" }, { type: "spring", bounce: 0.25, duration: 0.35 });
        return () => {
          if (crescent) animate(crescent, { transform: "rotate(0deg)" }, { type: "spring", bounce: 0.15, duration: 0.28 });
        };
      }

      if (name === "heart") {
        const heart = svg.querySelector('[data-part="heart"]');
        if (heart) animate(heart, { transform: ["scale(1)", "scale(1.2)", "scale(1)"] }, { duration: 0.42, ease: [0.22, 1, 0.36, 1] });
        return undefined;
      }

      if (name === "download") {
        const arrow = svg.querySelector('[data-part="arrow"]');
        if (arrow) animate(arrow, { transform: "translateY(2.5px)" }, { type: "spring", bounce: 0.25, duration: 0.3 });
        return () => {
          if (arrow) animate(arrow, { transform: "translateY(0px)" }, { type: "spring", bounce: 0.15, duration: 0.25 });
        };
      }

      if (name === "copy") {
        const front = svg.querySelector('[data-part="front"]');
        if (front) animate(front, { transform: "translate(1.5px, -1.5px)" }, { type: "spring", bounce: 0.2, duration: 0.3 });
        return () => {
          if (front) animate(front, { transform: "translate(0px, 0px)" }, { type: "spring", bounce: 0.15, duration: 0.25 });
        };
      }

      if (name === "rotate-ccw") {
        const arc = svg.querySelector('[data-part="arc"]');
        if (arc) animate(arc, { transform: "rotate(-48deg)" }, { type: "spring", bounce: 0.22, duration: 0.36 });
        return () => {
          if (arc) animate(arc, { transform: "rotate(0deg)" }, { type: "spring", bounce: 0.15, duration: 0.28 });
        };
      }

      if (name === "external-link") {
        const arrow = svg.querySelector('[data-part="arrow"]');
        if (arrow) animate(arrow, { transform: "translate(2px, -2px)" }, { type: "spring", bounce: 0.25, duration: 0.3 });
        return () => {
          if (arrow) animate(arrow, { transform: "translate(0px, 0px)" }, { type: "spring", bounce: 0.15, duration: 0.25 });
        };
      }

      if (name === "play" || name === "pause") {
        const part = svg.querySelector('[data-part]');
        if (part) animate(part, { transform: "scale(1.12)" }, { type: "spring", bounce: 0.2, duration: 0.25 });
        return () => {
          if (part) animate(part, { transform: "scale(1)" }, { type: "spring", bounce: 0.15, duration: 0.2 });
        };
      }

      if (name === "log-out") {
        const arrow = svg.querySelector('[data-part="arrow"]');
        if (arrow) animate(arrow, { transform: "translateX(2.5px)" }, { type: "spring", bounce: 0.25, duration: 0.28 });
        return () => {
          if (arrow) animate(arrow, { transform: "translateX(0px)" }, { type: "spring", bounce: 0.15, duration: 0.22 });
        };
      }

      if (name === "chevron-down") {
        const chev = svg.querySelector('[data-part="chevron"]');
        if (chev) animate(chev, { transform: "translateY(1.5px)" }, { type: "spring", bounce: 0.2, duration: 0.24 });
        return () => {
          if (chev) animate(chev, { transform: "translateY(0px)" }, { type: "spring", bounce: 0.15, duration: 0.2 });
        };
      }

      if (name === "shield" || name === "user" || name === "sparkles") {
        const part = svg.querySelector('[data-part]');
        if (part) animate(part, { transform: "scale(1.08)" }, { type: "spring", bounce: 0.2, duration: 0.26 });
        return () => {
          if (part) animate(part, { transform: "scale(1)" }, { type: "spring", bounce: 0.15, duration: 0.22 });
        };
      }

      if (name === "code") {
        const right = svg.querySelector('[data-part="right"]');
        const left = svg.querySelector('[data-part="left"]');
        if (right) animate(right, { transform: "translateX(1.5px)" }, { type: "spring", bounce: 0.2, duration: 0.26 });
        if (left) animate(left, { transform: "translateX(-1.5px)" }, { type: "spring", bounce: 0.2, duration: 0.26 });
        return () => {
          if (right) animate(right, { transform: "translateX(0px)" }, { type: "spring", bounce: 0.15, duration: 0.22 });
          if (left) animate(left, { transform: "translateX(0px)" }, { type: "spring", bounce: 0.15, duration: 0.22 });
        };
      }

      return undefined;
    });

    hoverCleanups.push(() => {
      try {
        stop();
        delete svg.dataset.hoverBound;
      } catch {}
    });
  });
}

export function initLandingMotion(rootElement, dotNetRef) {
  disposeLandingMotion();
  if (!rootElement) return;

  initHoverIcons(rootElement);

  const syncStorage = (e) => {
    if (e.key === "color-scheme") {
      const meta = document.querySelector('meta[name="color-scheme"]');
      if (meta) meta.content = e.newValue ?? "light dark";
    }
  };
  window.addEventListener("storage", syncStorage);
  activeCleanups.push(() => window.removeEventListener("storage", syncStorage));

  // Scroll-spy for the sticky "How the workbench flows" left rail (works even under reduced motion)
  const stageIds = ["flow-filter", "flow-type", "flow-export"];
  const stageEls = stageIds.map((id) => rootElement.querySelector(`#${id}`)).filter(Boolean);
  const navBtns = [...rootElement.querySelectorAll(".workflow-nav__btn[data-stage-target]")];
  if (stageEls.length && navBtns.length) {
    let lastActiveId = null;
    let rafId = 0;

    const updateFlowSpy = () => {
      rafId = 0;
      const anchorY = window.innerHeight * 0.38;
      let nextId = stageEls[0].id;

      for (const el of stageEls) {
        const rect = el.getBoundingClientRect();
        if (rect.top <= anchorY) {
          nextId = el.id;
        }
      }

      const lastStage = stageEls[stageEls.length - 1];
      if (lastStage) {
        const lastRect = lastStage.getBoundingClientRect();
        if (lastRect.bottom <= window.innerHeight * 0.92 && lastRect.top < window.innerHeight * 0.52) {
          nextId = lastStage.id;
        }
      }

      if (nextId !== lastActiveId) {
        lastActiveId = nextId;
        for (const btn of navBtns) {
          btn.classList.toggle("is-active", btn.dataset.stageTarget === nextId);
        }
        if (dotNetRef) {
          dotNetRef.invokeMethodAsync("SetActiveFlowStageFromJs", nextId).catch(() => {});
        }
      }
    };

    const onScrollOrResize = () => {
      if (rafId) return;
      rafId = window.requestAnimationFrame(updateFlowSpy);
    };

    window.addEventListener("scroll", onScrollOrResize, { passive: true });
    window.addEventListener("resize", onScrollOrResize, { passive: true });
    updateFlowSpy();

    activeCleanups.push(() => {
      if (rafId) window.cancelAnimationFrame(rafId);
      window.removeEventListener("scroll", onScrollOrResize);
      window.removeEventListener("resize", onScrollOrResize);
    });
  }

  if (prefersReducedMotion()) return;

  // 1. Hero shaped stage calm entry
  const stage = rootElement.querySelector("[data-hero-stage]");
  if (stage) {
    const anim = animate(
      stage,
      { opacity: [0.85, 1], transform: ["translateY(20px)", "translateY(0px)"] },
      { duration: 0.72, ease: [0.16, 1, 0.3, 1] }
    );
    activeCleanups.push(() => anim.stop());
  }

  // 2. Staggered section & fragment reveals via Motion inView + CSS .is-in fallback
  const revealEls = [...rootElement.querySelectorAll("[data-reveal]:not(.is-in):not([data-reveal-bound]), [data-reveal-single]:not(.is-in):not([data-reveal-bound])")];
  if ("IntersectionObserver" in window && revealEls.length) {
    const io = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (!entry.isIntersecting) continue;
          entry.target.classList.add("is-in");
          io.unobserve(entry.target);
        }
      },
      { rootMargin: "0px 0px -8% 0px", threshold: 0.05 }
    );
    revealEls.forEach((el) => {
      el.dataset.revealBound = "1";
      io.observe(el);
    });
    activeCleanups.push(() => io.disconnect());
  } else {
    revealEls.forEach((el) => el.classList.add("is-in"));
  }

  const groups = rootElement.querySelectorAll("[data-reveal-group]");
  groups.forEach((group) => {
    const items = [...group.querySelectorAll("[data-reveal]")];
    if (!items.length) return;

    const stopInView = inView(
      group,
      () => {
        animate(
          items,
          { opacity: [0.001, 1], transform: ["translateY(22px)", "translateY(0px)"] },
          {
            duration: 0.64,
            delay: stagger(0.065),
            ease: [0.22, 1, 0.36, 1]
          }
        );
      },
      { amount: 0.08 }
    );
    activeCleanups.push(stopInView);
  });

  // 4. Hero slow-crossfade timer (pauses when tab hidden)
  crossfadeTimer = window.setInterval(() => {
    if (document.hidden || !dotNetRef) return;
    dotNetRef.invokeMethodAsync("AdvanceCrossfadeFromJs").catch(() => {});
  }, 5600);
}

export function disposeLandingMotion() {
  if (crossfadeTimer !== null) {
    clearInterval(crossfadeTimer);
    crossfadeTimer = null;
  }
  for (const fn of activeCleanups) {
    try {
      fn();
    } catch {}
  }
  activeCleanups = [];
  for (const fn of hoverCleanups) {
    try {
      fn();
    } catch {}
  }
  hoverCleanups = [];
}

const dialogRegistrations = new WeakMap();

export function openModalDialog(dialogEl, dotNetRef) {
  if (!dialogEl) return;

  if (!dialogRegistrations.has(dialogEl)) {
    const outside = (e) => {
      const r = dialogEl.getBoundingClientRect();
      return e.clientX < r.left || e.clientX > r.right || e.clientY < r.top || e.clientY > r.bottom;
    };

    const handleClose = () => {
      dialogEl.returnValue = "";
      if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnDialogClosedFromJs").catch(() => {});
      }
    };

    dialogEl.addEventListener("close", handleClose);

    // Fallback for browsers without declarative closedby="any" support
    if (!("closedBy" in HTMLDialogElement.prototype)) {
      let pressedOutside = false;
      dialogEl.addEventListener("pointerdown", (e) => {
        pressedOutside = outside(e);
      });
      dialogEl.addEventListener("pointerup", (e) => {
        if (pressedOutside && outside(e) && dialogEl.open) {
          dialogEl.close();
        }
        pressedOutside = false;
      });
    }

    dialogRegistrations.set(dialogEl, true);
  }

  if (!dialogEl.open) {
    dialogEl.showModal();
  }
}

export function closeModalDialog(dialogEl) {
  if (dialogEl && dialogEl.open) {
    dialogEl.close();
  }
}

const formValidationBound = new WeakSet();
const validationDirtyState = new WeakMap();

export function initFormValidation(rootEl) {
  if (!rootEl || formValidationBound.has(rootEl)) return;
  formValidationBound.add(rootEl);

  const supportsUserInvalid = typeof CSS !== "undefined" && CSS.supports && CSS.supports("selector(:user-invalid)");

  const linkError = (el, shown) => {
    const errorId = el.dataset.error;
    if (!errorId) return;
    const ids = (el.getAttribute("aria-describedby") || "")
      .split(/\s+/)
      .filter((id) => id && id !== errorId);
    if (shown) ids.push(errorId);
    if (ids.length) el.setAttribute("aria-describedby", ids.join(" "));
    else el.removeAttribute("aria-describedby");
  };

  const syncField = (el) => {
    if (!el || !el.matches || !el.matches("input, select, textarea")) return;
    const isInvalid = supportsUserInvalid
      ? el.matches(":user-invalid")
      : (() => {
          const st = validationDirtyState.get(el);
          return !!(st && st.hasInteracted && st.hasBlurred && el.validity && !el.validity.valid);
        })();

    if (!supportsUserInvalid) {
      const st = validationDirtyState.get(el);
      const showFallbackValid = !!(st && st.hasInteracted && st.hasBlurred && el.validity && el.validity.valid);
      el.classList.toggle("user-invalid-fallback", isInvalid);
      el.classList.toggle("user-valid-fallback", showFallbackValid);
    }

    el.setAttribute("aria-invalid", isInvalid ? "true" : "false");
    linkError(el, isInvalid);
  };

  rootEl.querySelectorAll("input, select, textarea").forEach((el) => {
    el.setAttribute("aria-invalid", "false");
  });

  rootEl.addEventListener(
    "blur",
    (e) => {
      const target = e.target;
      if (target && target.matches && target.matches("input, select, textarea")) {
        const st = validationDirtyState.get(target) || { hasInteracted: false, hasBlurred: false };
        st.hasBlurred = true;
        validationDirtyState.set(target, st);
        syncField(target);
      }
    },
    true
  );

  rootEl.addEventListener("input", (e) => {
    const target = e.target;
    if (target && target.matches && target.matches("input, select, textarea")) {
      const st = validationDirtyState.get(target) || { hasInteracted: false, hasBlurred: false };
      st.hasInteracted = true;
      validationDirtyState.set(target, st);
      if (target.getAttribute("aria-invalid") === "true" || st.hasBlurred) {
        syncField(target);
      }
    }
  });

  rootEl.addEventListener(
    "invalid",
    (e) => {
      const target = e.target;
      if (target && target.matches && target.matches("input, select, textarea")) {
        validationDirtyState.set(target, { hasInteracted: true, hasBlurred: true });
        syncField(target);
      }
    },
    true
  );

  rootEl.addEventListener(
    "reset",
    () => {
      rootEl.querySelectorAll("input, select, textarea").forEach((el) => {
        validationDirtyState.delete(el);
        el.classList.remove("user-invalid-fallback", "user-valid-fallback");
        el.setAttribute("aria-invalid", "false");
        linkError(el, false);
      });
    },
    true
  );
}

const rovingBound = new WeakSet();

export function initEditorToolbar(toolbarEl) {
  if (!toolbarEl || rovingBound.has(toolbarEl)) return;
  rovingBound.add(toolbarEl);

  // Use native focusgroup when available; install roving tabindex only as fallback
  if ("focusGroup" in HTMLElement.prototype) return;

  const getItems = () => [...toolbarEl.querySelectorAll("button, a")].filter((el) => !el.hidden);
  const items = getItems();
  if (!items.length) return;

  items.forEach((b, idx) => {
    b.tabIndex = idx === 0 ? 0 : -1;
  });

  toolbarEl.addEventListener("focusin", ({ target }) => {
    const current = getItems();
    if (!current.includes(target)) return;
    current.forEach((b) => {
      b.tabIndex = b === target ? 0 : -1;
    });
  });

  toolbarEl.addEventListener("keydown", (e) => {
    const current = getItems();
    const idx = current.indexOf(document.activeElement);
    if (idx === -1) return;

    const rtl = getComputedStyle(toolbarEl).direction === "rtl";
    let nextIdx = -1;
    if (e.key === "ArrowRight") nextIdx = (idx + (rtl ? -1 : 1) + current.length) % current.length;
    else if (e.key === "ArrowLeft") nextIdx = (idx + (rtl ? 1 : -1) + current.length) % current.length;
    else if (e.key === "Home") nextIdx = 0;
    else if (e.key === "End") nextIdx = current.length - 1;

    if (nextIdx !== -1) {
      e.preventDefault();
      current[nextIdx].focus();
    }
  });
}

export function initTabsKeyboard(tablistEl) {
  if (!tablistEl || rovingBound.has(tablistEl)) return;
  rovingBound.add(tablistEl);

  const getTabs = () => [...tablistEl.querySelectorAll('[role="tab"]')];

  if (!("focusGroup" in HTMLElement.prototype)) {
    tablistEl.addEventListener("keydown", (e) => {
      const tabs = getTabs();
      const idx = tabs.indexOf(document.activeElement);
      if (idx === -1) return;

      let nextIdx = -1;
      if (e.key === "ArrowRight") nextIdx = (idx + 1) % tabs.length;
      else if (e.key === "ArrowLeft") nextIdx = (idx - 1 + tabs.length) % tabs.length;
      else if (e.key === "Home") nextIdx = 0;
      else if (e.key === "End") nextIdx = tabs.length - 1;

      if (nextIdx !== -1) {
        e.preventDefault();
        tabs[nextIdx].focus();
        tabs[nextIdx].click();
      }
    });
  }

  tablistEl.addEventListener("click", (e) => {
    const tab = e.target.closest('[role="tab"]');
    if (tab && tab.scrollIntoView) {
      tab.scrollIntoView({ block: "nearest", inline: "nearest" });
    }
  });
}

export async function extractDominantColors(dataUrl, count = 5) {
  if (!dataUrl) return [];
  return new Promise((resolve) => {
    const img = new Image();
    img.crossOrigin = "anonymous";
    img.onload = () => {
      try {
        const size = 64;
        const canvas = document.createElement("canvas");
        canvas.width = size;
        canvas.height = size;
        const ctx = canvas.getContext("2d", { willReadFrequently: true });
        if (!ctx) {
          resolve([]);
          return;
        }
        ctx.drawImage(img, 0, 0, size, size);
        const { data } = ctx.getImageData(0, 0, size, size);
        const buckets = new Map();

        for (let i = 0; i < data.length; i += 4) {
          const a = data[i + 3];
          if (a < 128) continue;
          const r = data[i];
          const g = data[i + 1];
          const b = data[i + 2];
          // Quantize into 24-step buckets so similar shades cluster cleanly
          const qr = Math.min(255, Math.round(r / 24) * 24);
          const qg = Math.min(255, Math.round(g / 24) * 24);
          const qb = Math.min(255, Math.round(b / 24) * 24);
          const key = `${qr},${qg},${qb}`;
          const prev = buckets.get(key) || { count: 0, r: 0, g: 0, b: 0 };
          prev.count += 1;
          prev.r += r;
          prev.g += g;
          prev.b += b;
          buckets.set(key, prev);
        }

        const ranked = [...buckets.values()]
          .sort((a, b) => b.count - a.count)
          .map((b) => ({
            r: Math.round(b.r / b.count),
            g: Math.round(b.g / b.count),
            b: Math.round(b.b / b.count)
          }));

        const chosen = [];
        const minDistSq = 36 * 36;
        for (const c of ranked) {
          if (chosen.length >= count) break;
          const tooClose = chosen.some((p) => {
            const dr = p.r - c.r;
            const dg = p.g - c.g;
            const db = p.b - c.b;
            return dr * dr + dg * dg + db * db < minDistSq;
          });
          if (!tooClose) chosen.push(c);
        }

        for (const c of ranked) {
          if (chosen.length >= count) break;
          if (!chosen.includes(c)) chosen.push(c);
        }

        const toHex = (n) => n.toString(16).padStart(2, "0").toUpperCase();
        resolve(chosen.slice(0, count).map((c) => `#${toHex(c.r)}${toHex(c.g)}${toHex(c.b)}`));
      } catch {
        resolve([]);
      }
    };
    img.onerror = () => resolve([]);
    img.src = dataUrl;
  });
}

// ── Phase 3: Dynamic Motion Interactive Stages ─────────────────────────────
const dynamicStageCleanups = new WeakMap();

export function disposeDynamicMotionStage(root) {
  if (!root) return;
  const cleanup = dynamicStageCleanups.get(root);
  if (typeof cleanup === "function") {
    cleanup();
    dynamicStageCleanups.delete(root);
  }
}

export function initDynamicMotionStage(root, demoKey, speed = 1) {
  if (!root) return;
  disposeDynamicMotionStage(root);

  const ac = new AbortController();
  const { signal } = ac;
  const reduced = prefersReducedMotion();
  const durScale = speed > 0 ? 1 / speed : 1;

  if (demoKey === "magnetic-pill") {
    const btn = root.querySelector('[data-dyn="magnetic-btn"]');
    if (btn) {
      btn.addEventListener("pointermove", (e) => {
        if (reduced) return;
        const rect = btn.getBoundingClientRect();
        const dx = Math.max(-14, Math.min(14, (e.clientX - (rect.left + rect.width / 2)) * 0.28));
        const dy = Math.max(-10, Math.min(10, (e.clientY - (rect.top + rect.height / 2)) * 0.28));
        animate(btn, { x: dx, y: dy }, { type: "spring", bounce: 0, duration: 0.18 * durScale });
      }, { signal });
      btn.addEventListener("pointerleave", () => {
        if (reduced) return;
        animate(btn, { x: 0, y: 0, scale: 1 }, { type: "spring", bounce: 0.25, duration: 0.42 * durScale });
      }, { signal });
      btn.addEventListener("pointerdown", () => {
        if (reduced) return;
        animate(btn, { scale: 0.96 }, { duration: 0.1 * durScale, ease: [0.22, 1, 0.36, 1] });
      }, { signal });
      btn.addEventListener("pointerup", () => {
        if (reduced) return;
        animate(btn, { scale: 1 }, { type: "spring", bounce: 0.2, duration: 0.28 * durScale });
      }, { signal });
    }
  } else if (demoKey === "morphing-tabs") {
    const tabs = [...root.querySelectorAll('[data-dyn="tab"]')];
    const pill = root.querySelector('[data-dyn="tab-pill"]');
    const movePill = (target, instant = false) => {
      if (!pill || !target) return;
      const x = target.offsetLeft - 4;
      const w = target.offsetWidth;
      pill.style.width = `${w}px`;
      if (reduced || instant) {
        pill.style.transform = `translateX(${x}px)`;
      } else {
        animate(pill, { transform: `translateX(${x}px)` }, { type: "spring", bounce: 0.16, duration: 0.34 * durScale });
      }
      tabs.forEach((t) => t.setAttribute("aria-selected", t === target ? "true" : "false"));
    };

    if (tabs.length > 0) {
      const activeTab = tabs.find((t) => t.getAttribute("aria-selected") === "true") || tabs[0];
      requestAnimationFrame(() => movePill(activeTab, true));
      tabs.forEach((tab) => {
        tab.addEventListener("click", () => movePill(tab, false), { signal });
      });
    }
  } else if (demoKey === "tilt-card-3d") {
    const card = root.querySelector('[data-dyn="tilt-card"]');
    const sheen = root.querySelector('[data-dyn="tilt-sheen"]');
    if (card) {
      card.addEventListener("pointermove", (e) => {
        if (reduced) return;
        const rect = card.getBoundingClientRect();
        const nx = ((e.clientX - rect.left) / rect.width) * 2 - 1;
        const ny = ((e.clientY - rect.top) / rect.height) * 2 - 1;
        const rx = -ny * 9;
        const ry = nx * 10;
        animate(card, { rotateX: rx, rotateY: ry }, { type: "spring", bounce: 0, duration: 0.2 * durScale });
        if (sheen) {
          animate(sheen, { x: nx * 24, y: ny * 14, opacity: 0.24 }, { duration: 0.18 * durScale });
        }
      }, { signal });
      card.addEventListener("pointerleave", () => {
        if (reduced) return;
        animate(card, { rotateX: 0, rotateY: 0 }, { type: "spring", bounce: 0.15, duration: 0.42 * durScale });
        if (sheen) {
          animate(sheen, { x: 0, y: 0, opacity: 0.08 }, { duration: 0.3 * durScale });
        }
      }, { signal });
    }
  } else if (demoKey === "magnification-dock") {
    const dock = root.querySelector('[data-dyn="dock"]');
    const items = [...root.querySelectorAll('[data-dyn="dock-item"]')];
    if (dock && items.length > 0) {
      const applyWave = (activeIndex) => {
        if (reduced) return;
        items.forEach((item, idx) => {
          const dist = Math.abs(idx - activeIndex);
          const scale = dist === 0 ? 1.36 : dist === 1 ? 1.16 : 1;
          const y = dist === 0 ? -7 : dist === 1 ? -2 : 0;
          animate(item, { scale, y }, { type: "spring", bounce: 0.18, duration: 0.28 * durScale });
        });
      };
      items.forEach((item, idx) => {
        item.addEventListener("pointerenter", () => applyWave(idx), { signal });
        item.addEventListener("focus", () => applyWave(idx), { signal });
      });
      const resetDock = () => {
        if (reduced) return;
        items.forEach((item) => {
          animate(item, { scale: 1, y: 0 }, { type: "spring", bounce: 0.15, duration: 0.34 * durScale });
        });
      };
      dock.addEventListener("pointerleave", resetDock, { signal });
      dock.addEventListener("focusout", (e) => {
        if (!dock.contains(e.relatedTarget)) resetDock();
      }, { signal });
    }
  } else if (demoKey === "expanding-stack") {
    const stack = root.querySelector('[data-dyn="stack"]');
    const cards = [...root.querySelectorAll('[data-dyn="stack-card"]')];
    const renderStack = (expanded, instant = false) => {
      if (!stack) return;
      stack.dataset.expanded = expanded ? "true" : "false";
      cards.forEach((card, idx) => {
        const y = expanded ? idx * 46 : idx * 8;
        const scale = expanded ? 1 : 1 - idx * 0.045;
        const opacity = expanded ? 1 : 1 - idx * 0.14;
        if (reduced || instant) {
          card.style.transform = `translateY(${y}px) scale(${scale})`;
          card.style.opacity = String(opacity);
        } else {
          animate(card, { y, scale, opacity }, {
            type: "spring",
            bounce: 0.14,
            duration: 0.38 * durScale,
            delay: idx * 0.03 * durScale
          });
        }
      });
    };
    if (stack && cards.length > 0) {
      renderStack(stack.dataset.expanded === "true", true);
      stack.addEventListener("click", () => {
        renderStack(stack.dataset.expanded !== "true", false);
      }, { signal });
    }
  } else if (demoKey === "rolling-counter") {
    const btn = root.querySelector('[data-dyn="counter-btn"]');
    const valEl = root.querySelector('[data-dyn="counter-val"]');
    if (btn && valEl) {
      btn.addEventListener("click", () => {
        const current = Number(valEl.dataset.value || "1240");
        const next = current + 128;
        valEl.dataset.value = String(next);
        valEl.textContent = next.toLocaleString("en-US");
        if (!reduced) {
          animate(valEl, { y: [10, 0], opacity: [0.35, 1] }, {
            type: "spring",
            bounce: 0.12,
            duration: 0.32 * durScale
          });
        }
      }, { signal });
    }
  } else if (demoKey === "morphing-command-pill") {
    const pill = root.querySelector('[data-dyn="command-pill"]');
    const toggle = root.querySelector('[data-dyn="pill-toggle"]');
    const actions = [...root.querySelectorAll('[data-dyn="pill-action"]')];
    const applyPillState = (open, instant = false) => {
      if (!pill) return;
      pill.dataset.open = open ? "true" : "false";
      if (toggle) toggle.setAttribute("aria-expanded", open ? "true" : "false");
      actions.forEach((el, idx) => {
        el.hidden = !open;
        if (open && !reduced && !instant) {
          animate(el, { opacity: [0, 1], x: [-8, 0] }, {
            type: "spring",
            bounce: 0.14,
            duration: 0.28 * durScale,
            delay: idx * 0.04 * durScale
          });
        }
      });
    };
    if (pill && toggle) {
      applyPillState(false, true);
      toggle.addEventListener("click", () => {
        applyPillState(pill.dataset.open !== "true", false);
      }, { signal });
    }
  }

  dynamicStageCleanups.set(root, () => ac.abort());
}

export function replayDynamicMotion(root, demoKey, speed = 1) {
  if (!root || prefersReducedMotion()) return;
  const durScale = speed > 0 ? 1 / speed : 1;

  switch (demoKey) {
    case "magnetic-pill": {
      const btn = root.querySelector('[data-dyn="magnetic-btn"]');
      if (btn) {
        animate(btn, { x: [0, 10, -4, 0], y: [0, -4, 2, 0] }, { type: "spring", bounce: 0.25, duration: 0.55 * durScale });
      }
      break;
    }
    case "morphing-tabs": {
      const tabs = [...root.querySelectorAll('[data-dyn="tab"]')];
      const currentIdx = tabs.findIndex((t) => t.getAttribute("aria-selected") === "true");
      const next = tabs[(currentIdx + 1) % Math.max(tabs.length, 1)];
      if (next) next.click();
      break;
    }
    case "tilt-card-3d": {
      const card = root.querySelector('[data-dyn="tilt-card"]');
      if (card) {
        animate(card, { rotateX: [0, -8, 6, 0], rotateY: [0, 10, -8, 0] }, { duration: 0.72 * durScale, ease: [0.22, 1, 0.36, 1] });
      }
      break;
    }
    case "kinetic-word-reveal": {
      const words = [...root.querySelectorAll('[data-dyn="word"]')];
      if (words.length > 0) {
        animate(words, { y: [22, 0], opacity: [0, 1] }, {
          delay: stagger(0.055 * durScale),
          duration: 0.42 * durScale,
          ease: [0.22, 1, 0.36, 1]
        });
      }
      break;
    }
    case "magnification-dock": {
      const items = [...root.querySelectorAll('[data-dyn="dock-item"]')];
      if (items.length > 0) {
        animate(items, { scale: [1, 1.32, 1], y: [0, -7, 0] }, {
          delay: stagger(0.055 * durScale),
          duration: 0.52 * durScale,
          ease: [0.22, 1, 0.36, 1]
        });
      }
      break;
    }
    case "expanding-stack": {
      const stack = root.querySelector('[data-dyn="stack"]');
      if (stack) stack.click();
      break;
    }
    case "rolling-counter": {
      const btn = root.querySelector('[data-dyn="counter-btn"]');
      if (btn) btn.click();
      break;
    }
    case "morphing-command-pill": {
      const toggle = root.querySelector('[data-dyn="pill-toggle"]');
      if (toggle) toggle.click();
      break;
    }
  }
}

// ── Editor Undo/Redo Keyboard Shortcuts ────────────────────────────────────
let editorShortcutController = null;

export function disposeEditorShortcuts() {
  if (editorShortcutController) {
    editorShortcutController.abort();
    editorShortcutController = null;
  }
}

export function initEditorShortcuts(dotNetRef) {
  disposeEditorShortcuts();
  if (!dotNetRef) return;

  editorShortcutController = new AbortController();
  const { signal } = editorShortcutController;

  window.addEventListener("keydown", (e) => {
    if (!(e.metaKey || e.ctrlKey) || e.altKey) return;
    const tag = e.target?.tagName;
    if (tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT" || e.target?.isContentEditable) {
      return;
    }

    const key = e.key.toLowerCase();
    if (key === "z" && !e.shiftKey) {
      e.preventDefault();
      dotNetRef.invokeMethodAsync("OnUndoShortcut").catch(() => {});
    } else if ((key === "z" && e.shiftKey) || key === "y") {
      e.preventDefault();
      dotNetRef.invokeMethodAsync("OnRedoShortcut").catch(() => {});
    }
  }, { signal });
}

// ── Editor Live Motion Preview ─────────────────────────────────────────────
function runEditorPreset(el, presetKey, delay = 0) {
  if (!el || !presetKey || presetKey === "none") return;

  switch (presetKey) {
    case "fade-rise":
    case "modal-rise":
    case "toast-settle":
    case "toast-stack":
      animate(el, { y: [14, 0], opacity: [0.25, 1] }, { duration: 0.42, delay, ease: [0.22, 1, 0.36, 1] });
      break;
    case "sheet-snap":
      animate(el, { y: [22, 0], opacity: [0.4, 1] }, { duration: 0.44, delay, ease: [0.32, 0.72, 0, 1] });
      break;
    case "spring-lift":
    case "spring-card":
    case "spring-card-lift":
      animate(el, { y: [0, -7, 0], scale: [1, 1.025, 1] }, { type: "spring", bounce: 0.24, duration: 0.48, delay });
      break;
    case "shutter-reveal":
    case "shutter-clip":
      animate(el, { clipPath: ["inset(0 0 100% 0)", "inset(0 0 0% 0)"], opacity: [0.35, 1] }, { duration: 0.52, delay, ease: [0.76, 0, 0.24, 1] });
      break;
    case "stagger-cascade":
    case "kinetic-word-reveal":
    case "expanding-stack": {
      const children = [...el.querySelectorAll(".blk-card, .tpl-metric, .tpl-tier, .blk-actions > *")];
      if (children.length > 0) {
        animate(children, { y: [12, 0], opacity: [0.25, 1] }, { delay: stagger(0.05, { startDelay: delay }), duration: 0.4, ease: [0.22, 1, 0.36, 1] });
      } else {
        animate(el, { y: [14, 0], opacity: [0.25, 1] }, { duration: 0.4, delay, ease: [0.22, 1, 0.36, 1] });
      }
      break;
    }
    case "magnetic-cta":
    case "magnetic-pill":
    case "magnetic-nudge":
      animate(el, { x: [0, 8, -3, 0], scale: [1, 1.03, 1] }, { type: "spring", bounce: 0.25, duration: 0.46, delay });
      break;
    case "tilt-hover":
    case "tilt-card-3d":
      animate(el, { rotateX: [0, -6, 4, 0], rotateY: [0, 8, -5, 0] }, { duration: 0.62, delay, ease: [0.22, 1, 0.36, 1] });
      break;
    case "press-detent":
      animate(el, { scale: [1, 0.96, 1] }, { type: "spring", bounce: 0.2, duration: 0.32, delay });
      break;
    case "tab-slide":
    case "pill-tab-glide":
    case "morphing-tabs":
    case "toggle-detent":
      animate(el, { x: [0, 12, 0] }, { type: "spring", bounce: 0.2, duration: 0.44, delay });
      break;
    case "magnification-dock":
      animate(el, { scale: [1, 1.08, 1], y: [0, -5, 0] }, { type: "spring", bounce: 0.22, duration: 0.44, delay });
      break;
    case "rolling-counter":
      animate(el, { y: [10, 0], opacity: [0.35, 1] }, { type: "spring", bounce: 0.14, duration: 0.36, delay });
      break;
    case "morphing-command-pill":
      animate(el, { scale: [0.96, 1.02, 1], opacity: [0.5, 1] }, { type: "spring", bounce: 0.18, duration: 0.4, delay });
      break;
    case "refresh-orb":
      animate(el, { scale: [0.94, 1.04, 1], rotate: [0, 6, 0] }, { duration: 0.5, delay, ease: [0.22, 1, 0.36, 1] });
      break;
    case "skeleton-shimmer":
      animate(el, { opacity: [0.45, 1, 0.72, 1] }, { duration: 0.72, delay, ease: [0.4, 0, 0.2, 1] });
      break;
    default:
      playMotionDemo(el, presetKey, 1);
      break;
  }
}

export function playEditorTargetMotion(canvasId, targetKey, demoKey) {
  if (prefersReducedMotion() || !demoKey || demoKey === "none") return;
  const canvas = document.getElementById(canvasId);
  if (!canvas) return;
  const target = targetKey
    ? canvas.querySelector(`[data-anim-target="${CSS.escape(targetKey)}"]`)
    : canvas;
  if (target) {
    runEditorPreset(target, demoKey, 0);
  }
}

export function playEditorMotionPreview(canvasId, pageAnimKey = "none") {
  if (prefersReducedMotion()) return;
  const canvas = document.getElementById(canvasId);
  if (!canvas) return;

  const animatedNodes = [...canvas.querySelectorAll("[data-anim-key]")];
  let offset = 0;
  let ranAny = false;

  for (const node of animatedNodes) {
    const key = node.dataset.animKey;
    if (key && key !== "none") {
      runEditorPreset(node, key, offset);
      offset += 0.055;
      ranAny = true;
    }
  }

  if (pageAnimKey && pageAnimKey !== "none") {
    const blocks = [...canvas.querySelectorAll("[data-block-anim]")];
    if (blocks.length > 0) {
      for (const block of blocks) {
        if (!block.dataset.animKey || block.dataset.animKey === "none") {
          runEditorPreset(block, pageAnimKey, offset);
          offset += 0.055;
          ranAny = true;
        }
      }
    } else if (!ranAny) {
      runEditorPreset(canvas, pageAnimKey, 0);
    }
  }
}
