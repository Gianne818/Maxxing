-- UI/UX Maxxing — Idempotent Curated Catalog Seed Data
-- 12 Designs (4 Weekly Drops), 16 Fonts, 12 Animations, 12 Color Palettes, 10 Inspiration Links

-- ---------------------------------------------------------------------------
-- 1. Designs (12 total: 7 Website, 5 Mobile; 4 marked is_weekly_drop = true)
-- ---------------------------------------------------------------------------

INSERT INTO public.designs (
    slug, title, description, template_key, platform, screen_type, theme,
    primary_color_tag, fonts_used, default_config, drop_week, is_weekly_drop, published_at
)
VALUES
(
    'atelier-editorial-hero',
    'Atelier Editorial Hero',
    'Light-first newsprint hero layout with architectural photography, brass badge accent, and high-contrast geometric display headline.',
    'saas-editorial',
    'website',
    'landing',
    'light',
    'Brass',
    ARRAY['League Spartan', 'Figtree'],
    '{
        "brandName": "Atelier Studio",
        "headline": "Build interfaces people remember.",
        "subheadline": "Curated components, tested typography, and exportable palettes ready to ship.",
        "primaryCta": "Start trial",
        "secondaryCta": "Read specimen",
        "headingFont": "League Spartan",
        "bodyFont": "Figtree",
        "bgHex": "#E8E8E3",
        "surfaceHex": "#DCDCD6",
        "primaryHex": "#181715",
        "accentHex": "#BFB21A",
        "textHex": "#181715",
        "mutedHex": "#43423D",
        "radiusPx": 4,
        "themeMode": "light",
        "imagePath": "/images/arch-1081.jpg",
        "imageAlt": "Architectural facade study in daylight"
    }'::jsonb,
    '2026-W48',
    true,
    now() - interval '1 hour'
),
(
    'achromatic-revenue-ledger',
    'Achromatic Revenue Ledger',
    'Quiet dark SaaS ledger combining tabular numeric figures, compact status pills, and low-glare graphite surfaces.',
    'analytics-ledger',
    'website',
    'dashboard',
    'dark',
    'Graphite',
    ARRAY['Space Grotesk', 'JetBrains Mono', 'Figtree'],
    '{
        "brandName": "Relay Ops",
        "headline": "Monthly settlement in real time.",
        "subheadline": "Clear balances, verified payouts, and zero visual clutter across every account.",
        "primaryCta": "Export ledger",
        "secondaryCta": "Filter accounts",
        "headingFont": "Space Grotesk",
        "bodyFont": "Figtree",
        "bgHex": "#141412",
        "surfaceHex": "#1E1E1B",
        "primaryHex": "#F5F5F0",
        "accentHex": "#BFB21A",
        "textHex": "#F5F5F0",
        "mutedHex": "#A8A79F",
        "radiusPx": 6,
        "themeMode": "dark",
        "imagePath": "/images/arch-887.jpg",
        "imageAlt": "Geometric concrete grid pattern"
    }'::jsonb,
    '2026-W48',
    true,
    now() - interval '2 hours'
),
(
    'split-editorial-sign-in',
    'Split Editorial Sign-In',
    'Asymmetric 50/50 authentication screen balancing focused form validation on paper against an architectural plate.',
    'split-auth',
    'website',
    'auth',
    'light',
    'Sand',
    ARRAY['Instrument Serif', 'Figtree'],
    '{
        "brandName": "Kiosk Journal",
        "headline": "Welcome back to your workspace.",
        "subheadline": "Sign in to sync saved palettes, font pairings, and custom moodboards.",
        "primaryCta": "Continue with email",
        "secondaryCta": "Create account",
        "headingFont": "Instrument Serif",
        "bodyFont": "Figtree",
        "bgHex": "#F4EFE6",
        "surfaceHex": "#EAE2D4",
        "primaryHex": "#1E1B18",
        "accentHex": "#B85D38",
        "textHex": "#1E1B18",
        "mutedHex": "#5E564D",
        "radiusPx": 6,
        "themeMode": "light",
        "imagePath": "/images/arch-620.jpg",
        "imageAlt": "Warm minimalist concrete gallery wall"
    }'::jsonb,
    '2026-W48',
    true,
    now() - interval '3 hours'
),
(
    'nordic-pocket-wallet',
    'Nordic Pocket Wallet',
    'Tactile mobile banking overview with rounded balance card, single-thumb quick transfer controls, and clean activity feed.',
    'mobile-wallet',
    'mobile',
    'finance',
    'light',
    'Terracotta',
    ARRAY['Plus Jakarta Sans', 'Inter'],
    '{
        "brandName": "Krono Pay",
        "headline": "Your daily balance, settled.",
        "subheadline": "Instant card controls, transparent exchange rates, and calm weekly spend targets.",
        "primaryCta": "Send funds",
        "secondaryCta": "Freeze card",
        "headingFont": "Plus Jakarta Sans",
        "bodyFont": "Inter",
        "bgHex": "#F7F4EE",
        "surfaceHex": "#ECE7DD",
        "primaryHex": "#1C1A17",
        "accentHex": "#C85A32",
        "textHex": "#1C1A17",
        "mutedHex": "#5E5A52",
        "radiusPx": 16,
        "themeMode": "light",
        "imagePath": "/images/arch-855.jpg",
        "imageAlt": "Sunlit terracotta architectural geometry"
    }'::jsonb,
    '2026-W48',
    true,
    now() - interval '4 hours'
),
(
    'three-tier-pricing-matrix',
    'Three-Tier Pricing Matrix',
    'Structured SaaS pricing comparison with scannable annual toggle, highlighted studio tier, and honest feature matrix.',
    'tiered-pricing',
    'website',
    'pricing',
    'light',
    'Cobalt',
    ARRAY['Manrope', 'Figtree'],
    '{
        "brandName": "Draftwork Cloud",
        "headline": "Predictable pricing for every studio.",
        "subheadline": "Start free as a solo designer and upgrade only when your team shares libraries.",
        "primaryCta": "Choose Studio",
        "secondaryCta": "Compare plans",
        "headingFont": "Manrope",
        "bodyFont": "Figtree",
        "bgHex": "#F3F5F8",
        "surfaceHex": "#E4E8EE",
        "primaryHex": "#111A2C",
        "accentHex": "#2557D6",
        "textHex": "#111A2C",
        "mutedHex": "#4B566B",
        "radiusPx": 8,
        "themeMode": "light",
        "imagePath": "/images/arch-1081.jpg",
        "imageAlt": "Crisp blue-hour architectural elevation"
    }'::jsonb,
    '2026-W47',
    false,
    now() - interval '4 days'
),
(
    'architectural-studio-index',
    'Architectural Studio Index',
    'Dark editorial portfolio showcase with serif monograph headline, hairline metadata rules, and plate exhibition grid.',
    'creative-portfolio',
    'website',
    'portfolio',
    'dark',
    'Obsidian',
    ARRAY['Fraunces', 'DM Sans'],
    '{
        "brandName": "Monolith Press",
        "headline": "Selected structures, 2022–2026.",
        "subheadline": "A digital monograph cataloging civic timber pavilions and quiet museum interiors.",
        "primaryCta": "View index",
        "secondaryCta": "Commission inquiry",
        "headingFont": "Fraunces",
        "bodyFont": "DM Sans",
        "bgHex": "#111110",
        "surfaceHex": "#1B1B19",
        "primaryHex": "#EFECE6",
        "accentHex": "#D4B83A",
        "textHex": "#EFECE6",
        "mutedHex": "#9F9C93",
        "radiusPx": 2,
        "themeMode": "dark",
        "imagePath": "/images/arch-887.jpg",
        "imageAlt": "Monochrome modernist building facade"
    }'::jsonb,
    '2026-W47',
    false,
    now() - interval '5 days'
),
(
    'monochrome-product-gallery',
    'Monochrome Product Gallery',
    'Minimalist object store layout placing photography and material specs ahead of promotional badges.',
    'minimal-ecommerce',
    'website',
    'ecommerce',
    'light',
    'Terracotta',
    ARRAY['Syne', 'Inter'],
    '{
        "brandName": "Object Zero",
        "headline": "Brushed aluminum desk tools.",
        "subheadline": "Machined in small batches from recycled architectural extrusion stock.",
        "primaryCta": "Add to bag",
        "secondaryCta": "Inspect dimensions",
        "headingFont": "Syne",
        "bodyFont": "Inter",
        "bgHex": "#F5F2EC",
        "surfaceHex": "#EAE4DA",
        "primaryHex": "#181715",
        "accentHex": "#B65332",
        "textHex": "#181715",
        "mutedHex": "#57524A",
        "radiusPx": 4,
        "themeMode": "light",
        "imagePath": "/images/arch-620.jpg",
        "imageAlt": "Minimalist sculptural gallery object"
    }'::jsonb,
    '2026-W46',
    false,
    now() - interval '8 days'
),
(
    'command-prompt-workspace',
    'Command Prompt Workspace',
    'Keyboard-first AI assistant workspace with token telemetry, thread history, and structured diff cards.',
    'ai-workspace',
    'website',
    'workspace',
    'dark',
    'Emerald',
    ARRAY['Bricolage Grotesque', 'JetBrains Mono', 'Inter'],
    '{
        "brandName": "Trace Workbench",
        "headline": "Ship UI tokens straight from prompts.",
        "subheadline": "Inspect component hierarchies, check WCAG ratios, and export CSS variables live.",
        "primaryCta": "Run prompt",
        "secondaryCta": "Open CLI docs",
        "headingFont": "Bricolage Grotesque",
        "bodyFont": "Inter",
        "bgHex": "#0F1211",
        "surfaceHex": "#181D1B",
        "primaryHex": "#EBF2EE",
        "accentHex": "#2BA878",
        "textHex": "#EBF2EE",
        "mutedHex": "#8FA198",
        "radiusPx": 8,
        "themeMode": "dark",
        "imagePath": "/images/arch-855.jpg",
        "imageAlt": "Precision geometric structure"
    }'::jsonb,
    '2026-W46',
    false,
    now() - interval '9 days'
),
(
    'editorial-onboarding-walkthrough',
    'Editorial Onboarding Walkthrough',
    'Calm mobile welcome sequence pairing bold geometric headers with progressive dot pagination and single-CTA ergonomics.',
    'mobile-onboarding',
    'mobile',
    'onboarding',
    'light',
    'Brass',
    ARRAY['Outfit', 'Figtree'],
    '{
        "brandName": "Folio Mobile",
        "headline": "Collect visual taste without noise.",
        "subheadline": "Snap any screen, pull exact colors automatically, and organize by pattern.",
        "primaryCta": "Get started",
        "secondaryCta": "Skip intro",
        "headingFont": "Outfit",
        "bodyFont": "Figtree",
        "bgHex": "#EAEAE5",
        "surfaceHex": "#DEDED8",
        "primaryHex": "#181715",
        "accentHex": "#BFB21A",
        "textHex": "#181715",
        "mutedHex": "#474641",
        "radiusPx": 18,
        "themeMode": "light",
        "imagePath": "/images/arch-1081.jpg",
        "imageAlt": "Architectural upward perspective"
    }'::jsonb,
    '2026-W46',
    false,
    now() - interval '10 days'
),
(
    'daily-cadence-tracker',
    'Daily Cadence Tracker',
    'High-contrast dark fitness mobile dashboard focusing on weekly zone minutes, pace splits, and recovery score.',
    'mobile-fitness',
    'mobile',
    'fitness',
    'dark',
    'Lime',
    ARRAY['Space Grotesk', 'IBM Plex Mono'],
    '{
        "brandName": "Cadence Lab",
        "headline": "Week 48 aerobic readiness.",
        "subheadline": "42.5 km logged across four threshold sessions with steady heart-rate drift.",
        "primaryCta": "Log session",
        "secondaryCta": "View splits",
        "headingFont": "Space Grotesk",
        "bodyFont": "IBM Plex Mono",
        "bgHex": "#121411",
        "surfaceHex": "#1C201A",
        "primaryHex": "#F3F6EE",
        "accentHex": "#A3CF32",
        "textHex": "#F3F6EE",
        "mutedHex": "#9AA391",
        "radiusPx": 16,
        "themeMode": "dark",
        "imagePath": "/images/arch-887.jpg",
        "imageAlt": "Repetitive geometric facade"
    }'::jsonb,
    '2026-W45',
    false,
    now() - interval '12 days'
),
(
    'biometric-vault-lock',
    'Biometric Vault Lock',
    'Crisp mobile passcode and Face ID gate designed with generous tap targets and subtle keypad state feedback.',
    'mobile-passcode',
    'mobile',
    'auth',
    'dark',
    'Cobalt',
    ARRAY['DM Sans', 'JetBrains Mono'],
    '{
        "brandName": "Keystone Vault",
        "headline": "Enter vault passcode",
        "subheadline": "Protected with hardware enclave keys and session auto-lock.",
        "primaryCta": "Use biometrics",
        "secondaryCta": "Switch profile",
        "headingFont": "DM Sans",
        "bodyFont": "JetBrains Mono",
        "bgHex": "#0E131D",
        "surfaceHex": "#172030",
        "primaryHex": "#EEF3FA",
        "accentHex": "#4D8BFF",
        "textHex": "#EEF3FA",
        "mutedHex": "#8C9CB8",
        "radiusPx": 20,
        "themeMode": "dark",
        "imagePath": "/images/arch-620.jpg",
        "imageAlt": "Architectural vault detail"
    }'::jsonb,
    '2026-W45',
    false,
    now() - interval '14 days'
),
(
    'curated-drop-feed',
    'Curated Drop Feed',
    'Mobile commerce discovery feed built around horizontal category chips, editorial lookbook cards, and quick save.',
    'mobile-shop-feed',
    'mobile',
    'ecommerce',
    'light',
    'Sage',
    ARRAY['Newsreader', 'Figtree'],
    '{
        "brandName": "Mercantile Co.",
        "headline": "Autumn utilitarian objects.",
        "subheadline": "Small-batch ceramics, heavyweight linen, and stationery curated weekly.",
        "primaryCta": "Reserve piece",
        "secondaryCta": "Save to board",
        "headingFont": "Newsreader",
        "bodyFont": "Figtree",
        "bgHex": "#F2F4EE",
        "surfaceHex": "#E3E8DC",
        "primaryHex": "#1A221B",
        "accentHex": "#4E7A56",
        "textHex": "#1A221B",
        "mutedHex": "#526054",
        "radiusPx": 14,
        "themeMode": "light",
        "imagePath": "/images/arch-855.jpg",
        "imageAlt": "Balanced concrete studio geometry"
    }'::jsonb,
    '2026-W45',
    false,
    now() - interval '15 days'
)
ON CONFLICT (slug) DO NOTHING;

