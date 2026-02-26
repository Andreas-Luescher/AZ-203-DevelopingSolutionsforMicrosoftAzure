# Flow Improve API

This API keeps lightweight metadata about live flow efforts (API, UI, QA) so that the other subtasks can collaborate against the same source of truth.

## Scripts

- `npm start` – run the HTTP API (defaults to port `4000`).
- `npm test` – execute the Vitest suite (unit + integration tests).

## Endpoints

| Method | Path | Description |
| --- | --- | --- |
| GET | `/health` | Basic health check. |
| GET | `/flows` | List all tracked flows (sorted by priority). |
| GET | `/flows/:flowId` | Retrieve one flow and its ordered steps. |
| PATCH | `/flows/:flowId/steps/:stepId` | Update step status/notes/owner. |

PATCH requests accept a JSON body with any of the following keys:

```json
{
  "status": "pending | active | blocked | done",
  "owner": "string",
  "notes": "string"
}
```

All data is stored in `src/data/flows.json`. For the lab scenario this file is the persistence layer, so the API updates it directly to keep everything transparent for future steps (UI + QA).***
