import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));

/** Pulls the first JSON object/array out of a model reply (handles ```json fences). */
export function parseJson(text) {
  const fenced = text.match(/```(?:json)?\s*([\s\S]*?)```/);
  const body = (fenced ? fenced[1] : text).trim();
  const start = body.search(/[\[{]/);
  if (start < 0) throw new Error('No JSON found in model reply');
  return JSON.parse(body.slice(start));
}

/**
 * Calls the Claude Messages API. The key comes only from the ANTHROPIC_API_KEY environment variable.
 * With mock=true it returns a canned answer from examples/mock/<stage>.json, so the pipeline runs offline.
 */
export async function ask({ stage, system, user, mock }) {
  if (mock) {
    const f = path.join(here, '..', 'examples', 'mock', `${stage}.json`);
    return JSON.parse(fs.readFileSync(f, 'utf8'));
  }
  const key = process.env.ANTHROPIC_API_KEY;
  if (!key) throw new Error('Set ANTHROPIC_API_KEY (or use --mock to run offline).');
  const res = await fetch('https://api.anthropic.com/v1/messages', {
    method: 'POST',
    headers: { 'x-api-key': key, 'anthropic-version': '2023-06-01', 'content-type': 'application/json' },
    body: JSON.stringify({
      model: process.env.A3_MODEL || 'claude-sonnet-5-5',
      max_tokens: 8000,
      system,
      messages: [{ role: 'user', content: user }],
    }),
  });
  if (!res.ok) throw new Error(`Claude API ${res.status}: ${(await res.text()).slice(0, 300)}`);
  const data = await res.json();
  return parseJson(data.content.map((c) => c.text ?? '').join(''));
}