-- ---------------------------------------------------------------------------
-- 2. Fonts (16 curated Google Fonts across sans, serif, display, mono)
-- ---------------------------------------------------------------------------

INSERT INTO public.fonts (name, family, category, weights, google_fonts_url, sample_text, pairing_notes)
VALUES
(
    'League Spartan',
    '''League Spartan'', sans-serif',
    'display',
    ARRAY[500, 600, 700, 800],
    'https://fonts.googleapis.com/css2?family=League+Spartan:wght@500;600;700;800&display=swap',
    'Crafted grids and crisp hierarchy',
    'Pair bold condensed headlines with Figtree or Inter body copy at -0.025em tracking.'
),
(
    'Figtree',
    '''Figtree'', sans-serif',
    'sans',
    ARRAY[400, 500, 600, 700],
    'https://fonts.googleapis.com/css2?family=Figtree:wght@400;500;600;700&display=swap',
    'Readable geometric body copy for interfaces',
    'Clean human-friendly sans ideal for dashboard tables, labels, and compact controls.'
),
(
    'Instrument Serif',
    '''Instrument Serif'', serif',
    'serif',
    ARRAY[400],
    'https://fonts.googleapis.com/css2?family=Instrument+Serif:ital@0;1&display=swap',
    'Editorial luxury with sculptural contrast',
    'Best used large (36px+) in hero headings over quiet warm paper backgrounds.'
),
(
    'Space Grotesk',
    '''Space Grotesk'', sans-serif',
    'display',
    ARRAY[400, 500, 600, 700],
    'https://fonts.googleapis.com/css2?family=Space+Grotesk:wght@400;500;600;700&display=swap',
    'Technical precision for modern SaaS',
    'Strong tabular numerals and distinctive ink-trap geometry suited to fintech and dev tools.'
),
(
    'Fraunces',
    '''Fraunces'', serif',
    'serif',
    ARRAY[400, 500, 600, 700],
    'https://fonts.googleapis.com/css2?family=Fraunces:opsz,wght@9..144,400;9..144,600;9..144,700&display=swap',
    'Wonky optical serif with quiet authority',
    'Pair soft 600-weight headings with neutral sans UI labels on cream or obsidian canvases.'
),
(
    'Inter',
    '''Inter'', sans-serif',
    'sans',
    ARRAY[400, 500, 600, 700],
    'https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap',
    'Neutral clarity across every dense screen',
    'Enable tabular-nums for financial dashboards and mobile settings lists.'
),
(
    'Plus Jakarta Sans',
    '''Plus Jakarta Sans'', sans-serif',
    'sans',
    ARRAY[400, 500, 600, 700, 800],
    'https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap',
    'Warm modern sans built for consumer apps',
    'Wide open apertures keep mobile wallet figures and button labels legible at 13px.'
),
(
    'DM Sans',
    '''DM Sans'', sans-serif',
    'sans',
    ARRAY[400, 500, 600, 700],
    'https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700&display=swap',
    'Crisp low-contrast geometric minimalism',
    'Pairs effortlessly with serif editorial titles or monospace metadata.'
),
(
    'Outfit',
    '''Outfit'', sans-serif',
    'display',
    ARRAY[400, 500, 600, 700],
    'https://fonts.googleapis.com/css2?family=Outfit:wght@400;500;600;700&display=swap',
    'Architectural cleanliness for onboarding flows',
    'Balanced stroke weights make short 3-to-5-word mobile statements feel composed.'
),
(
    'Playfair Display',
    '''Playfair Display'', serif',
    'serif',
    ARRAY[500, 600, 700],
    'https://fonts.googleapis.com/css2?family=Playfair+Display:wght@500;600;700&display=swap',
    'High-contrast magazine display rhythm',
    'Reserve for feature headlines with generous 1.1 line-height and understated body copy.'
),
(
    'Syne',
    '''Syne'', sans-serif',
    'display',
    ARRAY[600, 700, 800],
    'https://fonts.googleapis.com/css2?family=Syne:wght@600;700;800&display=swap',
    'Expressive wide stance for studio drops',
    'Wide proportions shine in uppercase eyebrow labels or oversized portfolio banners.'
),
(
    'Bricolage Grotesque',
    '''Bricolage Grotesque'', sans-serif',
    'display',
    ARRAY[500, 600, 700, 800],
    'https://fonts.googleapis.com/css2?family=Bricolage+Grotesque:wght@500;600;700;800&display=swap',
    'Tactile grotesque with unmistakable poise',
    'Distinctive ink traps bring personality to AI product heroes without sacrificing readability.'
),
(
    'Newsreader',
    '''Newsreader'', serif',
    'serif',
    ARRAY[400, 500, 600],
    'https://fonts.googleapis.com/css2?family=Newsreader:opsz,wght@6..72,400;6..72,500;6..72,600&display=swap',
    'Long-form editorial calm on paper surfaces',
    'Purpose-built for continuous digital reading and curated merchandise captions.'
),
(
    'Manrope',
    '''Manrope'', sans-serif',
    'sans',
    ARRAY[400, 500, 600, 700, 800],
    'https://fonts.googleapis.com/css2?family=Manrope:wght@400;500;600;700;800&display=swap',
    'Semi-condensed SaaS clarity at every scale',
    'Sturdy terminals keep pricing comparison tables scannable across desktop and mobile.'
),
(
    'JetBrains Mono',
    '''JetBrains Mono'', monospace',
    'mono',
    ARRAY[400, 500, 600],
    'https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@400;500;600&display=swap',
    '0123456789 // --ui-accent: #BFB21A;',
    'Increased x-height keeps token snippets, diffs, and numeric badges legible.'
),
(
    'IBM Plex Mono',
    '''IBM Plex Mono'', monospace',
    'mono',
    ARRAY[400, 500, 600],
    'https://fonts.googleapis.com/css2?family=IBM+Plex+Mono:wght@400;500;600&display=swap',
    'TELEMETRY :: 142 BPM // 04:18/KM',
    'Editorial technical warmth for timestamps, hardware specs, and fitness splits.'
)
ON CONFLICT (name) DO NOTHING;

