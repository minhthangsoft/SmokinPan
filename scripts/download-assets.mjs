import { readFileSync, mkdirSync, existsSync } from 'node:fs';
import { dirname } from 'node:path';

const manifest = JSON.parse(readFileSync('docs/research/asset-manifest.json', 'utf8'));

function collectEntries(node, out) {
  if (Array.isArray(node)) {
    node.forEach(item => collectEntries(item, out));
  } else if (node && typeof node === 'object') {
    if (typeof node.src === 'string' && typeof node.localPath === 'string') {
      out.push({ src: node.src, localPath: node.localPath });
    } else {
      Object.values(node).forEach(v => collectEntries(v, out));
    }
  }
}

const entries = [];
collectEntries(manifest, entries);
const seen = new Set();
const unique = entries.filter(e => {
  const key = e.localPath;
  if (seen.has(key)) return false;
  seen.add(key);
  return true;
});

async function downloadOne(url, localPath) {
  const res = await fetch(url, { headers: { 'User-Agent': 'Mozilla/5.0' } });
  if (!res.ok) {
    console.error(`FAILED (${res.status}): ${url} -> ${localPath}`);
    return false;
  }
  const buffer = Buffer.from(await res.arrayBuffer());
  const dir = dirname(localPath);
  if (!existsSync(dir)) mkdirSync(dir, { recursive: true });
  await import('node:fs/promises').then(fs => fs.writeFile(localPath, buffer));
  console.log(`OK: ${url} -> ${localPath}`);
  return true;
}

async function downloadBatch(items, concurrency = 4) {
  const results = [];
  for (let i = 0; i < items.length; i += concurrency) {
    const batch = items.slice(i, i + concurrency);
    const batchResults = await Promise.all(
      batch.map(item => downloadOne(item.src, item.localPath))
    );
    results.push(...batchResults);
  }
  return results;
}

console.log(`Downloading ${unique.length} unique assets...`);
const results = await downloadBatch(unique);
const failCount = results.filter(r => !r).length;
console.log(`\nDone: ${results.length - failCount}/${results.length} succeeded.`);
if (failCount > 0) process.exit(1);
