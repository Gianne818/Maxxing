-- UI/UX Maxxing — Supabase PostgreSQL Schema, Triggers, RLS & Storage
-- Idempotent DDL: safe to run repeatedly via scripts/db-apply.mjs or Supabase SQL Editor.

CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- ---------------------------------------------------------------------------
-- 1. Tables
-- ---------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS public.profiles (
    id uuid PRIMARY KEY REFERENCES auth.users(id) ON DELETE CASCADE,
    email text,
    display_name text,
    role text NOT NULL DEFAULT 'user' CHECK (role IN ('user', 'admin')),
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.designs (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    slug text UNIQUE NOT NULL,
    title text NOT NULL,
    description text NOT NULL,
    template_key text NOT NULL,
    platform text NOT NULL CHECK (platform IN ('website', 'mobile')),
    screen_type text NOT NULL CHECK (char_length(trim(screen_type)) > 0),
    theme text NOT NULL CHECK (theme IN ('light', 'dark')),
    primary_color_tag text NOT NULL,
    fonts_used text[] NOT NULL DEFAULT '{}',
    default_config jsonb NOT NULL DEFAULT '{}'::jsonb,
    drop_week text,
    is_weekly_drop boolean NOT NULL DEFAULT false,
    published_at timestamptz NOT NULL DEFAULT now(),
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.fonts (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name text UNIQUE NOT NULL,
    family text NOT NULL,
    category text NOT NULL CHECK (category IN ('sans', 'serif', 'display', 'mono')),
    weights int[] NOT NULL DEFAULT '{400,600}',
    google_fonts_url text NOT NULL,
    sample_text text NOT NULL,
    pairing_notes text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.animations (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    slug text UNIQUE NOT NULL,
    title text NOT NULL,
    description text NOT NULL,
    platform text NOT NULL CHECK (platform IN ('web', 'app')),
    category text NOT NULL,
    demo_key text NOT NULL,
    css_snippet text NOT NULL,
    trigger_type text NOT NULL CHECK (trigger_type IN ('hover', 'click', 'loop')),
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.color_palettes (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name text UNIQUE NOT NULL,
    mood text NOT NULL,
    theme text NOT NULL CHECK (theme IN ('light', 'dark')),
    bg_hex text NOT NULL,
    surface_hex text NOT NULL,
    primary_hex text NOT NULL,
    accent_hex text NOT NULL,
    text_hex text NOT NULL,
    muted_hex text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.inspiration_links (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    title text UNIQUE NOT NULL,
    url text NOT NULL,
    description text NOT NULL,
    category text NOT NULL,
    tags text[] NOT NULL DEFAULT '{}',
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.collections (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    name text NOT NULL,
    description text,
    is_default_favorites boolean NOT NULL DEFAULT false,
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.collection_items (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    collection_id uuid NOT NULL REFERENCES public.collections(id) ON DELETE CASCADE,
    user_id uuid NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    item_type text NOT NULL CHECK (item_type IN ('design', 'font', 'animation', 'palette', 'saved_design', 'imported_design')),
    item_id uuid NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    UNIQUE (collection_id, item_type, item_id)
);

CREATE TABLE IF NOT EXISTS public.saved_designs (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    base_design_id uuid REFERENCES public.designs(id) ON DELETE SET NULL,
    title text NOT NULL,
    template_key text NOT NULL,
    editor_config jsonb NOT NULL DEFAULT '{}'::jsonb,
    updated_at timestamptz NOT NULL DEFAULT now(),
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.imported_designs (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id uuid NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    title text NOT NULL,
    notes text,
    platform text NOT NULL DEFAULT 'website' CHECK (platform IN ('website', 'mobile', 'other')),
    storage_path text NOT NULL,
    public_url text NOT NULL,
    extracted_colors text[] NOT NULL DEFAULT '{}',
    tags text[] NOT NULL DEFAULT '{}',
    created_at timestamptz NOT NULL DEFAULT now()
);

-- ---------------------------------------------------------------------------
-- 2. Indexes
-- ---------------------------------------------------------------------------

CREATE INDEX IF NOT EXISTS idx_designs_filters
    ON public.designs (platform, screen_type, theme, is_weekly_drop);

CREATE INDEX IF NOT EXISTS idx_designs_published_at
    ON public.designs (published_at DESC);

CREATE INDEX IF NOT EXISTS idx_collections_user_id
    ON public.collections (user_id);

CREATE UNIQUE INDEX IF NOT EXISTS idx_collections_one_default_fav
    ON public.collections (user_id)
    WHERE is_default_favorites = true;

CREATE INDEX IF NOT EXISTS idx_collection_items_user_lookup
    ON public.collection_items (user_id, item_type, item_id);

CREATE INDEX IF NOT EXISTS idx_saved_designs_user_id
    ON public.saved_designs (user_id, updated_at DESC);

CREATE INDEX IF NOT EXISTS idx_imported_designs_user_id
    ON public.imported_designs (user_id, created_at DESC);

-- ---------------------------------------------------------------------------
-- 3. Helper Functions & Triggers
-- ---------------------------------------------------------------------------

CREATE OR REPLACE FUNCTION public.is_admin(uid uuid)
RETURNS boolean
LANGUAGE sql
STABLE
SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1
        FROM public.profiles
        WHERE id = uid
          AND role = 'admin'
    );
$$;

CREATE OR REPLACE FUNCTION public.handle_new_user()
RETURNS trigger
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    INSERT INTO public.profiles (id, email, display_name, role)
    VALUES (
        NEW.id,
        NEW.email,
        coalesce(
            nullif(trim(NEW.raw_user_meta_data ->> 'display_name'), ''),
            nullif(split_part(coalesce(NEW.email, ''), '@', 1), ''),
            'Designer'
        ),
        'user'
    )
    ON CONFLICT (id) DO NOTHING;

    INSERT INTO public.collections (user_id, name, description, is_default_favorites)
    SELECT NEW.id, 'Favorites', 'Default collection of saved UI/UX references.', true
    WHERE NOT EXISTS (
        SELECT 1
        FROM public.collections
        WHERE user_id = NEW.id
          AND is_default_favorites = true
    );

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS on_auth_user_created ON auth.users;
CREATE TRIGGER on_auth_user_created
    AFTER INSERT ON auth.users
    FOR EACH ROW
    EXECUTE FUNCTION public.handle_new_user();

CREATE OR REPLACE FUNCTION public.touch_updated_at()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at = now();
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_saved_designs_updated_at ON public.saved_designs;
CREATE TRIGGER trg_saved_designs_updated_at
    BEFORE UPDATE ON public.saved_designs
    FOR EACH ROW
    EXECUTE FUNCTION public.touch_updated_at();

-- ---------------------------------------------------------------------------
-- 4. Row-Level Security (RLS)
-- ---------------------------------------------------------------------------

ALTER TABLE public.profiles ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.designs ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.fonts ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.animations ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.color_palettes ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.inspiration_links ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.collections ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.collection_items ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.saved_designs ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.imported_designs ENABLE ROW LEVEL SECURITY;

-- Catalog tables: public read, admin write
DROP POLICY IF EXISTS "Public read designs" ON public.designs;
CREATE POLICY "Public read designs"
    ON public.designs FOR SELECT
    USING (true);

DROP POLICY IF EXISTS "Admin insert designs" ON public.designs;
CREATE POLICY "Admin insert designs"
    ON public.designs FOR INSERT
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin update designs" ON public.designs;
CREATE POLICY "Admin update designs"
    ON public.designs FOR UPDATE
    USING (public.is_admin(auth.uid()))
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin delete designs" ON public.designs;
CREATE POLICY "Admin delete designs"
    ON public.designs FOR DELETE
    USING (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Public read fonts" ON public.fonts;
CREATE POLICY "Public read fonts"
    ON public.fonts FOR SELECT
    USING (true);

DROP POLICY IF EXISTS "Admin insert fonts" ON public.fonts;
CREATE POLICY "Admin insert fonts"
    ON public.fonts FOR INSERT
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin update fonts" ON public.fonts;
CREATE POLICY "Admin update fonts"
    ON public.fonts FOR UPDATE
    USING (public.is_admin(auth.uid()))
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin delete fonts" ON public.fonts;
CREATE POLICY "Admin delete fonts"
    ON public.fonts FOR DELETE
    USING (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Public read animations" ON public.animations;
CREATE POLICY "Public read animations"
    ON public.animations FOR SELECT
    USING (true);

DROP POLICY IF EXISTS "Admin insert animations" ON public.animations;
CREATE POLICY "Admin insert animations"
    ON public.animations FOR INSERT
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin update animations" ON public.animations;
CREATE POLICY "Admin update animations"
    ON public.animations FOR UPDATE
    USING (public.is_admin(auth.uid()))
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin delete animations" ON public.animations;
CREATE POLICY "Admin delete animations"
    ON public.animations FOR DELETE
    USING (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Public read palettes" ON public.color_palettes;
CREATE POLICY "Public read palettes"
    ON public.color_palettes FOR SELECT
    USING (true);

DROP POLICY IF EXISTS "Admin insert palettes" ON public.color_palettes;
CREATE POLICY "Admin insert palettes"
    ON public.color_palettes FOR INSERT
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin update palettes" ON public.color_palettes;
CREATE POLICY "Admin update palettes"
    ON public.color_palettes FOR UPDATE
    USING (public.is_admin(auth.uid()))
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin delete palettes" ON public.color_palettes;
CREATE POLICY "Admin delete palettes"
    ON public.color_palettes FOR DELETE
    USING (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Public read inspiration links" ON public.inspiration_links;
CREATE POLICY "Public read inspiration links"
    ON public.inspiration_links FOR SELECT
    USING (true);

DROP POLICY IF EXISTS "Admin insert inspiration links" ON public.inspiration_links;
CREATE POLICY "Admin insert inspiration links"
    ON public.inspiration_links FOR INSERT
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin update inspiration links" ON public.inspiration_links;
CREATE POLICY "Admin update inspiration links"
    ON public.inspiration_links FOR UPDATE
    USING (public.is_admin(auth.uid()))
    WITH CHECK (public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Admin delete inspiration links" ON public.inspiration_links;
CREATE POLICY "Admin delete inspiration links"
    ON public.inspiration_links FOR DELETE
    USING (public.is_admin(auth.uid()));

-- Profiles: own read/display_name update + admin full access
DROP POLICY IF EXISTS "Profiles read own or admin" ON public.profiles;
CREATE POLICY "Profiles read own or admin"
    ON public.profiles FOR SELECT
    USING (auth.uid() = id OR public.is_admin(auth.uid()));

DROP POLICY IF EXISTS "Profiles update own non-role fields" ON public.profiles;
CREATE POLICY "Profiles update own non-role fields"
    ON public.profiles FOR UPDATE
    USING (auth.uid() = id)
    WITH CHECK (
        auth.uid() = id
        AND role = (SELECT p.role FROM public.profiles p WHERE p.id = auth.uid())
    );

DROP POLICY IF EXISTS "Profiles admin manage all" ON public.profiles;
CREATE POLICY "Profiles admin manage all"
    ON public.profiles FOR ALL
    USING (public.is_admin(auth.uid()))
    WITH CHECK (public.is_admin(auth.uid()));

-- Collections: strict owner access
DROP POLICY IF EXISTS "Collections owner select" ON public.collections;
CREATE POLICY "Collections owner select"
    ON public.collections FOR SELECT
    USING (auth.uid() = user_id);

DROP POLICY IF EXISTS "Collections owner insert" ON public.collections;
CREATE POLICY "Collections owner insert"
    ON public.collections FOR INSERT
    WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Collections owner update" ON public.collections;
CREATE POLICY "Collections owner update"
    ON public.collections FOR UPDATE
    USING (auth.uid() = user_id)
    WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Collections owner delete" ON public.collections;
CREATE POLICY "Collections owner delete"
    ON public.collections FOR DELETE
    USING (auth.uid() = user_id);

-- Collection Items: strict owner access + target collection ownership check
DROP POLICY IF EXISTS "Collection items owner select" ON public.collection_items;
CREATE POLICY "Collection items owner select"
    ON public.collection_items FOR SELECT
    USING (auth.uid() = user_id);

DROP POLICY IF EXISTS "Collection items owner insert" ON public.collection_items;
CREATE POLICY "Collection items owner insert"
    ON public.collection_items FOR INSERT
    WITH CHECK (
        auth.uid() = user_id
        AND EXISTS (
            SELECT 1 FROM public.collections c
            WHERE c.id = collection_id
              AND c.user_id = auth.uid()
        )
    );

DROP POLICY IF EXISTS "Collection items owner update" ON public.collection_items;
CREATE POLICY "Collection items owner update"
    ON public.collection_items FOR UPDATE
    USING (auth.uid() = user_id)
    WITH CHECK (
        auth.uid() = user_id
        AND EXISTS (
            SELECT 1 FROM public.collections c
            WHERE c.id = collection_id
              AND c.user_id = auth.uid()
        )
    );

DROP POLICY IF EXISTS "Collection items owner delete" ON public.collection_items;
CREATE POLICY "Collection items owner delete"
    ON public.collection_items FOR DELETE
    USING (auth.uid() = user_id);

-- Saved Designs: strict owner access
DROP POLICY IF EXISTS "Saved designs owner select" ON public.saved_designs;
CREATE POLICY "Saved designs owner select"
    ON public.saved_designs FOR SELECT
    USING (auth.uid() = user_id);

DROP POLICY IF EXISTS "Saved designs owner insert" ON public.saved_designs;
CREATE POLICY "Saved designs owner insert"
    ON public.saved_designs FOR INSERT
    WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Saved designs owner update" ON public.saved_designs;
CREATE POLICY "Saved designs owner update"
    ON public.saved_designs FOR UPDATE
    USING (auth.uid() = user_id)
    WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Saved designs owner delete" ON public.saved_designs;
CREATE POLICY "Saved designs owner delete"
    ON public.saved_designs FOR DELETE
    USING (auth.uid() = user_id);

-- Imported Designs: strict owner access
DROP POLICY IF EXISTS "Imported designs owner select" ON public.imported_designs;
CREATE POLICY "Imported designs owner select"
    ON public.imported_designs FOR SELECT
    USING (auth.uid() = user_id);

DROP POLICY IF EXISTS "Imported designs owner insert" ON public.imported_designs;
CREATE POLICY "Imported designs owner insert"
    ON public.imported_designs FOR INSERT
    WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Imported designs owner update" ON public.imported_designs;
CREATE POLICY "Imported designs owner update"
    ON public.imported_designs FOR UPDATE
    USING (auth.uid() = user_id)
    WITH CHECK (auth.uid() = user_id);

DROP POLICY IF EXISTS "Imported designs owner delete" ON public.imported_designs;
CREATE POLICY "Imported designs owner delete"
    ON public.imported_designs FOR DELETE
    USING (auth.uid() = user_id);

-- ---------------------------------------------------------------------------
-- 5. Role Grants
-- ---------------------------------------------------------------------------

GRANT USAGE ON SCHEMA public TO anon, authenticated;

GRANT SELECT ON
    public.designs,
    public.fonts,
    public.animations,
    public.color_palettes,
    public.inspiration_links
    TO anon, authenticated;

GRANT INSERT, UPDATE, DELETE ON
    public.designs,
    public.fonts,
    public.animations,
    public.color_palettes,
    public.inspiration_links
    TO authenticated;

GRANT SELECT, INSERT, UPDATE, DELETE ON
    public.profiles,
    public.collections,
    public.collection_items,
    public.saved_designs,
    public.imported_designs
    TO authenticated;

GRANT EXECUTE ON FUNCTION public.is_admin(uuid) TO anon, authenticated;

-- ---------------------------------------------------------------------------
-- 6. Storage Bucket & Per-User Storage Policies
-- ---------------------------------------------------------------------------

INSERT INTO storage.buckets (id, name, public, file_size_limit, allowed_mime_types)
VALUES (
    'imported-designs',
    'imported-designs',
    true,
    10485760,
    ARRAY['image/png', 'image/jpeg', 'image/webp']
)
ON CONFLICT (id) DO UPDATE SET
    public = EXCLUDED.public,
    file_size_limit = EXCLUDED.file_size_limit,
    allowed_mime_types = EXCLUDED.allowed_mime_types;

DROP POLICY IF EXISTS "Public read imported-designs bucket" ON storage.objects;
CREATE POLICY "Public read imported-designs bucket"
    ON storage.objects FOR SELECT
    USING (bucket_id = 'imported-designs');

DROP POLICY IF EXISTS "Authenticated upload own imported-designs" ON storage.objects;
CREATE POLICY "Authenticated upload own imported-designs"
    ON storage.objects FOR INSERT
    TO authenticated
    WITH CHECK (
        bucket_id = 'imported-designs'
        AND (storage.foldername(name))[1] = auth.uid()::text
    );

DROP POLICY IF EXISTS "Authenticated update own imported-designs" ON storage.objects;
CREATE POLICY "Authenticated update own imported-designs"
    ON storage.objects FOR UPDATE
    TO authenticated
    USING (
        bucket_id = 'imported-designs'
        AND (storage.foldername(name))[1] = auth.uid()::text
    )
    WITH CHECK (
        bucket_id = 'imported-designs'
        AND (storage.foldername(name))[1] = auth.uid()::text
    );

DROP POLICY IF EXISTS "Authenticated delete own imported-designs" ON storage.objects;
CREATE POLICY "Authenticated delete own imported-designs"
    ON storage.objects FOR DELETE
    TO authenticated
    USING (
        bucket_id = 'imported-designs'
        AND (storage.foldername(name))[1] = auth.uid()::text
    );

NOTIFY pgrst, 'reload schema';