-- ---------------------------------------------------------------------------
-- 3. Animations (12 Web & App Motion Samples)
-- ---------------------------------------------------------------------------

INSERT INTO public.animations (slug, title, description, platform, category, demo_key, css_snippet, trigger_type)
VALUES
(
    'spring-card-lift',
    'Spring card lift',
    'Critically damped spring elevation on pointer press and release.',
    'web',
    'Micro-interaction',
    'spring-card',
    '.card { transition: transform 280ms cubic-bezier(0.22, 1, 0.36, 1), box-shadow 280ms ease; }\n.card:hover { transform: translateY(-4px); }\n.card:active { transform: translateY(0) scale(0.985); }',
    'hover'
),
(
    'shutter-reveal',
    'Baseline shutter wipe',
    'Editorial entrance sliding masked headline type into view without bounce.',
    'web',
    'Transition',
    'shutter-reveal',
    '@keyframes shutterIn {\n  from { opacity: 0; transform: translateY(16px); }\n  to { opacity: 1; transform: translateY(0); }\n}\n.shutter { animation: shutterIn 420ms cubic-bezier(0.22, 1, 0.36, 1) both; }',
    'click'
),
(
    'tab-pill-slide',
    'Sliding indicator pill',
    'Active segmented control pill gliding smoothly between sibling tabs.',
    'app',
    'Navigation',
    'tab-slide',
    '.pill-indicator { transition: transform 300ms cubic-bezier(0.32, 0.72, 0, 1); will-change: transform; }',
    'click'
),
(
    'toast-settle',
    'Bottom-up toast settle',
    'Notification toast entering upward with crisp scale detent and quiet exit.',
    'app',
    'Feedback',
    'toast-settle',
    '@keyframes toastUp {\n  from { opacity: 0; transform: translateY(16px) scale(0.96); }\n  to { opacity: 1; transform: translateY(0) scale(1); }\n}\n.toast { animation: toastUp 240ms cubic-bezier(0.22, 1, 0.36, 1) both; }',
    'click'
),
(
    'magnetic-button-nudge',
    'Magnetic arrow nudge',
    'Inline primary button shifting its directional glyph forward on pointer intent.',
    'web',
    'Micro-interaction',
    'magnetic-nudge',
    '.btn-arrow svg { transition: transform 220ms cubic-bezier(0.22, 1, 0.36, 1); }\n.btn-arrow:hover svg { transform: translateX(4px); }',
    'hover'
),
(
    'skeleton-shimmer',
    'Directional paper shimmer',
    'Subtle low-contrast diagonal sweep for loading specimen cards without neon glare.',
    'web',
    'Loader',
    'skeleton-shimmer',
    '@keyframes paperSweep {\n  from { transform: translateX(-100%); }\n  to { transform: translateX(100%); }\n}\n.skeleton::after { animation: paperSweep 1.35s cubic-bezier(0.4, 0, 0.2, 1) infinite; }',
    'loop'
),
(
    'modal-backdrop-rise',
    'Top-layer dialog rise',
    'Native dialog entering smoothly from resting offset while backdrop blurs softly.',
    'web',
    'Transition',
    'modal-rise',
    'dialog[open] { transition: opacity 220ms ease, transform 240ms cubic-bezier(0.22, 1, 0.36, 1); }\n@starting-style { dialog[open] { opacity: 0; transform: translateY(10px) scale(0.985); } }',
    'click'
),
(
    'drawer-sheet-snap',
    'Mobile bottom sheet snap',
    'Tactile drawer curve mirroring iOS sheet deceleration and clean dismiss.',
    'app',
    'Transition',
    'sheet-snap',
    '.bottom-sheet { transition: transform 340ms cubic-bezier(0.32, 0.72, 0, 1); }\n.bottom-sheet[data-open="false"] { transform: translateY(100%); }',
    'click'
),
(
    'pull-to-refresh-orb',
    'Cadence ring pulse',
    'Soft breathing scale loop signaling live sync readiness in mobile headers.',
    'app',
    'Loader',
    'refresh-orb',
    '@keyframes syncPulse {\n  0%, 100% { transform: scale(0.88); opacity: 0.55; }\n  50% { transform: scale(1.12); opacity: 1; }\n}\n.sync-dot { animation: syncPulse 1.6s ease-in-out infinite; }',
    'loop'
),
(
    'toggle-spring-thumb',
    'Spring switch detent',
    'Binary toggle thumb sliding crisply across track bounds with overshoot restraint.',
    'web',
    'Micro-interaction',
    'toggle-detent',
    '.switch-thumb { transition: transform 240ms cubic-bezier(0.34, 1.4, 0.64, 1); }\n.switch[aria-checked="true"] .switch-thumb { transform: translateX(20px); }',
    'click'
),
(
    'stagger-list-cascade',
    'Editorial index cascade',
    'Sequential row reveal spaced cleanly at 55ms per item for readable scanning.',
    'web',
    'Scroll',
    'stagger-cascade',
    '.cascade-row { animation: shutterIn 320ms cubic-bezier(0.22, 1, 0.36, 1) both; }\n.cascade-row:nth-child(2) { animation-delay: 55ms; }\n.cascade-row:nth-child(3) { animation-delay: 110ms; }',
    'click'
),
(
    'press-scale-detent',
    'Tactile press detent',
    'Immediate 0.97 scale response confirming finger or mouse press inside buttons.',
    'app',
    'Feedback',
    'press-detent',
    '.pressable { transition: transform 120ms cubic-bezier(0.2, 0, 0, 1); }\n.pressable:active { transform: scale(0.965); }',
    'hover'
)
ON CONFLICT (slug) DO NOTHING;

