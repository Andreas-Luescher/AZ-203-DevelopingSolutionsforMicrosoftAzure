import path from 'path';
import os from 'os';
import fs from 'fs/promises';
import { describe, it, expect, beforeEach } from 'vitest';
import { FlowStore } from '../src/flowStore.js';

const seedPayload = {
  version: 1,
  updatedAt: '2026-02-01T10:00:00.000Z',
  flows: [
    {
      id: 'zeta',
      name: 'Zeta',
      priority: 2,
      owner: 'Ops',
      steps: [
        { id: 'qa', label: 'QA', order: 3, status: 'pending', owner: 'QA', notes: '' },
        { id: 'api', label: 'API', order: 1, status: 'pending', owner: 'BE', notes: '' }
      ],
    },
    {
      id: 'alpha',
      name: 'Alpha',
      priority: 1,
      owner: 'Core',
      steps: [
        { id: 'ui', label: 'UI', order: 2, status: 'active', owner: 'FE', notes: '' },
        { id: 'api', label: 'API', order: 1, status: 'done', owner: 'BE', notes: '' }
      ],
    },
  ],
};

describe('FlowStore', () => {
  let filePath;
  let store;

  beforeEach(async () => {
    const tmpDir = await fs.mkdtemp(path.join(os.tmpdir(), 'flow-store-'));
    filePath = path.join(tmpDir, 'flows.json');
    await fs.writeFile(filePath, JSON.stringify(seedPayload, null, 2));
    store = new FlowStore(filePath);
  });

  it('sorts flows by priority and steps by order', async () => {
    const flows = await store.listFlows();
    expect(flows.map((flow) => flow.id)).toEqual(['alpha', 'zeta']);
    expect(flows[0].steps.map((step) => step.id)).toEqual(['api', 'ui']);
  });

  it('gets a single flow', async () => {
    const flow = await store.getFlow('alpha');
    expect(flow).not.toBeNull();
    expect(flow.name).toBe('Alpha');
  });

  it('updates a step and persists the payload', async () => {
    await store.updateStep('alpha', 'ui', { status: 'blocked', notes: 'waiting on tokens' });
    const payload = JSON.parse(await fs.readFile(filePath, 'utf-8'));
    const updated = payload.flows.find((flow) => flow.id === 'alpha').steps.find((step) => step.id === 'ui');
    expect(updated.status).toBe('blocked');
    expect(updated.notes).toBe('waiting on tokens');
    expect(Date.parse(payload.updatedAt)).toBeGreaterThan(Date.parse(seedPayload.updatedAt));
  });

  it('rejects invalid statuses', async () => {
    await expect(
      store.updateStep('alpha', 'ui', { status: 'oops' })
    ).rejects.toThrow(/Invalid status/);
  });
});
