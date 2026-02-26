# Flow Improve Live

This directory groups artifacts that belong to the `flow-improve-live` subtasks.

## Step 1 — API

- Location: `flow-improve-live/api`
- Purpose: provide a lightweight JSON-backed API that exposes the current state of each flow (API/UI/QA steps).
- Stack: Node 24 + Express + Vitest.
- Tests: `npm test` (unit + integration).

Steps 2 and 3 (UI + QA) can reuse the same data contract, so the API exposes ordered flows, a health endpoint, and a `PATCH /flows/:flowId/steps/:stepId` mutation for status updates. All persistence lives in `src/data/flows.json` to keep things transparent for the lab environment.