-- ---------------------------------------------------------------------------
-- 4. Color Palettes (12 Harmonious Matching Palettes)
-- ---------------------------------------------------------------------------

INSERT INTO public.color_palettes (name, mood, theme, bg_hex, surface_hex, primary_hex, accent_hex, text_hex, muted_hex)
VALUES
('Newsprint & Brass', 'Editorial', 'light', '#E8E8E3', '#DCDCD6', '#181715', '#BFB21A', '#181715', '#43423D'),
('Monochrome Ledger', 'Technical', 'dark', '#141412', '#1E1E1B', '#F5F5F0', '#BFB21A', '#F5F5F0', '#A8A79F'),
('Nordic Terracotta', 'Warm', 'light', '#F7F4EE', '#ECE7DD', '#1C1A17', '#C85A32', '#1C1A17', '#5E5A52'),
('Alpine Blueprint', 'Minimal', 'light', '#F4F6F9', '#E6EBF2', '#132033', '#2F6BFF', '#132033', '#4E5D75'),
('Obsidian Signal', 'High-Contrast', 'dark', '#111110', '#1B1B19', '#EFECE6', '#D4B83A', '#EFECE6', '#9F9C93'),
('Warm Parchment', 'Editorial', 'light', '#F4EFE6', '#EAE2D4', '#1E1B18', '#B85D38', '#1E1B18', '#5E564D'),
('Botanical Moss', 'Earthy', 'light', '#F2F4EE', '#E3E8DC', '#1A221B', '#4E7A56', '#1A221B', '#526054'),
('Cobalt Paper', 'Minimal', 'light', '#F3F5F8', '#E4E8EE', '#111A2C', '#2557D6', '#111A2C', '#4B566B'),
('Midnight Slate', 'Technical', 'dark', '#0E131D', '#172030', '#EEF3FA', '#4D8BFF', '#EEF3FA', '#8C9CB8'),
('Studio Rose', 'Pastel', 'light', '#F7F1F1', '#EDE2E2', '#26181A', '#C45B6E', '#26181A', '#6A5659'),
('Carbon Citrus', 'Vibrant', 'dark', '#121411', '#1C201A', '#F3F6EE', '#A3CF32', '#F3F6EE', '#9AA391'),
('Forest Terminal', 'Technical', 'dark', '#0F1211', '#181D1B', '#EBF2EE', '#2BA878', '#EBF2EE', '#8FA198')
ON CONFLICT (name) DO NOTHING;

