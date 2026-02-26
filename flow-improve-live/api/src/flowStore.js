const path = require('path');
const fs = require('fs/promises');

const ALLOWED_STATUSES = ['pending', 'active', 'blocked', 'done'];

class FlowStore {
  constructor(dataFile, fileSystem = fs) {
    if (!dataFile) {
      throw new Error('dataFile path is required');
    }
    this.dataFile = dataFile;
    this.fs = fileSystem;
  }

  async _readPayload() {
    const raw = await this.fs.readFile(this.dataFile, 'utf-8');
    return JSON.parse(raw);
  }

  async _writePayload(payload) {
    const serialized = JSON.stringify(payload, null, 2);
    await this.fs.writeFile(this.dataFile, serialized);
  }

  _sortFlow(flow) {
    return {
      ...flow,
      steps: [...flow.steps].sort((a, b) => a.order - b.order),
    };
  }

  async listFlows() {
    const payload = await this._readPayload();
    return payload.flows
      .map((flow) => this._sortFlow(flow))
      .sort((a, b) => a.priority - b.priority);
  }

  async getFlow(flowId) {
    if (!flowId) {
      return null;
    }
    const flows = await this.listFlows();
    return flows.find((flow) => flow.id === flowId) ?? null;
  }

  async updateStep(flowId, stepId, updates) {
    if (!flowId || !stepId) {
      throw new Error('flowId and stepId are required');
    }

    const payload = await this._readPayload();
    const flow = payload.flows.find((item) => item.id === flowId);
    if (!flow) {
      return null;
    }

    const step = flow.steps.find((item) => item.id === stepId);
    if (!step) {
      return null;
    }

    if (updates.status && !ALLOWED_STATUSES.includes(updates.status)) {
      throw new Error(`Invalid status "${updates.status}"`);
    }

    if (updates.status) {
      step.status = updates.status;
    }
    if (typeof updates.notes === 'string') {
      step.notes = updates.notes;
    }
    if (typeof updates.owner === 'string') {
      step.owner = updates.owner;
    }

    payload.updatedAt = new Date().toISOString();
    await this._writePayload(payload);

    return this._sortFlow(flow);
  }
}

const createDefaultStore = () => {
  const dataFile = path.join(__dirname, 'data', 'flows.json');
  return new FlowStore(dataFile);
};

module.exports = {
  ALLOWED_STATUSES,
  FlowStore,
  createDefaultStore,
};
