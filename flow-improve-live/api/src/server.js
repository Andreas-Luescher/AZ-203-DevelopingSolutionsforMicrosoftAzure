const express = require('express');
const { ALLOWED_STATUSES, createDefaultStore } = require('./flowStore');

const buildApp = (store = createDefaultStore()) => {
  const app = express();
  app.use(express.json());

  app.get('/health', (_req, res) => {
    res.json({ status: 'ok', timestamp: new Date().toISOString() });
  });

  app.get('/flows', async (_req, res, next) => {
    try {
      const flows = await store.listFlows();
      res.json({ flows });
    } catch (error) {
      next(error);
    }
  });

  app.get('/flows/:flowId', async (req, res, next) => {
    try {
      const flow = await store.getFlow(req.params.flowId);
      if (!flow) {
        return res.status(404).json({ message: 'Flow not found' });
      }
      res.json({ flow });
    } catch (error) {
      next(error);
    }
  });

  app.patch('/flows/:flowId/steps/:stepId', async (req, res, next) => {
    const { status, notes, owner } = req.body ?? {};
    if (
      status === undefined &&
      notes === undefined &&
      owner === undefined
    ) {
      return res.status(400).json({
        message: 'Provide at least one field: status, owner, or notes.',
      });
    }

    if (status && !ALLOWED_STATUSES.includes(status)) {
      return res.status(400).json({
        message: `Status must be one of: ${ALLOWED_STATUSES.join(', ')}`,
      });
    }

    try {
      const updatedFlow = await store.updateStep(req.params.flowId, req.params.stepId, {
        status,
        notes,
        owner,
      });

      if (!updatedFlow) {
        return res.status(404).json({ message: 'Flow or step not found' });
      }

      res.json({ flow: updatedFlow });
    } catch (error) {
      next(error);
    }
  });

  app.use((error, _req, res, _next) => {
    console.error('Flow API error', error);
    res.status(500).json({ message: 'Unexpected error' });
  });

  return app;
};

const start = (port = process.env.PORT || 4000) => {
  const app = buildApp();
  return app.listen(port, () => {
    console.log(`flow-improve api listening on ${port}`);
  });
};

if (require.main === module) {
  start();
}

module.exports = { buildApp, start };