-- ---------------------------------------------------------------------------
-- 5. Curated Good Design Websites (10 Inspiration Links)
-- ---------------------------------------------------------------------------

INSERT INTO public.inspiration_links (title, url, description, category, tags)
VALUES
('Mobbin', 'https://mobbin.com', 'Comprehensive library of production iOS, Android, and web user flows searchable by pattern and screen.', 'Mobile & Web Flows', ARRAY['flows', 'mobile', 'production']),
('Awwwards', 'https://www.awwwards.com', 'Daily juried showcase celebrating boundary-pushing typography, WebGL, and interactive craft.', 'Editorial & Motion', ARRAY['awwwards', 'motion', 'editorial']),
('Godly', 'https://godly.website', 'Tightly curated directory of crisp SaaS, creative studio, and experimental web interfaces.', 'Web Inspiration', ARRAY['saas', 'editorial', 'minimal']),
('Refero', 'https://refero.design', 'Real-world web application screens indexed by UI component, layout pattern, and product category.', 'UI Patterns', ARRAY['saas', 'screens', 'components']),
('Dribbble', 'https://dribbble.com', 'Community shots showcasing visual explorations, component experiments, and brand concepts.', 'Visual Exploration', ARRAY['shots', 'branding', 'illustration']),
('SiteInspire', 'https://www.siteinspire.com', 'Long-running index filterable by style, subject, and typographic restraint across thousands of sites.', 'Editorial & Typography', ARRAY['typography', 'studio', 'archive']),
('Lapa Ninja', 'https://www.lapa.ninja', 'Dedicated gallery of SaaS, developer tool, and product landing page compositions.', 'Landing Pages', ARRAY['landing', 'saas', 'hero']),
('Minimal Gallery', 'https://minimal.gallery', 'Quiet, high-restraint websites sorted for simplicity, grid discipline, and clear copywriting.', 'Minimalism', ARRAY['minimal', 'grid', 'restraint']),
('Layers', 'https://layers.to', 'Designer-focused feed emphasizing clean interaction studies, dark mode UI, and craft details.', 'Product Craft', ARRAY['dark-mode', 'ui', 'craft']),
('Checklist Design', 'https://www.checklist.design', 'Structured UX checklists covering essential states and edge cases for every standard screen.', 'UX Systems', ARRAY['ux', 'checklist', 'flows'])
ON CONFLICT (title) DO NOTHING;
