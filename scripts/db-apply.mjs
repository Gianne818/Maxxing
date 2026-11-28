import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import pg from 'pg';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const rootDir = path.resolve(__dirname, '..');

function loadDotEnv(filePath) {
    if (!fs.existsSync(filePath)) return;
    const raw = fs.readFileSync(filePath, 'utf8');
    for (const line of raw.split(/\r?\n/)) {
        const trimmed = line.trim();
        if (!trimmed || trimmed.startsWith('#')) continue;
        const eqIdx = trimmed.indexOf('=');
        if (eqIdx === -1) continue;
        const key = trimmed.slice(0, eqIdx).trim();
        let value = trimmed.slice(eqIdx + 1).trim();
        if (
            (value.startsWith('"') && value.endsWith('"')) ||
            (value.startsWith("'") && value.endsWith("'"))
        ) {
            value = value.slice(1, -1);
        }
        if (!(key in process.env)) {
            process.env[key] = value;
        }
    }
}

loadDotEnv(path.join(rootDir, '.env'));

const connectionString = process.env.DIRECT_URL || process.env.DATABASE_URL;
if (!connectionString) {
    console.error('Error: DIRECT_URL or DATABASE_URL must be set in .env or environment.');
    process.exit(1);
}

const schemaPath = path.join(rootDir, 'supabase', 'schema.sql');
const seedPath = path.join(rootDir, 'supabase', 'seed.sql');
const schemaSql = fs.readFileSync(schemaPath, 'utf8');
const seedSql = fs.readFileSync(seedPath, 'utf8');

const client = new pg.Client({
    connectionString,
    ssl: { rejectUnauthorized: false },
});

try {
    await client.connect();
    console.log('Connected to Supabase PostgreSQL via DIRECT_URL.');

    await client.query(schemaSql);
    console.log('Applied supabase/schema.sql.');

    await client.query(seedSql);
    console.log('Applied supabase/seed.sql.');

    const countsRes = await client.query(`
        SELECT 'designs' AS tbl, count(*)::int AS cnt FROM public.designs
        UNION ALL SELECT 'fonts', count(*)::int FROM public.fonts
        UNION ALL SELECT 'animations', count(*)::int FROM public.animations
        UNION ALL SELECT 'color_palettes', count(*)::int FROM public.color_palettes
        UNION ALL SELECT 'inspiration_links', count(*)::int FROM public.inspiration_links
        ORDER BY tbl;
    `);
    console.log('\nCatalog counts:');
    console.table(countsRes.rows);

    const dropsRes = await client.query(`
        SELECT count(*)::int AS weekly_drops
        FROM public.designs
        WHERE is_weekly_drop = true;
    `);
    console.log('Weekly drop designs:', dropsRes.rows[0].weekly_drops);

    const rlsRes = await client.query(`
        SELECT relname AS table_name, relrowsecurity AS rls_enabled
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        WHERE n.nspname = 'public'
          AND c.relkind = 'r'
          AND relname IN (
              'profiles', 'designs', 'fonts', 'animations', 'color_palettes',
              'inspiration_links', 'collections', 'collection_items',
              'saved_designs', 'imported_designs'
          )
        ORDER BY relname;
    `);
    console.log('\nRLS status:');
    console.table(rlsRes.rows);

    const triggerRes = await client.query(`
        SELECT tgname, tgrelid::regclass::text AS table_name
        FROM pg_trigger
        WHERE tgname = 'on_auth_user_created'
          AND NOT tgisinternal;
    `);
    console.log('Auth trigger:', triggerRes.rows);

    const bucketRes = await client.query(`
        SELECT id, public, file_size_limit, allowed_mime_types
        FROM storage.buckets
        WHERE id = 'imported-designs';
    `);
    console.log('Storage bucket:', bucketRes.rows);
} catch (err) {
    console.error('Migration failed:', err?.message || err);
    process.exitCode = 1;
} finally {
    await client.end().catch(() => {});
}
