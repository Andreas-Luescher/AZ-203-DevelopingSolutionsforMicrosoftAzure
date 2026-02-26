import path from 'path';
import os from 'os';
import fs from 'fs/promises';
import request from 'supertest';
import { describe, it, expect, beforeEach } from 'vitest';
import { FlowStore } from '../src/flowStore.js';
import { buildApp } from '../src/server.js';

const seedPayload = {
  version: 1,
  updatedAt: '2026-02-10T09:00:00.000Z',
  flows: [
    {
      id: 'flow-one',
      name: 'Flow One',
      priority: 2,
      owner: 'Team A',
      steps: [
        { id: 'api', label: 'API', order: 1, status: 'pending', owner: 'BE', notes: '' },
        { id: 'ui', label: 'UI', order: 2, status: 'pending', owner: 'FE', notes: '' },
      ],
    },
  ],
};

describe('Flow API routes', () => {
  let filePath;
  let app;

  beforeEach(async () => {
    const tmpDir = await fs.mkdtemp(path.join(os.tmpdir(), 'flow-routes-'));
    filePath = path.join(tmpDir, 'flows.json');
    await fs.writeFile(filePath, JSON.stringify(seedPayload, null, 2));
    const store = new FlowStore(filePath);
    app = buildApp(store);
  });

  it('returns flows list', async () => {
    const response = await request(app).get('/flows');
    expect(response.status).toBe(200);
    expect(response.body.flows).toHaveLength(1);
    expect(response.body.flows[0].steps[0].id).toBe('api');
  });

  it('updates step status via PATCH', async () => {
    const response = await request(app)
      .patch('/flows/flow-one/steps/api')
      .send({ status: 'active', notes: 'kicked off' });
    expect(response.status).toBe(200);
    expect(response.body.flow.steps.find((step) => step.id === 'api').status).toBe('active');

    const payload = JSON.parse(await fs.readFile(filePath, 'utf-8'));
    const updated = payload.flows[0].steps.find((step) => step.id === 'api');
    expect(updated.status).toBe('active');
    expect(updated.notes).toBe('kicked off');
  });

  it('rejects invalid status updates', async () => {
    const response = await request(app)
      .patch('/flows/flow-one/steps/api')
      .send({ status: 'invalid' });
    expect(response.status).toBe(400);
    expect(response.body.message).toMatch(/Status must be one of/);
  });
});
