// Contratos de datos compartidos entre Backend y Frontends (Android / iOS)

export enum RunnerStatus {
  REGISTERED = 'registered',
  RUNNING = 'running',
  FINISHED = 'finished',
  DNF = 'dnf',
}

export enum CheckpointType {
  START = 'start',
  SPLIT = 'split',
  FINISH = 'finish',
}

export interface LocationUpdatePayload {
  runnerId: string;
  lat: number;
  lon: number;
  timestamp: number;
}

export interface RunnerDetailPayload {
  id: string;
  bib: string;
  name: string;
  category: string;
  pace: string;
  last_checkpoint: string;
  estimated_finish: string;
  status: RunnerStatus;
}

export interface LeaderboardEntry {
  runnerId: string;
  score: number;
  rank: number;
  detail?: RunnerDetailPayload;
}
